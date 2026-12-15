using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace RedLifeBolts;

[BepInPlugin("local.redlife.loosebolts", "Red Life Loose Bolts", "0.3.5")]
public sealed class Plugin : BasePlugin
{
    internal static ManualLogSource BoltLog;

    public override void Load()
    {
        BoltLog = Log;
        AddComponent<BoltGlow>();
        Log.LogInfo("Native loose bolt highlight loaded.");
    }
}

public sealed class BoltGlow : MonoBehaviour
{
    private const float Radius = 4f;
    private const float ScanInterval = 0.2f;
    private readonly Dictionary<int, HighlightedBolt> highlighted = new();
    private readonly HashSet<int> visibleIds = new();
    private readonly HashSet<int> hoveredIds = new();
    private readonly HashSet<int> carburetorScrewIds = new();
    private readonly HashSet<int> carburetorRendererIds = new();
    private readonly List<int> staleIds = new();
    private readonly Dictionary<int, string> screwStates = new();
    private readonly Dictionary<int, CompletedScrew> completedScrews = new();
    private readonly HashSet<int> reportedRecoveredScrews = new();
    private Material yellowMaterial;
    private float nextScan;
    private float nextReport;
    private bool reportedMaterial;
    private bool reportedHighlight;

    public BoltGlow(IntPtr pointer) : base(pointer) { }

    private sealed class HighlightedBolt
    {
        public Bolt Bolt;
        public MeshRenderer Renderer;
        public Material Original;
        public Outline Outline;
        public bool CreatedOutline;
        public bool OriginalOutlineEnabled;
        public Outline.Mode OriginalOutlineMode;
        public Color OriginalOutlineColor;
        public float OriginalOutlineWidth;
    }

    private sealed class CompletedScrew
    {
        public Bolt Bolt;
        public MeshRenderer Renderer;
        public Material Original;
    }

