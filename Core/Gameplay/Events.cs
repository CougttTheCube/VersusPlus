namespace VersusPlus.Gameplay;
#pragma warning disable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using BloomEngine.Config;
using BloomEngine.Config.Inputs;
using BloomEngine.Helpers;
using BloomEngine.ModMenu;

using HarmonyLib;

using Il2CppBest.HTTP.Shared.Compression.Zlib;

using Il2CppGoogle.Protobuf.WellKnownTypes;

using Il2CppInterop.Runtime.Injection;

using Il2CppMono.Security.Authenticode;

using Il2CppReloaded;
using Il2CppReloaded.Data;
using Il2CppReloaded.DataModels;
using Il2CppReloaded.Gameplay;
using Il2CppReloaded.Services;
using Il2CppReloaded.TreeStateActivities;

using Il2CppSentry;
using Il2CppSentry.Protocol;

using Il2CppSource.Controllers;
using Il2CppSource.DataModels;

using Il2CppSystem;
using Il2CppSystem.Numerics;
using Il2CppSystem.Reflection;

using Il2CppTekly.Localizations;
using Il2CppTekly.TreeState.StandardActivities;

using Il2CppTMPro;

using MelonLoader;

using ReplantAPI;
using ReplantAPI.Managers;

using Unity.Collections;

using UnityEngine;
using UnityEngine.Bindings;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

using VersusPlus.Core;
using VersusPlus.Patches;
using VersusPlus.UI;

using static Il2CppReloaded.Constants;
using static Unity.Burst.Intrinsics.X86.Avx;
using static VersusPlus.Core.Core;
using static VersusPlus.Helper.CoreHelper;
using static VersusPlus.Patches.Patch;
using static VersusPlus.Patches.Patch2;
using static VersusPlus.Patches.Patch3;
using static VersusPlus.Patches.Patch4;

using Zombie = Il2CppReloaded.Gameplay.Zombie;

public class Events : ReplantAPI
{
    static int random1, random2, random3;
    static int random4;
    static SeedType theSeedType;
    static ZombieType theZombieType;


    public static bool isMultiplierEvent = false;
    public static int multiplerValue = 1;
    public static bool isZombossSpawned = false;



    static int temp;

    private static readonly ZombieType[] safeFallBackZombie = new ZombieType[]{
        ZombieType.Normal,
        ZombieType.TrafficCone,
        ZombieType.Polevaulter,
        ZombieType.Pail,
        ZombieType.Newspaper,
        ZombieType.Door,
        ZombieType.Football,
        ZombieType.Dancer,
        ZombieType.BackupDancer,
        ZombieType.DuckyTube,
        ZombieType.Zamboni,
        ZombieType.Bobsled,
        ZombieType.JackInTheBox,
        ZombieType.Balloon,
        ZombieType.Digger,
        ZombieType.Pogo,
        ZombieType.Yeti,
        ZombieType.Ladder,
        ZombieType.Catapult,
        ZombieType.Imp,
        ZombieType.PeaHead,
        ZombieType.WallnutHead,
        ZombieType.JalapenoHead,
        ZombieType.GatlingHead,
        ZombieType.SquashHead,
        ZombieType.TallnutHead,
        ZombieType.TrashCan
    };
    private static ZombieType GetSafeFallback()
    {
        return safeFallBackZombie[UnityEngine.Random.Range(0, safeFallBackZombie.Length)];
    }



