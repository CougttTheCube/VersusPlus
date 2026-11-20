namespace VersusPlus.Helper;
#pragma warning disable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


using HarmonyLib;

using Il2Cpp;

using Il2CppBest.HTTP.SecureProtocol.Org.BouncyCastle.Tls;

using Il2CppGoogle.Protobuf.WellKnownTypes;

using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

using Il2CppMono.Security.Authenticode;

using Il2CppReloaded;
using Il2CppReloaded.Data;
using Il2CppReloaded.DataModels;
using Il2CppReloaded.DataModels;
using Il2CppReloaded.Gameplay;
using Il2CppReloaded.Input;
using Il2CppReloaded.Services;
using Il2CppReloaded.TreeStateActivities;

using Il2CppSentry;
using Il2CppSentry.Protocol;

using Il2CppSource.Controllers;
using Il2CppSource.DataModels;

using Il2CppSystem;
using Il2CppSystem.Numerics;
using Il2CppSystem.Reflection;

using Il2CppTekly.Injectors;
using Il2CppTekly.Localizations;

using Il2CppTMPro;

using MelonLoader;

using ReplantAPI;
using ReplantAPI.Managers;

using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

using VersusPlus.Patches;

using static Il2CppReloaded.Constants;
using static Il2CppSystem.Net.Http.Headers.Parser;
using static UnityEngine.ParticleSystem.PlaybackState;
using static VersusPlus.Core.Core;

using Vector2 = UnityEngine.Vector2;

public class CoreHelper : ReplantAPI
{
    internal static class ImpManager
    {
        // Store native pointers of Imps spawned from graves (I-Zombie Imps)
        public static readonly HashSet<System.IntPtr> GraveImps = new HashSet<System.IntPtr>();

        public const float FAST_IMP_SPEED = 0.87338448f; // I-Zombie Imp speed
        public const float SLOW_IMP_SPEED = 0.29112816f; // Normal Imp speed
    }

    // Add support to other stages
    // low priority: get actual pixelRow for /Roof stage
    public static void DieRow(int row, string level)
    {
        LawnMower inRow = LawnMowerManager.GetInRow(row);
        if (inRow == null)
        {
            //MelonLogger.Warning($"[ReplantAPI] LawnMowerManager.TriggerRow: no mower found in row {row}.");
        }
        else
        {
            if (level == "Day" || level == "Night"){
                if (row == 0) EffectsManager.Spawn(10, 160, ParticleEffect.JackExplode);
                if (row == 1) EffectsManager.Spawn(10, 260, ParticleEffect.JackExplode);
                if (row == 2) EffectsManager.Spawn(10, 360, ParticleEffect.JackExplode);
                if (row == 3) EffectsManager.Spawn(10, 460, ParticleEffect.JackExplode);
                if (row == 4) EffectsManager.Spawn(10, 560, ParticleEffect.JackExplode);
            } 
            else if (level == "Pool" || level == "Fog"){
                if (row == 0) EffectsManager.Spawn(10, 160, ParticleEffect.JackExplode);
                if (row == 1) EffectsManager.Spawn(10, 240, ParticleEffect.JackExplode);
                if (row == 2) EffectsManager.Spawn(10, 320, ParticleEffect.JackExplode);
                if (row == 3) EffectsManager.Spawn(10, 400, ParticleEffect.JackExplode);
                if (row == 4) EffectsManager.Spawn(10, 480, ParticleEffect.JackExplode);
                if (row == 5) EffectsManager.Spawn(10, 560, ParticleEffect.JackExplode);
            } 
            else if (level == "Roof"){
                if (row == 0) EffectsManager.Spawn(10, 160, ParticleEffect.JackExplode);
                if (row == 1) EffectsManager.Spawn(10, 260, ParticleEffect.JackExplode);
                if (row == 2) EffectsManager.Spawn(10, 360, ParticleEffect.JackExplode);
                if (row == 3) EffectsManager.Spawn(10, 460, ParticleEffect.JackExplode);
                if (row == 4) EffectsManager.Spawn(10, 560, ParticleEffect.JackExplode);
            }

            inRow.Die();
            PlaySFX(Constants.Sound.SOUND_EXPLOSION);
        }
    }



