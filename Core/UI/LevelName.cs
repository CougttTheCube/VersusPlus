namespace VersusPlus.UI;
#pragma warning disable
using VersusPlus.Core;
using static VersusPlus.Core.Core;
using System;
using System.Collections.Generic;

using HarmonyLib;

using Il2CppReloaded;
using Il2CppReloaded.Data;
using Il2CppReloaded.DataModels;
using Il2CppReloaded.Gameplay;
using Il2CppReloaded.Services;
using Il2CppReloaded.TreeStateActivities;

using Il2CppSource.Controllers;
using Il2CppSource.DataModels;

using Il2CppSteamworks;

using Il2CppSystem.Numerics;

using Il2CppTekly.Localizations;

using Il2CppTMPro;
using Il2CppTMPro;

using MelonLoader;

using ReplantAPI;
using ReplantAPI.Managers;

using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

using static MelonLoader.MelonLogger;
using static VersusPlus.Helper.CoreHelper;

using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

using VersusPlus.Gameplay;
using UnityEngine.UIElements;
using Il2CppSystem.IO;
using Il2CppMono.Globalization.Unicode;
using Il2CppUI.Scripts;

internal class LevelName : MonoBehaviour
{
    private TextMeshProUGUI levelName;
    void Start(){
        Canvas customCanvas = gameObject.AddComponent<Canvas>();
        customCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        customCanvas.sortingOrder = 0;

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080); // Your baseline design resolution
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f; // 0.5 scales evenly based on both width and height

        // Panels/P_Gameplay_MainHUD/Canvas/Layout/Center/BottomRight/VS_ZombieTargets

        // Panels/P_Gameplay_MainHUD/Canvas/Layout/Center/BottomRight/FlagMeter/LevelLabel

        GameObject targetContainer = GameObject.Find("Panels/P_Gameplay_MainHUD/Canvas/Layout/Center/BottomRight/VS_ZombieTargets");
        GameObject originalTextContainer = GameObject.Find("Panels/P_Gameplay_MainHUD/Canvas/Layout/Center/BottomRight/FlagMeter/LevelLabel");

        if (targetContainer != null && originalTextContainer != null){

            GameObject textObj = new GameObject("LevelName");
            textObj.transform.SetParent(targetContainer.transform, false);
            textObj.transform.SetAsLastSibling();

            levelName = textObj.AddComponent<TextMeshProUGUI>();
            TextMeshProUGUI ogText = originalTextContainer.GetComponent<TextMeshProUGUI>();
            if (ogText != null)
            {
                // Copy all properties from original text
                levelName.CopyPropertiesFrom(ogText);

                // Get rect
                RectTransform ogRect = originalTextContainer.GetComponent<RectTransform>();
                RectTransform rect = textObj.GetComponent<RectTransform>();

                if (ogRect != null && rect != null)
                {
                    rect.anchorMin = ogRect.anchorMin;
                    rect.anchorMax = ogRect.anchorMax;
                    rect.pivot = ogRect.pivot;
                    rect.sizeDelta = ogRect.sizeDelta;
                    rect.anchoredPosition = ogRect.anchoredPosition;
                }
            }

            textObj.SetActive(true);

            // Dynamic text detection (based on current board instead of stage enum)
            // No need fallback cuz CopyPropertiesFrom did it
            if (isLevelDay()) levelName.text = "Versus Mode: Day";
            if (isLevelNight()) levelName.text = "Versus Mode: Night";
            if (isLevelPool()) levelName.text = "Versus Mode: Pool";
            if (isLevelFog()) levelName.text = "Versus Mode: Fog";
            if (isLevelRoof()) levelName.text = "Versus Mode: Roof";
        }

    }
}

public static class TextMeshProHelper
{
    public static void CopyPropertiesFrom(this TextMeshProUGUI target, TextMeshProUGUI source)
    {
        if (target == null || source == null) return;

        target.text = source.text;
        target.font = source.font;
        target.fontSharedMaterial = source.fontSharedMaterial;
        target.fontSize = source.fontSize;
        target.fontSizeMin = source.fontSizeMin;
        target.fontSizeMax = source.fontSizeMax;
        target.autoSizeTextContainer = source.autoSizeTextContainer;
        target.enableWordWrapping = source.enableWordWrapping;
        target.overflowMode = source.overflowMode;
        target.alignment = source.alignment;
        target.characterSpacing = source.characterSpacing;
        target.wordSpacing = source.wordSpacing;
        target.lineSpacing = source.lineSpacing;
        target.paragraphSpacing = source.paragraphSpacing;
        target.color = source.color;
        target.faceColor = source.faceColor;
        target.outlineColor = source.outlineColor;
        target.outlineWidth = source.outlineWidth;
        target.fontStyle = source.fontStyle;
        target.enableVertexGradient = source.enableVertexGradient;
        target.colorGradient = source.colorGradient;
        target.colorGradientPreset = source.colorGradientPreset;
        target.tintAllSprites = source.tintAllSprites;
        target.margin = source.margin;
    }
}