    public static System.Collections.IEnumerator Event1()
    {
        yield return new WaitForSecondsRealtime(0f);
        if (!isMultiplierEvent) AdviceManager.ShowAdvice("AMBUSH!", MessageStyle.HugeWave, AdviceType.None);
        else AdviceManager.ShowAdvice("MULTIPLIED AMBUSH!", MessageStyle.HugeWave, AdviceType.None);

        AdviceManager.SetDuration(500);
        PlaySFX(Constants.Sound.SOUND_HUGE_WAVE);



        var activity = UnityEngine.Object.FindObjectOfType<GameplayActivity>();

        // _____________Plants_______________

        temp = UnityEngine.Random.Range(1, 4);
        
        // if event 6 -> multiply temp, reset flag and mult value
        if (isMultiplierEvent){
            isMultiplierEvent = false;
            temp *= multiplerValue;
            multiplerValue = 1;
        }

        for (int i = 0; i < temp; i++){
            // fuck i'll need to redo ts

            ///////
            // Choose plant to be spawned
            ///////

            theSeedType = (SeedType)UnityEngine.Random.Range(0, 48);

            // Exclude Sea-shroom, Tangle Kelp if on Day stage
            // Include them if on Pool stage

            while (theSeedType == SeedType.Tanglekelp ||
                   theSeedType == SeedType.Seashroom) theSeedType = (SeedType)UnityEngine.Random.Range(0, 48);

            if (isLevelPool() || isLevelFog()) theSeedType = (SeedType)UnityEngine.Random.Range(0, 48);



            ///////
            // Choose tile to spawn plant
            ///////

            random1 = UnityEngine.Random.Range(0, 6);
            // If pool, rechoose row
            if (isLevelPool() || isLevelFog()) random2 = UnityEngine.Random.Range(0, 6);
            else random2 = UnityEngine.Random.Range(0, 5);


            ///////
            // Special condition
            ///////

            // Rechoose tile if is crater or grave
            while (GridItemManager.GetAt(GridItemType.Crater, random1, random2) != null ||
                   GridItemManager.GetAt(GridItemType.Gravestone, random1, random2) != null)
            {
                random1 = UnityEngine.Random.Range(0, 6);
                if (isLevelPool() || isLevelFog()) random2 = UnityEngine.Random.Range(0, 6);
                else random2 = UnityEngine.Random.Range(0, 5);
            }

            // Rechoose tile if plant about to spawn is Tangle Kelp and Sea-Shroom
            // If tile is already valid then meh
            if (theSeedType == SeedType.Tanglekelp || theSeedType == SeedType.Seashroom)
            {
                if ((random2 == 2 || random2 == 3) && (random1 >= 0 && random1 <= 5)) { }
                //PlantManager.Spawn(random1, random2, theSeedType);
                else
                {
                    random1 = UnityEngine.Random.Range(0, 6);
                    random2 = UnityEngine.Random.Range(2, 4);
                    //PlantManager.Spawn(random1, random2, theSeedType);
                }
            }

            // If Grave Buster then reroll tile on the zombie side, reroll until picked a tile with powered gravestone
            else if (theSeedType == SeedType.Gravebuster) {
                //while ()
                random1 = UnityEngine.Random.Range(6, 9);
                random2 = UnityEngine.Random.Range(0, 5);
                if (isLevelPool() || isLevelFog()) random2 = UnityEngine.Random.Range(0, 6);

                var validGravestones = new List<Zombie>();

                // Get all Gravestones as a list
                foreach (var theZombie in BoardManager.Board.GetZombies())
                {
                    if (theZombie.mDead || theZombie == null) continue;
                    if (!(theZombie.mZombieType == ZombieType.Gravestone)) continue;
                    validGravestones.Add(theZombie);
                }

                if (validGravestones.Count > 0)
                {
                    var pickedGravestone = validGravestones[UnityEngine.Random.Range(0, validGravestones.Count)];
                    // Get tile coord
                    random1 = BoardManager.PixelToGridX((int)pickedGravestone.mPosX, (int)pickedGravestone.mPosY);
                    random2 = pickedGravestone.mRow;
                }
            }

            // Rechoose tile if plant about to spawn is Spikeweed, Spikerock, Flower Pot, Potato Mine and tile is on pool
            else if (theSeedType == SeedType.Potatomine ||
            theSeedType == SeedType.Flowerpot ||
            theSeedType == SeedType.Spikerock ||
            theSeedType == SeedType.Spikeweed)
            {
            if (isLevelPool() || isLevelFog())
                while (!((random2 == 2 || random2 == 3) && (random1 >= 0 && random1 <= 5)))
                {
                    random1 = UnityEngine.Random.Range(0, 6);
                    if (isLevelPool() || isLevelFog()) random2 = UnityEngine.Random.Range(0, 6);
                }

            }

            // If any plant else
            else
            {
                //PlantManager.Spawn(random1, random2, theSeedType);

                // Spawns Coffee Bean along with mushrooms if not night/fog stage
                if (isMushroom(theSeedType) && !isLevelNight() && !isLevelFog())
                    PlantManager.Spawn(random1, random2, SeedType.InstantCoffee);

                // Spawns Lily Pad if plant about to spawn is on a pool tile
                if (isLevelPool() || isLevelFog())
                {
                    if ((random2 == 2 || random2 == 3) && (random1 >= 0 && random1 <= 5))
                    {
                        if (theSeedType != SeedType.Lilypad)
                        {
                            PlantManager.Spawn(random1, random2, SeedType.Lilypad);
                        }
                    }
                }

            }

            PlantManager.Spawn(random1, random2, theSeedType);




            // _____________Zombies_______________

            // Get row
            random3 = UnityEngine.Random.Range(0, 5);
            if (isLevelPool() || isLevelFog()) random3 = UnityEngine.Random.Range(0, 6);


            theZombieType = (ZombieType)UnityEngine.Random.Range(0, 37);

            // Reselecting zombies if invalid
            while (theZombieType == ZombieType.Snorkel ||
                   theZombieType == ZombieType.DolphinRider ||
                   theZombieType == ZombieType.ZombieCachedPolevaulterWithPole ||
                   theZombieType == ZombieType.Zombatar ||
                   theZombieType == ZombieType.NumZombieTypes ||
                   theZombieType == ZombieType.NumCachedZombieTypes ||
                   theZombieType == ZombieType.Invalid ||
                   theZombieType == ZombieType.Gravestone)
            {
                theZombieType = (ZombieType)UnityEngine.Random.Range(0, 37);
            }


            // Special: Bungee
            if ((int)theZombieType == 20)
            {
                // Repick tile for Bungee
                random1 = UnityEngine.Random.Range(0, 6); // Col

                while (GridItemManager.GetAt(GridItemType.Crater, random1, random2) != null ||
                GridItemManager.GetAt(GridItemType.Gravestone, random1, random2) != null)
                {
                    random1 = UnityEngine.Random.Range(0, 6);
                    if (isLevelPool() || isLevelFog()) random3 = UnityEngine.Random.Range(0, 6);
                    else random3 = UnityEngine.Random.Range(0, 5);

                }

                ZombieManager.SpawnAtCell(theZombieType, random1, random3);
            }

            // Special: Zomboss
            else if (theZombieType == ZombieType.Boss)
            {
                if (Timer.elapsedTime < 300f || isLevelPool() || isLevelFog())
                {
                    ZombieManager.SpawnInRow(GetSafeFallback(), random3);
                }
                else {

                    // Zomboss only spawns once
                    // Only applies when spawned through Ambush event
                    if (!isZombossSpawned){
                        ZombieManager.SpawnInRow(ZombieType.Boss, 2);

                        if (activity != null && key == false)
                        {
                            // Switch soundtrack to Brainiac Maniac
                            // Activate key
                            activity.m_audioService.PlayMusic(MusicTune.FinalBossBrainiacManiac, 0, 0);
                            MusicActivity_TriggerAudio_MusicPlayer_Patch.TargetTune = MusicTune.FinalBossBrainiacManiac;
                            Core.key = true;

                        }

                        isZombossSpawned = true;

                    } else {
                        ZombieManager.SpawnInRow(GetSafeFallback(), random3);
                    }
                }
            }


            // Special: Gargantuar
            else if (theZombieType == ZombieType.Gargantuar)
            {
                if (Timer.elapsedTime < 120f)
                {
                    ZombieManager.SpawnInRow(GetSafeFallback(), random3);
                }
                else ZombieManager.SpawnInRow(ZombieType.Gargantuar, random3);


            }

            // Special: Giga gargantuar
            else if (theZombieType == ZombieType.RedeyeGargantuar)
            {
                if (Timer.elapsedTime < 240f)
                {
                    ZombieManager.SpawnInRow(GetSafeFallback(), random3);
                }
                else ZombieManager.SpawnInRow(ZombieType.RedeyeGargantuar, random3);

                
            }

            // Special: Target
            else if (theZombieType == ZombieType.Target)
            {
                if (BoardManager.Board != null && BoardManager.Board.mApp.VersusMode.ZombieLife == 3)
                {
                    ZombieManager.SpawnInRow(GetSafeFallback(), random3);
                } else {
                    ZombieManager.SpawnAtCell(ZombieType.Target, 8, random3);
                    BoardManager.Board.mApp.VersusMode.ZombieLife++;

                    PlaySFX(Constants.Sound.SOUND_SUKHBIR6);
                }  
            }

            // Special: Flag
            else if (theZombieType == ZombieType.Flag)
            {
                if (Timer.elapsedTime < 120f)
                {
                    ZombieManager.SpawnInRow(GetSafeFallback(), random3);
                }
                else ZombieManager.SpawnInRow(ZombieType.Flag, random3);
            }

            // Special: Bobsled
            else if (theZombieType == ZombieType.Bobsled)
            {
                var board = BoardManager.Board;
                ZombieManager.SpawnInRow(theZombieType, random3);
                if (board != null){
                    board.mIceMinX[random3] = board.GridToPixelX(6, random3);
                    board.mIceTimer[random3] = 1000;
                }

            }

            else
            {
                ZombieManager.SpawnInRow(theZombieType, random3);
            }
        }


    }



