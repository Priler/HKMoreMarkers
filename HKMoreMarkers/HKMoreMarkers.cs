using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine;

[BepInPlugin("com.yourname.hkmoremarkers", "HK More Markers", "1.0.2")]
public class HKMoreMarkers : BaseUnityPlugin
{
    internal new static ManualLogSource Logger;
    static public int baseMarkersPerColor = 6;
    static public int additionalMarkersPerColor = 100 - 6;
    static public float markersScale = 0.4f;
    static public bool isNewMarkersInitialized = false;
    static public bool isSpareMarkersUpdated = false;

    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo("Plugin loaded and initialized.");

        Harmony.CreateAndPatchAll(typeof(HKMoreMarkers), null);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameMap), "Start")]
    private static void StartPostfix(GameMap __instance)
    {
        // if (isNewMarkersInitialized) return;
        // isNewMarkersInitialized = true;

        GameObject origBlue = __instance.gameObject.transform.Find("Map Markers/B1").gameObject;
        GameObject origRed = __instance.gameObject.transform.Find("Map Markers/R1").gameObject;
        GameObject origWhite = __instance.gameObject.transform.Find("Map Markers/W1").gameObject;
        GameObject origYellow = __instance.gameObject.transform.Find("Map Markers/Y1").gameObject;

        List<GameObject> listMarkersBlue = new List<GameObject>(__instance.mapMarkersBlue);
        List<GameObject> listMarkersRed = new List<GameObject>(__instance.mapMarkersRed);
        List<GameObject> listMarkersWhite = new List<GameObject>(__instance.mapMarkersWhite);
        List<GameObject> listMarkersYellow = new List<GameObject>(__instance.mapMarkersYellow);

        for (int i = 0; i < 6; i++)
        {
            // change the scale of base markers
            listMarkersBlue[i].transform.localScale = new Vector3(markersScale, markersScale, markersScale);
            // listMarkersBlue[i].GetComponent<InvMarker>().id = i;

            listMarkersRed[i].transform.localScale = new Vector3(markersScale, markersScale, markersScale);
            // listMarkersRed[i].GetComponent<InvMarker>().id = i;

            listMarkersWhite[i].transform.localScale = new Vector3(markersScale, markersScale, markersScale);
            // listMarkersWhite[i].GetComponent<InvMarker>().id = i;

            listMarkersYellow[i].transform.localScale = new Vector3(markersScale, markersScale, markersScale);
            // listMarkersYellow[i].GetComponent<InvMarker>().id = i;
        }

        for (int i = 0; i < additionalMarkersPerColor; i++)
        {
            int useNum = i + (baseMarkersPerColor + 1); // W1 - W6, so start at W7
            GameObject copyBlue = GameObject.Instantiate(origBlue, origBlue.transform.parent);
            copyBlue.name = $"B{useNum}";
            copyBlue.transform.localScale = new Vector3(markersScale, markersScale, markersScale);
            var collider = copyBlue.transform.GetChild(0);
            collider.GetComponent<InvMarker>().id = useNum - 1;
            collider.localScale = new Vector3(markersScale, markersScale, markersScale);
            listMarkersBlue.Add(copyBlue);

            GameObject copyRed = GameObject.Instantiate(origRed, origRed.transform.parent);
            copyRed.name = $"R{useNum}";
            copyRed.transform.localScale = new Vector3(markersScale, markersScale, markersScale);
            collider = copyRed.transform.GetChild(0);
            collider.GetComponent<InvMarker>().id = useNum - 1;
            collider.localScale = new Vector3(markersScale, markersScale, markersScale);
            listMarkersRed.Add(copyRed);

            GameObject copyWhite = GameObject.Instantiate(origWhite, origWhite.transform.parent);
            copyWhite.name = $"W{useNum}";
            copyWhite.transform.localScale = new Vector3(markersScale, markersScale, markersScale);
            collider = copyWhite.transform.GetChild(0);
            collider.GetComponent<InvMarker>().id = useNum - 1;
            collider.localScale = new Vector3(markersScale, markersScale, markersScale);
            listMarkersWhite.Add(copyWhite);

            GameObject copyYellow = GameObject.Instantiate(origYellow, origYellow.transform.parent);
            copyYellow.name = $"Y{useNum}";
            copyYellow.transform.localScale = new Vector3(markersScale, markersScale, markersScale);
            collider = copyYellow.transform.GetChild(0);
            collider.GetComponent<InvMarker>().id = useNum - 1;
            collider.localScale = new Vector3(markersScale, markersScale, markersScale);
            listMarkersYellow.Add(copyYellow);
        }

        __instance.mapMarkersBlue = listMarkersBlue.ToArray();
        __instance.mapMarkersRed = listMarkersRed.ToArray();
        __instance.mapMarkersWhite = listMarkersWhite.ToArray();
        __instance.mapMarkersYellow = listMarkersYellow.ToArray();

        // __instance.SetupMapMarkers();
    }

    //[HarmonyPostfix]
    //[HarmonyPatch(typeof(MapMarkerMenu), "AddToCollidingList")]
    //private static void AddToCollidingListPostfix(MapMarkerMenu __instance, GameObject go)
    //{
    //    var invMarker = go.GetComponent<InvMarker>();
    //    Logger.LogInfo($"Added to colliding: {go.name}, ID={invMarker?.id}, Colour={invMarker?.colour}");
    //}

    //[HarmonyPostfix]
    //[HarmonyPatch(typeof(MapMarkerMenu), "RemoveFromCollidingList")]
    //private static void RemoveFromCollidingListPostfix(MapMarkerMenu __instance, GameObject go)
    //{
    //    var invMarker = go.GetComponent<InvMarker>();
    //    Logger.LogInfo($"Removed from colliding: {go.name}, ID={invMarker?.id}, Colour={invMarker?.colour}");
    //}

    [HarmonyPostfix]
    [HarmonyPatch(typeof(MapMarkerMenu), "Open")]
    private static void PositionCompassPostfix(MapMarkerMenu __instance)
    {
        if (isSpareMarkersUpdated) return;
        isSpareMarkersUpdated = true;

        // update spare markers count
        var tInst = Traverse.Create(__instance);
        var tPD = tInst.Field("pd").GetValue<PlayerData>();

        tPD.spareMarkers_r = (baseMarkersPerColor + additionalMarkersPerColor) - tPD.placedMarkers_r.Count;
        tPD.spareMarkers_b = (baseMarkersPerColor + additionalMarkersPerColor) - tPD.placedMarkers_b.Count;
        tPD.spareMarkers_y = (baseMarkersPerColor + additionalMarkersPerColor) - tPD.placedMarkers_y.Count;
        tPD.spareMarkers_w = (baseMarkersPerColor + additionalMarkersPerColor) - tPD.placedMarkers_w.Count;
        tInst.Method("UpdateAmounts").GetValue();

        var tGM = tInst.Field("gameMap").GetValue<GameMap>();

        // update
        // tGM.Method("SetupMapMarkers").GetValue();
    }
}