    // Spawn a zombie directly in the house -> Zombies win
    public static void ZombieWin(){
        var board = BoardManager.Board;
        if (board != null)
        {
            ZombieManager.SpawnAtCell(ZombieType.Normal, -2, 2);

            var activity = UnityEngine.Object.FindObjectOfType<GameplayActivity>();
            if (activity != null)
            {
                activity.m_audioService.PlayMusic(MusicTune.None, 0, 0);
                activity.m_audioService.PlaySample(Constants.Sound.SOUND_EVILLAUGH, false);
                activity.m_audioService.PlaySample(Constants.Sound.SOUND_SCREAM, false);

            }
            EffectsManager.Spawn(410, 355, ParticleEffect.ScreenFlash);
            BoardManager.Board.mX = 0;


        }
    }


    // Kill the Target zombies -> Plants win
    public static void PlantWin()
    {
        var board = BoardManager.Board;
        if (board != null)
        {
            var focusCircle = GameObject.Find("Area1-Day(Clone)/P_FocusCircle(Clone)/Canvas");
            if (focusCircle != null)
            {
                focusCircle.SetActive(false);
            }
            foreach (var zombie in board.GetZombies())
            {
                if (zombie == null || zombie.mDead) continue;

                if (zombie.mZombieType == ZombieType.Target)
                {
                    zombie.TakeDamage(99999, DamageFlags.DoesntLeaveBody);
                    zombie.TakeDamage(99999, DamageFlags.DoesntLeaveBody);
                    zombie.TakeDamage(99999, DamageFlags.DoesntLeaveBody);
                    zombie.TakeDamage(99999, DamageFlags.DoesntLeaveBody);
                    zombie.TakeDamage(99999, DamageFlags.DoesntLeaveBody);
                    zombie.TakeDamage(99999, DamageFlags.DoesntLeaveBody);
                    zombie.TakeDamage(99999, DamageFlags.DoesntLeaveBody);
                }
            }

            var activity = UnityEngine.Object.FindObjectOfType<GameplayActivity>();
            if (activity != null)
            {
                activity.m_audioService.PlayMusic(MusicTune.None, 0, 0);
                activity.m_audioService.PlaySample(Constants.Sound.SOUND_CHIME, false);
                activity.m_audioService.PlaySample(Constants.Sound.SOUND_GARGANTUDEATH, false);

            }
            EffectsManager.Spawn(410, 355, ParticleEffect.ScreenFlash);
        }

    }



    // Text enumerator
    public static System.Collections.IEnumerator WaitForChaosMessage()
    {
        // Wait exactly 1.5 seconds
        yield return new WaitForSecondsRealtime(5f);
        AdviceManager.ShowAdvice("So, you have chosen death...", MessageStyle.TutorialLevel1, AdviceType.None);
        AdviceManager.SetDuration(500);
    }

    // Doom-shroom spawn enumerator
    // low priority: Roof
    public static System.Collections.IEnumerator SpawnDoomShroom(string level)
    {
        int random, random2;
        for (int i = 1; i < 8; i++)
        {
            random = UnityEngine.Random.Range(0, 5);
            random2 = UnityEngine.Random.Range(0, 5);
            if (level == "Pool") random2 = UnityEngine.Random.Range(0, 6);

            while (random == random2) { 
                random2 = UnityEngine.Random.Range(0, 5);
                if (level == "Pool") random2 = UnityEngine.Random.Range(0, 6);
            }

            if (i <= 5)
            {
                if (i == 5 && BloomConfig.TestEnum3.Value == Stage.Night) continue; //skip spawning on gravestone column
                if (i % 2 == 0)
                {
                    PlantManager.Spawn(i, random, SeedType.Doomshroom);
                    PlantManager.Spawn(i, random2, SeedType.Doomshroom);

                    if (BloomConfig.TestEnum3.Value != Stage.Night)
                    {
                        PlantManager.Spawn(i, random, SeedType.InstantCoffee);
                        PlantManager.Spawn(i, random2, SeedType.InstantCoffee);
                    }
                    if (level == "Pool"){
                        if (random == 2 || random == 3) PlantManager.Spawn(i, random, SeedType.Lilypad);
                        if (random2 == 2 || random2 == 3) PlantManager.Spawn(i, random2, SeedType.Lilypad);
                    }
                    
                }
                else
                {
                    PlantManager.Spawn(i, random, SeedType.Doomshroom);
                    if (BloomConfig.TestEnum3.Value != Stage.Night) PlantManager.Spawn(i, random, SeedType.InstantCoffee);
                    if (level == "Pool"){
                        if (random == 2 || random == 3) PlantManager.Spawn(i, random, SeedType.Lilypad);
                    }
                        
                }
            }
            else
            {
                PlantManager.Spawn(i, random, SeedType.Doomshroom);
                PlantManager.Spawn(i, random2, SeedType.Doomshroom);

                if (BloomConfig.TestEnum3.Value != Stage.Night)
                {
                    PlantManager.Spawn(i, random, SeedType.InstantCoffee);
                    PlantManager.Spawn(i, random2, SeedType.InstantCoffee);
                }
            }
            yield return new WaitForSecondsRealtime(0.15f);
        }
    }