    public static System.Collections.IEnumerator Event2()
    {
        yield return new WaitForSecondsRealtime(0f);
        if (isMultiplierEvent) AdviceManager.ShowAdvice("MULTIPLIED FLOURISHING ECONOMY!", MessageStyle.HugeWave, AdviceType.None);
        else AdviceManager.ShowAdvice("FLOURISHING ECONOMY!", MessageStyle.HugeWave, AdviceType.None);

        AdviceManager.SetDuration(500);
        PlaySFX(Constants.Sound.SOUND_PRIZE);

        int sunGain = 250;
        if (isMultiplierEvent){
            sunGain *= multiplerValue;
            isMultiplierEvent = false;
            multiplerValue = 1;
        }
        BoardManager.AddSun(sunGain, 0);
        BoardManager.AddSun(sunGain, 1);
    }

    public static System.Collections.IEnumerator Event3()
    {
        yield return new WaitForSecondsRealtime(0f);
        if (isMultiplierEvent) AdviceManager.ShowAdvice("MULTIPLIED CRASHING ECONOMY!", MessageStyle.HugeWave, AdviceType.None);
        else AdviceManager.ShowAdvice("CRASHING ECONOMY!", MessageStyle.HugeWave, AdviceType.None);

        AdviceManager.SetDuration(500);
        PlaySFX(Constants.Sound.SOUND_CRAZYDAVESCREAM);

        int SunPlayer1 = BoardManager.Board.mSunMoney[0];
        int SunPlayer2 = BoardManager.Board.mSunMoney[1];
        int moneytake;
        int moneytake2;

        if (BloomConfig.TestEnum3.Value == Stage.Night){ // if night, 150 -> 75
            moneytake = 75;
            moneytake2 = 75;

            if (isMultiplierEvent){
                moneytake *= multiplerValue;
                moneytake2 *= multiplerValue;
                multiplerValue = 1;
                isMultiplierEvent = false;
            }

            if (SunPlayer1 < moneytake) moneytake = SunPlayer1;
            if (SunPlayer2 < moneytake2) moneytake2 = SunPlayer2;
        } 
        else 
        {
            // setting boundary, if player money is smaller than 150 then only take all of player money -> no negative
            moneytake = 150;
            moneytake2 = 150;

            if (isMultiplierEvent)
            {
                moneytake *= multiplerValue;
                moneytake2 *= multiplerValue;
                multiplerValue = 1;
                isMultiplierEvent = false;

            }
            if (SunPlayer1 < moneytake) moneytake = SunPlayer1;
            if (SunPlayer2 < moneytake2) moneytake2 = SunPlayer2;
        }


        BoardManager.AddSun(-moneytake, 0);
        BoardManager.AddSun(-moneytake2, 1);
    }


