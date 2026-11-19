namespace VersusPlus.Patches;
#pragma warning disable
// D1GQ - Fume-shroom Piercing Logic Fix [Old Code]:
// https://github.com/D1GQ/ReplantedOnline/commit/17c472c1fcf00d568b7e47209285e94d2ced7cfb

// D1GQ - Hypnotized Zombie Fix [Old Code]
// https://github.com/D1GQ/ReplantedOnline/blob/3f1fe17378ec0c98ab9866aa74bb775a3fd71ff6/src/Patches/Reloaded/Gameplay/Versus/Zombies/ZombiePatch.cs#L13

// D1GQ - Initial brain production Fix
// https://github.com/D1GQ/ReplantedOnline/commit/c7fc482433a6c4d36640e84c5eca3ae4e6733c38




using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.CompilerServices;

using HarmonyLib;

using Il2Cpp;

using Il2CppBest.HTTP.SecureProtocol.Org.BouncyCastle.Bcpg;

using Il2CppReloaded;
using Il2CppReloaded.Data;
using Il2CppReloaded.DataModels;
using Il2CppReloaded.Gameplay;
using Il2CppReloaded.Services;
using Il2CppReloaded.Services.StreamPlayService;
using Il2CppReloaded.TreeStateActivities;

using Il2CppSource.Binders;
using Il2CppSource.Controllers;
using Il2CppSource.DataModels;

using Il2CppSystem.Numerics;

using Il2CppTekly.Injectors;

using Il2CppTMPro;

using MelonLoader;

using ReplantAPI.Managers;

using UnityEngine;
using UnityEngine.UI;

using VersusPlus.Core;
using VersusPlus.UI;

using static Il2CppReloaded.Constants;
using static MelonLoader.MelonLogger;
using static VersusPlus.Core.Core;
using static VersusPlus.Helper.CoreHelper;
using static VersusPlus.UI.Timer;

using Common = Il2CppReloaded.Gameplay.Common;
using Vector2 = UnityEngine.Vector2;
using Zombie = Il2CppReloaded.Gameplay.Zombie;

public sealed class Patch2 : MelonMod
{
    public override void OnInitializeMelon()
    {
        this.LoggerInstance.Msg("Loading Versus Important patches...");

    }
    public static class isFumeshroomAttacking
    {
        public static bool IsFumeshroomAttacking = false;
        public static bool IsFumeshroomAttacking_Col4 = false;
    }


    [HarmonyPatch(typeof(Plant), nameof(Plant.Fire))]
    public static class FumeshroomAttackScopePatch
    {
        [HarmonyPrefix]
        public static void Prefix(Plant __instance)
        {
            if (__instance.mSeedType == SeedType.Fumeshroom)
            {
                isFumeshroomAttacking.IsFumeshroomAttacking = true;
                if (__instance.mPlantCol <= 4) isFumeshroomAttacking.IsFumeshroomAttacking_Col4 = true;
                //MelonLogger.Msg("Fume-shroom fires!");
            }



        }

        [HarmonyPostfix]
        public static void Postfix()
        {
            isFumeshroomAttacking.IsFumeshroomAttacking = false;
            isFumeshroomAttacking.IsFumeshroomAttacking_Col4 = false;
            //MelonLogger.Msg("Fume-shroom stops firing!");
        }
    }





    // Hypnotized zombies will not eat target and gravestone
    // Fume-shroom will not hit thru gravestones and targets behind one
    // D1GQ
    [HarmonyPatch]
    internal static class ZombieEat_Fumeshroom_Patch
    {
        [HarmonyPatch(typeof(Zombie), nameof(Zombie.EatZombie))]
        [HarmonyPrefix]
        private static bool Zombie_EatZombie_Prefix(Zombie __instance, Zombie theZombie)
        {
            if (__instance.mMindControlled)
            {
                if (theZombie.mZombieType == ZombieType.Gravestone ||
                theZombie.mZombieType == ZombieType.Target)
                {
                    return false;
                }
            }
            return true;
        }



        [HarmonyPatch]
        [HarmonyPatch(typeof(Zombie), nameof(Zombie.GetZombieRect))]
        [HarmonyPostfix]
        private static void Zombie_Fumeshroom_Postfix(Zombie __instance, ref Rect __result)
        {
            // Make Target Zombies and Gravestones invulnerable when behind another gravestone
            // This is a direct fix to Fumeshroom OP piercing logic
            // Only fires this when Fume-shroom is attacking -> fix Starfruit projectiles go thru gravestones behind
            if (!isFumeshroomAttacking.IsFumeshroomAttacking) return;
            if (__instance.mZombieType != ZombieType.Gravestone && __instance.mZombieType != ZombieType.Target) return;

            foreach (var gravestone in __instance.mBoard.m_vsGravestones)
            {
                // Check if Gravestone is in the same row of zombie 
                if (gravestone == __instance) continue;
                if (gravestone.mRow != __instance.mRow) continue;

                // Check if Gravestone is in front of zombie
                if (gravestone.mPosX < __instance.mPosX)
                {
                    if (gravestone.mZombiePhase != ZombiePhase.RisingFromGrave)
                    {
                        __result.position = new Vector2(-9999f, -9999f);
                        break;

                    }
                }
            }
        }
    }