    private void PrepareMaterial()
    {
        var found = UnityEngine.Object.FindObjectsByType<Wrench>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var wrench in found)
        {
            if (!wrench || !wrench.activeMaterial) continue;
            if (!yellowMaterial)
            {
                yellowMaterial = UnityEngine.Object.Instantiate(wrench.activeMaterial);
                yellowMaterial.name = "RedLifeLooseBoltYellow";
                yellowMaterial.hideFlags = HideFlags.HideAndDontSave;
                var yellow = new Color(1f, 0.82f, 0.02f, 1f);
                if (yellowMaterial.HasProperty("_BaseColor")) yellowMaterial.SetColor("_BaseColor", yellow);
                if (yellowMaterial.HasProperty("_Color")) yellowMaterial.SetColor("_Color", yellow);
                if (yellowMaterial.HasProperty("_EmissionColor"))
                {
                    yellowMaterial.SetColor("_EmissionColor", yellow * 2f);
                    yellowMaterial.EnableKeyword("_EMISSION");
                }
                if (yellowMaterial.HasProperty("_OutlineColor")) yellowMaterial.SetColor("_OutlineColor", yellow);
                if (yellowMaterial.HasProperty("_ZTest")) yellowMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                yellowMaterial.renderQueue = 4000;
                Plugin.BoltLog.LogInfo("Native wrench highlight material cloned: " + yellowMaterial.shader.name);
            }
        }
        if (!reportedMaterial && yellowMaterial)
        {
            reportedMaterial = true;
            Plugin.BoltLog.LogInfo("Yellow native hover material ready.");
        }
    }

    private HighlightedBolt AttachHighlight(Bolt bolt, MeshRenderer renderer, Material original)
    {
        var entry = new HighlightedBolt { Bolt = bolt, Renderer = renderer, Original = original };
        var outline = renderer.GetComponent<Outline>();
        if (!outline)
        {
            outline = renderer.gameObject.AddComponent<Outline>();
            entry.CreatedOutline = true;
        }
        else
        {
            entry.OriginalOutlineEnabled = outline.enabled;
            entry.OriginalOutlineMode = outline.OutlineMode;
            entry.OriginalOutlineColor = outline.OutlineColor;
            entry.OriginalOutlineWidth = outline.OutlineWidth;
        }
        entry.Outline = outline;
        outline.OutlineMode = Outline.Mode.OutlineAndSilhouette;
        outline.OutlineColor = new Color(1f, 0.82f, 0.02f, 1f);
        outline.OutlineWidth = 3f;
        outline.enabled = true;
        return entry;
    }

    private void DetachHighlight(HighlightedBolt entry)
    {
        if (entry.Outline) entry.Outline.enabled = false;
        if (entry.Renderer)
        {
            var wrenchObjects = UnityEngine.Object.FindObjectsByType<Wrench>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var wrench in wrenchObjects)
                if (wrench && wrench.originalMaterial == yellowMaterial)
                    wrench.originalMaterial = entry.Original;
            entry.Renderer.sharedMaterial = entry.Original;
        }
        if (!entry.Outline) return;
        if (entry.CreatedOutline) UnityEngine.Object.Destroy(entry.Outline);
        else
        {
            entry.Outline.OutlineMode = entry.OriginalOutlineMode;
            entry.Outline.OutlineColor = entry.OriginalOutlineColor;
            entry.Outline.OutlineWidth = entry.OriginalOutlineWidth;
            entry.Outline.enabled = entry.OriginalOutlineEnabled;
        }
    }

    // The carburetor adjustment screw is not a fastener to tighten fully.
    private void CollectCarburetorScrew(Bolt screw)
    {
        if (!screw) return;
        carburetorScrewIds.Add(screw.GetInstanceID());
        if (screw.meshRenderer)
            carburetorRendererIds.Add(screw.meshRenderer.GetInstanceID());
    }

    private void RefreshCarburetorScrews()
    {
        carburetorScrewIds.Clear();
        carburetorRendererIds.Clear();
        var vehicles = UnityEngine.Object.FindObjectsByType<VehicleCondition>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var vehicle in vehicles)
        {
            if (!vehicle) continue;
            CollectCarburetorScrew(vehicle.carbScrew);
            CollectCarburetorScrew(vehicle.sceneCarbScrew);
        }
    }

    private bool IsCarburetorScrew(Bolt bolt)
    {
        return bolt && (carburetorScrewIds.Contains(bolt.GetInstanceID()) ||
            (bolt.meshRenderer && carburetorRendererIds.Contains(bolt.meshRenderer.GetInstanceID())));
    }

    private void Update()
    {
        if (Time.unscaledTime < nextScan) return;
        nextScan = Time.unscaledTime + ScanInterval;

        try
        {
            var player = GameObject.Find("PLAYER");
            if (!player) return;
            PrepareMaterial();
            if (!yellowMaterial) return;

            var playerPos = player.transform.position;
            visibleIds.Clear();
            hoveredIds.Clear();
            RefreshCarburetorScrews();
            var wrenchObjects = UnityEngine.Object.FindObjectsByType<Wrench>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var wrench in wrenchObjects)
                if (wrench && wrench.activeBolt && wrench.activeBolt.meshRenderer)
                    hoveredIds.Add(wrench.activeBolt.meshRenderer.GetInstanceID());
            int unfinished = 0;
            int nearby = 0;
            var bolts = UnityEngine.Object.FindObjectsByType<Bolt>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (var bolt in bolts)
            {
                // Leave the game's normal tool interaction and material untouched.
                if (IsCarburetorScrew(bolt)) continue;
                if (bolt && bolt.isScrew && bolt.meshRenderer &&
                    Vector3.Distance(bolt.meshRenderer.bounds.center, playerPos) <= Radius)
                {
                    int screwId = bolt.GetInstanceID();
                    string state = $"stage={bolt.Stage}/{bolt.MaxStage}, renderer={bolt.meshRenderer.GetInstanceID()}";
                    if (!screwStates.TryGetValue(screwId, out var previous) || previous != state)
                    {
                        screwStates[screwId] = state;
                        Plugin.BoltLog.LogInfo($"Screw {screwId} {bolt.name}: {state}, material={bolt.meshRenderer.sharedMaterial?.name}");
                    }
                }
                if (!bolt || bolt.MaxStage <= 0 || bolt.Stage >= bolt.MaxStage) continue;
                unfinished++;
                var renderer = bolt.meshRenderer;
                if (!renderer || !renderer.gameObject.activeInHierarchy) continue;
                if (Vector3.Distance(renderer.bounds.center, playerPos) > Radius) continue;
                nearby++;
                int id = renderer.GetInstanceID();
                if (!highlighted.ContainsKey(id))
                {
                    Material original = renderer.sharedMaterial;
                    foreach (var wrench in wrenchObjects)
                        if (wrench && wrench.originalMaterial &&
                            (wrench.activeBolt == bolt || original == wrench.activeMaterial))
                            original = wrench.originalMaterial;
                    highlighted[id] = AttachHighlight(bolt, renderer, original);
                    completedScrews.Remove(id);
                    if (!reportedHighlight)
                    {
                        reportedHighlight = true;
                        Plugin.BoltLog.LogInfo("Native yellow highlight applied to bolt: " + renderer.name);
                    }
                }
                if (hoveredIds.Contains(id))
                {
                    if (highlighted[id].Outline) highlighted[id].Outline.enabled = false;
                }
                else
                {
                    if (highlighted[id].Outline) highlighted[id].Outline.enabled = true;
                    if (renderer.sharedMaterial != yellowMaterial) renderer.sharedMaterial = yellowMaterial;
                }
                visibleIds.Add(id);
            }

            staleIds.Clear();
            foreach (var item in highlighted)
                if (!visibleIds.Contains(item.Key))
                {
                    DetachHighlight(item.Value);
                    if (item.Value.Bolt && !IsCarburetorScrew(item.Value.Bolt) && item.Value.Bolt.isScrew &&
                        item.Value.Bolt.MaxStage > 0 && item.Value.Bolt.Stage >= item.Value.Bolt.MaxStage)
                        completedScrews[item.Key] = new CompletedScrew
                        {
                            Bolt = item.Value.Bolt,
                            Renderer = item.Value.Renderer,
                            Original = item.Value.Original
                        };
                    staleIds.Add(item.Key);
                }
            foreach (var id in staleIds) highlighted.Remove(id);

            staleIds.Clear();
            foreach (var item in completedScrews)
            {
                var screw = item.Value;
                if (!screw.Bolt || !screw.Renderer || IsCarburetorScrew(screw.Bolt) || screw.Bolt.Stage < screw.Bolt.MaxStage)
                {
                    staleIds.Add(item.Key);
                    continue;
                }
                if (screw.Renderer.sharedMaterial == yellowMaterial)
                {
                    screw.Renderer.sharedMaterial = screw.Original;
                    if (reportedRecoveredScrews.Add(item.Key))
                        Plugin.BoltLog.LogInfo("Cleared yellow highlight from fully tightened screw: " + screw.Bolt.name);
                }
            }
            foreach (var id in staleIds) completedScrews.Remove(id);

            if (Time.unscaledTime >= nextReport)
            {
                nextReport = Time.unscaledTime + 10f;
                Plugin.BoltLog.LogInfo($"Bolt scan: total={bolts.Length}, unfinished={unfinished}, nearby={nearby}, highlighted={highlighted.Count}, hovered={hoveredIds.Count}");
            }
        }
        catch (Exception ex)
        {
            Plugin.BoltLog.LogError("Native bolt highlight failed: " + ex);
            enabled = false;
        }
    }

    private void OnDestroy()
    {
        foreach (var item in highlighted.Values)
            DetachHighlight(item);
        if (yellowMaterial) UnityEngine.Object.Destroy(yellowMaterial);
        highlighted.Clear();
        completedScrews.Clear();
        reportedRecoveredScrews.Clear();
        carburetorScrewIds.Clear();
        carburetorRendererIds.Clear();
    }
}