    // Shockwave

    public static System.Collections.IEnumerator Event4()
    {

        yield return new WaitForSecondsRealtime(0f);

        int temp = UnityEngine.Random.Range(0, 5);
        int pixelRow = 0;
        if (temp == 0) pixelRow = 155;
        else if (temp == 1) pixelRow = 255;
        else if (temp == 2) pixelRow = 355;
        else if (temp == 3) pixelRow = 455;
        else if (temp == 4) pixelRow = 555;

        if (isLevelPool() || isLevelFog())
        {
            temp = UnityEngine.Random.Range(0, 6);
            if (temp == 0) pixelRow = 155;
            else if (temp == 1) pixelRow = 241;
            else if (temp == 2) pixelRow = 327;
            else if (temp == 3) pixelRow = 413;
            else if (temp == 4) pixelRow = 499;
            else if (temp == 5) pixelRow = 585;
        }


        // Destroy a plant
        for (int i = 510; i >= 0; i -= 50){
            EffectsManager.Spawn(i, pixelRow, ParticleEffect.Pow); //pow
            yield return new WaitForSecondsRealtime(0.2f);

            int gridX = BoardManager.PixelToGridX(i, pixelRow);
            int gridY = BoardManager.PixelToGridY(i, pixelRow);

            Plant getPlant = PlantManager.GetTopAt(gridX, gridY);
            if (getPlant != null && 
            getPlant.mSeedType != SeedType.Lilypad &&
            getPlant.mSeedType != SeedType.Spikerock &&
            getPlant.mSeedType != SeedType.Spikeweed)
            {
                EffectsManager.Spawn(i, pixelRow - 25, ParticleEffect.PotatoMine);
                PlaySFX(Constants.Sound.SOUND_POTATO_MINE);

                PlantManager.Kill(getPlant);
                break;
            }
        }
    }
    public static System.Collections.IEnumerator Event42()
    {

        yield return new WaitForSecondsRealtime(0f);
        //random4 = UnityEngine.Random.Range(0, 5);
        var activity = UnityEngine.Object.FindObjectOfType<GameplayActivity>();

        int temp = UnityEngine.Random.Range(0, 5);
        int pixelRow2 = 0;
        if (temp == 0) pixelRow2 = 155;
        else if (temp == 1) pixelRow2 = 255;
        else if (temp == 2) pixelRow2 = 355;
        else if (temp == 3) pixelRow2 = 455;
        else if (temp == 4) pixelRow2 = 555;

        if (isLevelPool() || isLevelFog())
        {
            temp = UnityEngine.Random.Range(0, 6);

            if (temp == 0) pixelRow2 = 155;
            else if (temp == 1) pixelRow2 = 241;
            else if (temp == 2) pixelRow2 = 327;
            else if (temp == 3) pixelRow2 = 413;
            else if (temp == 4) pixelRow2 = 499;
            else if (temp == 5) pixelRow2 = 585;
        }

        MelonLogger.Msg(BoardManager.GridToPixelY(6, temp));

        var board = activity?.m_board;

        bool checkBreak = false;


        // Destroy a gravestone
        for (int i = 510; i <= 960; i += 50)
        {
            EffectsManager.Spawn(i, pixelRow2, ParticleEffect.Pow); //pow
            yield return new WaitForSecondsRealtime(0.2f);
            int gridX = BoardManager.PixelToGridX(i, pixelRow2);
            int gridY = BoardManager.PixelToGridY(i, pixelRow2);

            foreach (var theZombie in board.GetZombies())
            {
                if (theZombie == null ||theZombie.mDead ) continue;
                if (!(theZombie.mZombieType == ZombieType.Gravestone)) continue;

                // just added
                if (theZombie.mRow != temp) continue;

                int zombieCol = BoardManager.PixelToGridX((int)theZombie.mPosX, (int)theZombie.mPosY);
                if (zombieCol == gridX)
                {
                    if (gridX == 5) EffectsManager.Spawn(i+50, pixelRow2 - 25, ParticleEffect.PotatoMine);
                    else EffectsManager.Spawn(i + 100, pixelRow2 - 25, ParticleEffect.PotatoMine);

                    PlaySFX(Constants.Sound.SOUND_POTATO_MINE);

                    ZombieManager.KillNoLoot(theZombie);
                    checkBreak = true;
                    break;
                }
                if (checkBreak) break;
            }

            // Damages Zomboss 4 times (overall damage is the same as Thunderstorm)
            if (i >= 810){
                foreach (var zombie in BoardManager.Board?.GetZombies())
                {
                    if (zombie == null || zombie.mDead || zombie.IsDeadOrDying()) continue;
                    if (zombie.mZombieType == ZombieType.Boss)
                    {
                        ZombieManager.TakeDamage(zombie, 2800);
                        ZombieManager.ApplyChill(zombie);
                        EffectsManager.Spawn(i, pixelRow2 - 25, ParticleEffect.PotatoMine);
                        PlaySFX(Constants.Sound.SOUND_POTATO_MINE);
                    }

                }
            }

            if (checkBreak) break;

        }
    }