    // Initial brain production ranging from 4.8 - 11 seconds 
    // D1GQ
    [HarmonyPatch]
    internal static class Gravestone_InitBrainRate_Patch
    {
        [HarmonyPatch(typeof(Zombie), nameof(Zombie.UpdateGravestone))]
        [HarmonyPrefix]
        private static void Zombie_UpdateGravestone_Prefix(Zombie __instance)
        {
            if (!BloomConfig.TestBoolInput6.Value) return;
            if (__instance.mZombieType != ZombieType.Gravestone) return;

            if (__instance.mZombiePhase == ZombiePhase.ZombieNormal)
            {
                __instance.mZombiePhase = (ZombiePhase)100;
                __instance.mPhaseCounter = UnityEngine.Random.Range(1200, 2750);
            }
        }
    }

    
    // Gravestones and Targets don't take splash damage
    [HarmonyPatch]
    internal static class Gravestone_Target_SplashDamagePatch
    {
        [HarmonyPatch(typeof(Projectile), nameof(Projectile.IsZombieHitBySplash))]
        [HarmonyPostfix]
        private static void Projectile_IsZombieHitBySplash_Postfix(Projectile __instance, Zombie theZombie, ref bool __result)
        {
            if (__instance.mProjectileType != ProjectileType.Melon &&
            __instance.mProjectileType != ProjectileType.Wintermelon) return;

            // Prevent target zombies and gravestones from taking splash damage
            if (theZombie.mZombieType == ZombieType.Target || theZombie.mZombieType == ZombieType.Gravestone)
            {
                // Get best real zombie in row, ignore splash damage if zombie about to be hit by splash isnt the same as BRZ
                Zombie theRealZombie = getBestRealZombieInRow(__instance.mBoard, __instance.mRow);
                if (theRealZombie != null && theRealZombie != theZombie){
                   __result = false;
                    return;
                }

                // No splash damage if gravestone and target is on different row
                if (__instance.mRow != theZombie.mRow)
                {             
                    __result = false;
                    return;
                }
            }
        }
    }





    // Puff-shroom no longer targets Target Zombie when on column 6 or less
    // Fume-shroom no longer targets Target Zombie when on column 5 or less


    [HarmonyPatch(typeof(Plant), nameof(Plant.FindTargetZombie))]
    public static class Plant_FindTargetZombie_Puffshroom_Fumeshroom_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(Plant __instance, ref Zombie __result)
        {
            if (__instance.mSeedType != SeedType.Puffshroom)
                return;

            if (__result != null && __result.mZombieType == ZombieType.Target)
            {
                if (__instance.mPlantCol <= 5)
                {
                    __result = null;
                }
            }
        }