    public static void MovePlantTitle(float xOffset, float yOffset)
    {
        GameObject titleObj = Resources.FindObjectsOfTypeAll<GameObject>()
        .FirstOrDefault(g => g.name == "Title" &&
                             g.transform.parent != null &&
                             g.transform.parent.name == "SidePlants");

        if (titleObj != null)
        {
            RectTransform rect = titleObj.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.localPosition = new UnityEngine.Vector3(xOffset, yOffset, 0);
                //MelonLogger.Msg("Moved plant title!!");
            }
        }

        GameObject titleObj2 = Resources.FindObjectsOfTypeAll<GameObject>()
        .FirstOrDefault(g => g.name == "Title" &&
                             g.transform.parent != null &&
                             g.transform.parent.name == "SideZombies");

        if (titleObj2 != null)
        {
            RectTransform rect2 = titleObj2.GetComponent<RectTransform>();
            if (rect2 != null)
            {
                rect2.localPosition = new UnityEngine.Vector3(90f, -461.5f, 0f);
                //MelonLogger.Msg("Moved zombie title!!");
            }
        }


    }

    public static void CameraZooming(int value){
        if (Camera.main != null)
        {
            Camera.main.orthographicSize = value;
        }
    }

    public static void FlipZombieAvatar()
    {
        GameObject titleObj = Resources.FindObjectsOfTypeAll<GameObject>()
        .FirstOrDefault(g => g.name == "ZombieAvatar" &&
                             g.transform.parent != null &&
                             g.transform.parent.name == "PlayerAvatar");

        if (titleObj != null)
        {
            RectTransform rect = titleObj.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.localScale = new UnityEngine.Vector3(-1, 1, 1);
                rect.localPosition = new UnityEngine.Vector3(4f, 7.2f, 0);
                //MelonLogger.Msg("Flipped zombie avatar!");
            }
        }
    }

    public static void MoveChooseYourPlantHeader()
    {
        GameObject titleObj = Resources.FindObjectsOfTypeAll<GameObject>()
        .FirstOrDefault(g => g.name == "Header" &&
                             g.transform.parent != null &&
                             g.transform.parent.name == "SeedChooser");

        if (titleObj != null)
        {
            RectTransform rect = titleObj.GetComponent<RectTransform>();
            if (rect != null)
            {
                //rect.localPosition = new UnityEngine.Vector3(0f, 769f, 0);
                // New header pos
                rect.localPosition = new UnityEngine.Vector3(0f, 910f, 0);
                //MelonLogger.Msg("Moved ChooseYourPlant header!");
            }
        }

        GameObject titleObj2 = Resources.FindObjectsOfTypeAll<GameObject>()
        .FirstOrDefault(g => g.name == "Header" &&
                             g.transform.parent != null &&
                             g.transform.parent.name == "SeedChooser_Player2");

        if (titleObj2 != null)
        {
            RectTransform rect2 = titleObj2.GetComponent<RectTransform>();
            if (rect2 != null)
            {
                //rect.localPosition = new UnityEngine.Vector3(0f, 769f, 0);
                // New header pos
                rect2.localPosition = new UnityEngine.Vector3(0f, 900f, 0);
                //MelonLogger.Msg("Moved ChooseYourPlant header!");
            }
        }
    }

    public static void MovePlantGrids()
    {


        GameObject titleObj = Resources.FindObjectsOfTypeAll<GameObject>()
        .FirstOrDefault(g => g.name == "SeedChooser" &&
                             g.transform.parent != null &&
                             g.transform.parent.name == "Panel");

        Transform gridTransform = titleObj.transform.Find("Grid");
        if (gridTransform != null)
        {
            RectTransform rect = gridTransform.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.localPosition = new UnityEngine.Vector3(0f, 758.6f ,0f);
            }
            //MelonLogger.Msg("Moved grids!");
        }


        Transform backgroundTrans = titleObj.transform.Find("Background");

        if (backgroundTrans != null)
        {
            RectTransform rect2 = backgroundTrans.GetComponent<RectTransform>();
            if (rect2 != null)
            {
                // New header pos
                rect2.localPosition = new UnityEngine.Vector3(0f, 20f, 0f);
                rect2.sizeDelta = new UnityEngine.Vector2(0f, 250f);
                //MelonLogger.Msg("adjusted background size!");
            }
        }

        Transform scrimTrans = titleObj.transform.Find("Scrim");

        if (scrimTrans != null)
        {
            RectTransform rect2 = scrimTrans.GetComponent<RectTransform>();
            if (rect2 != null)
            {
                // New header pos
                rect2.localPosition = new UnityEngine.Vector3(0f, 20f, 0f);
                rect2.sizeDelta = new UnityEngine.Vector2(0f, 250f);
                //MelonLogger.Msg("adjusted scrim");
            }
        }
    }


    public static void MoveZombieGrids()
    {


        GameObject titleObj = Resources.FindObjectsOfTypeAll<GameObject>()
        .FirstOrDefault(g => g.name == "SeedChooser_Player2" &&
                             g.transform.parent != null &&
                             g.transform.parent.name == "Panel");

        Transform gridTransform = titleObj.transform.Find("Grid");
        if (gridTransform != null)
        {
            RectTransform rect = gridTransform.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.localPosition = new UnityEngine.Vector3(0f, 748.7f, 0f);
            }
            //MelonLogger.Msg("Moved grids!");
        }


        Transform backgroundTrans = titleObj.transform.Find("Background");

        if (backgroundTrans != null)
        {
            RectTransform rect2 = backgroundTrans.GetComponent<RectTransform>();
            if (rect2 != null)
            {
                // New header pos
                rect2.localPosition = new UnityEngine.Vector3(0f, 20f, 0f);
                rect2.sizeDelta = new UnityEngine.Vector2(0f, 250f);
                //MelonLogger.Msg("adjusted background size!");
            }
        }

        Transform scrimTrans = titleObj.transform.Find("Scrim");

        if (scrimTrans != null)
        {
            RectTransform rect2 = scrimTrans.GetComponent<RectTransform>();
            if (rect2 != null)
            {
                // New header pos
                rect2.localPosition = new UnityEngine.Vector3(0f, 20f, 0f);
                rect2.sizeDelta = new UnityEngine.Vector2(0f, 250f);
                //MelonLogger.Msg("adjusted scrim");
            }
        }
    }

    public static void IncreaseTopControllerSize(){
        GameObject titleObj = Resources.FindObjectsOfTypeAll<GameObject>()
        .FirstOrDefault(g => g.name == "Graphic" &&
                         g.transform.parent != null &&
                         g.transform.parent.name == "ControllerTop");

        if (titleObj != null)
        {
            RectTransform rect = titleObj.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.localScale = new UnityEngine.Vector3(1.14f, 1.14f, 0);
                //MelonLogger.Msg("Moved Zombie panel!");
            }
        }
    }
    public static void IncreaseBottomControllerSize()
    {
        GameObject titleObj = Resources.FindObjectsOfTypeAll<GameObject>()
        .FirstOrDefault(g => g.name == "Graphic" &&
                         g.transform.parent != null &&
                         g.transform.parent.name == "ControllerBottom");

        if (titleObj != null)
        {
            RectTransform rect = titleObj.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.localScale = new UnityEngine.Vector3(1.14f, 1.14f, 0);
                rect.localPosition = new UnityEngine.Vector3(0f, 20f, 0);
                //MelonLogger.Msg("Moved Zombie panel!");
            }
        }
    }



    public static void MoveZombiePanel()
    {
        GameObject titleObj = Resources.FindObjectsOfTypeAll<GameObject>()
        .FirstOrDefault(g => g.name == "Background" &&
                             g.transform.parent != null &&
                             g.transform.parent.name == "SideZombies");

        if (titleObj != null)
        {
            RectTransform rect = titleObj.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.localPosition = new UnityEngine.Vector3(40f, -26f, 0);
                //MelonLogger.Msg("Moved Zombie panel!");
            }
        }
    }



    public static void saveCostOnce(){
        if (saveMushroomCostsOnce) return;


        var allDefs = UnityEngine.Resources.FindObjectsOfTypeAll(Il2CppType.Of<PlantDefinition>());
        if (allDefs == null || allDefs.Length == 0) return;

        foreach (var obj in allDefs)
        {
            var def = obj.Cast<PlantDefinition>();
            if (!isMushroomSpecial(def.m_seedType)) continue;
            if (MushroomCost.ContainsKey(def.m_seedType)) continue;

            MushroomCost[def.m_seedType] = def.m_versusCost;
        }

        bool allZero = MushroomCost.Count > 0 && MushroomCost.Values.All(v => v == 0);
        if (!allZero) saveMushroomCostsOnce = true;
    }


    public static void ApplyMushroomCost_Rework(bool isNightorFog){
        var allDefs = UnityEngine.Resources.FindObjectsOfTypeAll(Il2CppType.Of<PlantDefinition>());

        if (allDefs == null || allDefs.Length == 0) return;

        foreach (var obj in allDefs)
        {
            var def = obj.Cast<PlantDefinition>();
            if (!isMushroomSpecial(def.m_seedType)) continue;
            def.m_versusCost = isNightorFog ? MushroomCost[def.m_seedType] + 25 : MushroomCost[def.m_seedType];
        }
    }
    



    public static void PlaySFX(Sound sound){
        var activity = UnityEngine.Object.FindObjectOfType<GameplayActivity>();
        if (activity != null)
        {
            activity.m_audioService.PlaySample(sound);
        }
    }



    // Check level
    public static bool isLevelDay()
    {
        var board = BoardManager.Board;
        if (board == null) return false;

        if (!board.StageHasPool() &&
        !board.StageHasFog() &&
        !board.StageHasRoof() &&
        !board.StageIsNight()) return true;

        return false;
    }

    public static bool isLevelNight()
    {
        var board = BoardManager.Board;
        if (board == null) return false;

        if (!board.StageHasPool() &&
        !board.StageHasFog() &&
        !board.StageHasRoof() &&
        board.StageIsNight()) return true;

        return false;

    }
    public static bool isLevelPool(){
        var board = BoardManager.Board;
        if (board == null) return false;

        if (board.StageHasPool() && 
        !board.StageHasFog() &&
        !board.StageHasRoof() &&
        !board.StageIsNight()) return true;

        return false;
    }
    public static bool isLevelFog()
    {
        var board = BoardManager.Board;
        if (board == null) return false;

        if (!board.StageHasPool() &&
        board.StageHasFog() &&
        !board.StageHasRoof() &&
        !board.StageIsNight()) return true;

        return false;
    }
    public static bool isLevelRoof()
    {
        var board = BoardManager.Board;
        if (board == null) return false;

        if (!board.StageHasPool() &&
        !board.StageHasFog() &&
        board.StageHasRoof() &&
        !board.StageIsNight()) return true;

        return false;
    }
    public static bool isMushroom(SeedType theSeedType)
    {
        if (theSeedType == SeedType.Gravebuster) return false;
        return (8 <= (int)theSeedType && (int)theSeedType <= 15) ||
        theSeedType == SeedType.Seashroom ||
        theSeedType == SeedType.Magnetshroom ||
        theSeedType == SeedType.Gloomshroom;
    }

    public static bool isMushroomSpecial(SeedType theSeedType){
        return (8 <= (int)theSeedType && (int)theSeedType <= 15) ||
        theSeedType == SeedType.Seashroom ||
        theSeedType == SeedType.Magnetshroom ||
        theSeedType == SeedType.Gloomshroom ||
        theSeedType == SeedType.Twinsunflower;
    }
}