    public static System.Collections.IEnumerator Event5()
    {
        yield return new WaitForSecondsRealtime(0f);
        if (!isMultiplierEvent) AdviceManager.ShowAdvice("THUNDERSTORM!", MessageStyle.HugeWave, AdviceType.None);
        else AdviceManager.ShowAdvice("MULTIPLIED THUNDERSTORM!", MessageStyle.HugeWave, AdviceType.None);

        AdviceManager.SetDuration(450);
        var activity = UnityEngine.Object.FindObjectOfType<GameplayActivity>();

        PlaySFX(Constants.Sound.SOUND_HUGE_WAVE);
        PlaySFX(Constants.Sound.SOUND_CLOUDY_THUNDER_1);

        yield return new WaitForSecondsRealtime(3f);
        var board = activity?.m_board;

        random3 = UnityEngine.Random.Range(2, 7);

        if (isMultiplierEvent){
            random3 *= multiplerValue;
            multiplerValue = 1;
            isMultiplierEvent = false;
        }

        for (int i  = 0; i < random3; i++){
            random1 = UnityEngine.Random.Range(0, 9);
            random2 = UnityEngine.Random.Range(0, 5);
            if (isLevelPool() || isLevelFog()) random2 = UnityEngine.Random.Range(0, 6);

            Plant getPlant = PlantManager.GetTopAt(random1, random2);
            if (getPlant != null)
            {
                PlantManager.Kill(getPlant);
            }

            if (board == null) break;
   
            foreach (var zombie in board.GetZombies())
            {
                if (zombie == null || zombie.mDead || zombie.IsDeadOrDying()) continue;
                if (zombie.mZombieType == ZombieType.Target) continue;
                int zombieCol = BoardManager.PixelToGridX( (int)(zombie.mPosX + zombie.mWidth / 2), (int)zombie.mPosY );
                if (zombie.mRow == random2 && zombieCol == random1)
                {
                    ZombieManager.KillNoLoot(zombie);
                }
            }

            // Thunderstorm will deal 14000 health to Zomboss (5 hits to die)
            if (random1 == 8)
            {
                foreach (var zombie in board.GetZombies())
                {
                    if (zombie == null || zombie.mDead || zombie.IsDeadOrDying()) continue;
                    if (zombie.mZombieType == ZombieType.Boss)
                    {
                        ZombieManager.TakeDamage(zombie, 14000);
                        ZombieManager.ApplyChill(zombie);
                    }
                }
            }


            int gridX = BoardManager.GridToPixelX(random1, random2);
            int gridY = BoardManager.GridToPixelY(random1, random2);

            EffectsManager.Spawn(410, 355, ParticleEffect.ScreenFlash);
            EffectsManager.Spawn(gridX + 35, gridY + 35, ParticleEffect.PotatoMine);

            PlaySFX(Constants.Sound.SOUND_THUNDER);
            PlaySFX(Constants.Sound.SOUND_THUNDER);
            PlaySFX(Constants.Sound.SOUND_POTATO_MINE);



            yield return new WaitForSecondsRealtime(0.2f);

        }

    }

    // Multiplier (next event will have 2x effect)
    // idea: make it so that if next event is also multiplier then it stacks (x4 -> x8....) up to x8 only
    // nvm, increase multiplier by 1 so it doesnt go too fast (2, 3, ...)
    // idea: change title of all other events to "MULTIPLIED" + ...

    // event 1
    // event 2
    // event 3
    // event 4 - cant use a loop inside it so it's handled differently
    // event 5

    public static System.Collections.IEnumerator Event6(){
        yield return new WaitForSecondsRealtime(0f);
        AdviceManager.ShowAdvice("MULTIPLIER MADNESS!", MessageStyle.HugeWave, AdviceType.None);
        AdviceManager.SetDuration(300);
        PlaySFX(Constants.Sound.SOUND_ACHIEVEMENT);

        isMultiplierEvent = true;
        multiplerValue++;

        // Upper limit so it doesnt lag
        if (multiplerValue >= 5) multiplerValue = 5;
    } 

}