        [HarmonyPostfix]
        public static void Postfix2(Plant __instance, ref Zombie __result)
        {
            if (__instance.mSeedType != SeedType.Fumeshroom)
                return;

            if (__result != null && __result.mZombieType == ZombieType.Target)
            {
                if (__instance.mPlantCol <= 4)
                {
                    __result = null;
                }
            }

        }
    }

    // Fume-shroom no longer hits Target when on column 5 or less
    [HarmonyPatch(typeof(Zombie), nameof(Zombie.TakeDamage))]
    internal static class TakeDamage_FumeshroomFix
    {
        [HarmonyPrefix]
        private static void Zombie_TakeDamage_Prefix(Zombie __instance, ref int theDamage, ref DamageFlags theDamageFlags)
        {
            if (__instance.mZombieType != ZombieType.Target) return;
            if (isFumeshroomAttacking.IsFumeshroomAttacking_Col4)
            {
                theDamage = 0;
                theDamageFlags = DamageFlags.DoesntCauseFlash;
            }
        }
    }



    // Zomboss issue ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // or maybe not

    [HarmonyPatch(typeof(Plant), nameof(Plant.FindTargetZombie))]
    public static class PultTargetingPatch
    {
        // Catapult plants prioritize zombies over gravestones

        [HarmonyPostfix]
        public static void Postfix(Plant __instance, ref Zombie __result)
        {
            if (__instance.mBoard == null || !__instance.mBoard.mApp.IsVersusMode()) return;

            if (!(__instance.mSeedType == SeedType.Cabbagepult ||
                  __instance.mSeedType == SeedType.Kernelpult ||
                  __instance.mSeedType == SeedType.Melonpult ||
                  __instance.mSeedType == SeedType.Wintermelon)) return;

            if (__result == null || 
            (__result.mZombieType != ZombieType.Gravestone && __result.mZombieType != ZombieType.Target))
                return;

            Zombie bestRealZombie = getBestRealZombieInRow(__instance.mBoard, __instance.mRow, __instance.mX);

            // If null then result would be Gravestone/Target
            if (bestRealZombie != null)
            {
                __result = bestRealZombie;
                //MelonLogger.Msg("Zombie nearest:" + bestRealZombie.mZombieType);
            }
        }
    }

    [HarmonyPatch(typeof(Projectile), nameof(Projectile.FindCollisionTarget))]
    internal static class xd{
        [HarmonyPostfix]
        public static void Postfix(Projectile __instance, ref Zombie __result)
        {
            if (__instance == null || __instance.mBoard == null) return;

            if (__instance.mProjectileType == ProjectileType.Cabbage ||
            __instance.mProjectileType == ProjectileType.Kernel ||
            __instance.mProjectileType == ProjectileType.Butter ||
            __instance.mProjectileType == ProjectileType.Wintermelon ||
            __instance.mProjectileType == ProjectileType.Melon)
            {


                if (__result != null) 
                    //MelonLogger.Msg("Zombie before collided with projectile:" + __result.mZombieType);

                if (__result != null &&
                   (__result.mZombieType == ZombieType.Gravestone || __result.mZombieType == ZombieType.Target))
                {
                    Zombie bestRealZombie = getBestRealZombieInRow(__instance.mBoard, __result.mRow);
                    if (bestRealZombie != null)
                    {
                        __result = bestRealZombie;
                        //MelonLogger.Msg("Zombie collided with projectile:" + bestRealZombie.mZombieType);

                    }
                }
            }        
        }
    }
    


    public static Zombie getBestRealZombieInRow(Board board, int row, float plantX = -9999f){
        if (board == null) return null;

        Zombie bestRealZombie = null;
        float lowestX = 99999f;

        foreach (var zombie in board.GetZombies()) // Thank you D1GQ for GetZombies extension
        {
            if (zombie == null || zombie.mDead || zombie.mRow != row 
            || zombie.mMindControlled || zombie.mZombiePhase == ZombiePhase.RisingFromGrave || zombie.IsDeadOrDying())
                continue;

            if (zombie.mZombieType == ZombieType.Gravestone ||
                zombie.mZombieType == ZombieType.Target ||
                zombie.mZombieType == ZombieType.Balloon
                )
                continue;

            // Make sure the zombie is actually in front of the plant
            if (zombie.mPosX > plantX)
            {
                // Find the one furthest left
                if (zombie.mPosX < lowestX)
                {
                    lowestX = zombie.mPosX;
                    bestRealZombie = zombie;
                }
            }
        }
        return bestRealZombie;
    }


    // Prevents clearing board (at plants only for some reason) at end of game
    [HarmonyPatch(typeof(VersusMode), nameof(VersusMode.ClearBoard))]
    internal static class clearboard
    {
        [HarmonyPrefix]
        private static bool Prefix()
        {
            return false;
        }
    }

    // Fix Versus Time starting incorrectly
    [HarmonyPatch(typeof(VersusMode), nameof(VersusMode.Update))]
    internal static class SuddenDeathForcePatch
    {
        [HarmonyPostfix]
        private static void Postfix(VersusMode __instance)
        {
            if (__instance == null) return;
            if (BoardManager.Board == null) return;

            if (Timer.elapsedTime == 0) __instance.m_versusTime = 0;
        }
    }

    // Select Sunflower to swap
    // ts just mumbo jumbo code, need to fix

    [HarmonyPatch(typeof(ChosenSeed), nameof(ChosenSeed.Selected))]
    internal static class ChosenSeedPatch
    {
        public static bool hasRun = false;
        [HarmonyPrefix]

        private static void Prefix(SeedChooserScreen seedChooserScreen, int playerIndex, ChosenSeed __instance)
        {
            
            if (!seedChooserScreen.mApp.IsVersusMode()) return;
            if (hasRun) return;

            hasRun = true;

            //GameplayActivity.VersusMode.Phase = VersusPhase.ChooseZombiePacket;
            seedChooserScreen.mApp.VersusMode.Phase = VersusPhase.ChooseZombiePacket;
        }

    }
    
    [HarmonyPatch(typeof(LoadSceneActivity), nameof(LoadSceneActivity.IsDoneLoading))]
    internal static class W
    {
        [HarmonyPrefix]
        private static void Prefix()
        {
            ChosenSeedPatch.hasRun = false;
        }

        [HarmonyPostfix]
        private static void Postfix()
        {
            ChosenSeedPatch.hasRun = false;
        }
    }

    public static bool isGravestoneOnGrid(Board board, int theGridX, int theGridY){
        if (board == null) return false;
        foreach (var theZombie in board.GetZombies())
        {
            if (theZombie == null || theZombie.mDead) continue;
            if (!(theZombie.mZombieType == ZombieType.Gravestone)) continue;
            // i have no idea why but the grid offsets by 1 on the left col
            int zombieCol = BoardManager.PixelToGridX((int)theZombie.mPosX, (int)theZombie.mPosY) + 1;
            if (theZombie.mRow == theGridY && zombieCol == theGridX)
            {
                return true;
            }

        }
        return false;
    }


    // Patch: Grave Buster destroys grave
    [HarmonyPatch(typeof(Board), nameof(Board.CanPlantAt))]
    public static class gravebusterpatch
    {
        public static void Postfix(Board __instance, int theGridX, int theGridY, SeedType theType, ref PlantingReason __result)
        {

            if (__instance == null) return;
            if (!__instance.mApp.IsVersusMode()) return;

            if (theType == SeedType.Gravebuster && GridItemManager.GetAt(GridItemType.Gravestone, theGridX, theGridY) != null)
            {
                __result = PlantingReason.Ok;
            }
            

            // if tile is occupied -> not ok to plant lily pad 
            if (theType == SeedType.Lilypad) { 
                if (PlantManager.GetTopAt(theGridX, theGridY) == null && !isGravestoneOnGrid(__instance, theGridX, theGridY))
                    __result = PlantingReason.Ok;
                if (PlantManager.GetTopAt(theGridX, theGridY) != null && PlantManager.GetTopAt(theGridX, theGridY).mSeedType == SeedType.Flowerpot)
                    __result = PlantingReason.Ok;
            }
            
            
            if (theType == SeedType.Sunshroom || theType == SeedType.Twinsunflower){
                if (BoardManager.Board.mApp.VersusMode.Phase == VersusPhase.SuddenDeath) {
                    if (__instance.mApp?.VersusMode != null &&
                        __instance.mApp.VersusMode.Phase == VersusPhase.SuddenDeath)
                    {
                        __result = PlantingReason.VSSuddenDeath;
                    }
                }
            }

            
            if (theType == SeedType.ZombieGravestone)
            {
                Plant plan = PlantManager.GetTopAt(theGridX, theGridY);

                if (plan != null &&  plan.mSeedType == SeedType.Lilypad) { 
                    __result = PlantingReason.NotHere; 
                }
            }
            
            
            return;
        } 

    }
    // If Grave Buster dies -> destroy a gravestone on its tile
    [HarmonyPatch(typeof(Plant), nameof(Plant.Die))]
    public static class gravebusterpatch2
    {
        public static void Prefix(Plant __instance)
        {
            if (__instance != null && __instance.mSeedType == SeedType.Gravebuster)
            {
                int theGridX = __instance.mPlantCol;
                int theGridY = __instance.mRow;
                GridItem grave = GridItemManager.GetAt(GridItemType.Gravestone, theGridX, theGridY);
                if (grave != null)
                {
                    grave.GridItemDie();
                }
            }
        }
    }




    // Stop gravestones from being added in Night Vs
    [HarmonyPatch(typeof(Board), nameof(Board.AddGraveStones))]
    public static class AddGraveStones_Stop_Patch
    {
        public static bool Prefix(Board __instance)
        {
            if (__instance != null && __instance.mLevelEntryData.m_gameMode == GameMode.Versus &&
            BloomConfig.TestEnum3.Value == Stage.Night)
            {
                return false;
            }
            return true;
        }
    }

    // Spawn a column of graves in Night Vs
    [HarmonyPatch(typeof(Board), nameof(Board.StartLevel))]
    public static class StartLevel_VSNight_Patch
    {
        public static void Postfix(ref Board __instance)
        {
            if (__instance != null && __instance.mLevelEntryData.m_gameMode == GameMode.Versus &&
            BloomConfig.TestEnum3.Value == Stage.Night)
            {
                BoardManager.Board.AddAGraveStone(5, 0);
                BoardManager.Board.AddAGraveStone(5, 1);
                BoardManager.Board.AddAGraveStone(5, 2);
                BoardManager.Board.AddAGraveStone(5, 3);
                BoardManager.Board.AddAGraveStone(5, 4);

                __instance.mEnableGraveStones = true;

                //MelonLogger.Msg("GRAVESTONE COUNT: " + BoardManager.Board.GetGraveStoneCount());
            }

        }
    }
}
