using Duckov.Achievements;
using Duckov.Rules.UI;
using Saves;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DuckovSxerUnlockAchievement
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {

        bool isUnlock = false;

        public List<string> allAchievementID = new List<string>() {
            "FirstBlood",
            "Quest_937",
            "Quest_807",
            "Quest_887",
            "Quest_913",
            "Quest_875",
            "Quest_999",
            "Quest_1999",
            "Arrive_Base",
            "Arrive_Level_GroundZero_Main",
            "Arrive_Level_HiddenWarehouse_Main",
            "Arrive_Level_Farm_Main",
            "Arrive_Level_JLab_Main",
            "Arrive_Level_StormZone_Main",
            "Ending_0",
            "Ending_1",
            "Ending_2",
            "Evacuate_Level_GroundZero_Main",
            "Money_10K",
            "Money_100K",
            "Money_1M",
            "Kill_Cname_ShortEagle_10",
            "Kill_Cname_ShortEagle_1",
            "Kill_Cname_Speedy_1",
            "Kill_Cname_Boss_Sniper_1",
            "Kill_Cname_Vida_1",
            "Kill_Cname_Roadblock_1",
            "Kill_Cname_SchoolBully_1",
            "Kill_Cname_Boss_Fly_1",
            "Kill_Cname_Boss_Arcade_1",
            "Kill_Cname_UltraMan_1",
            "Kill_Cname_LabTestObjective_1",
            "Kill_Cname_StormBoss1_1",
            "Kill_Cname_StormBoss2_1",
            "Kill_Cname_StormBoss3_1",
            "Kill_Cname_StormBoss4_1",
            "Kill_Cname_StormBoss5_1",
            "Building_MiningMachine",
            "Building_Merchant_Ming",
            "Building_Merchant_Weapon",
            "Building_Merchant_Equipment",
            "Building_Gem",
            "Building_Kitchen",
            "Building_DemoTrophy",
            "Endowmment_Surviver",
            "Endowmment_Porter",
            "Endowmment_Berserker",
            "Endowmment_Marksman",
            "Perk_Main_49",
            "Perk_Physical_33",
            "Perk_Damage_2",
            "Perk_RefreshChance_4",
            "Perk_Storage_t_VIP",
            "Escape_From_Duckov",
            "Ending_3"
        };

        void Update()
        {
            if(Input.GetKeyDown(KeyCode.C) && Input.GetKeyDown(KeyCode.J))
            {
                if (!isUnlock)
                {
                    isUnlock = true;

                    //u

                    StartCoroutine(UnlockAchievement());

                }
            }


        }

        IEnumerator UnlockAchievement()
        {
            foreach(var x in allAchievementID)
            {
                if (DifficultySelection.CustomDifficultyMarker)
                {
                    string tempX = x.Trim();
                  
                    if (!AchievementDatabase.TryGetAchievementData(tempX, out var _))
                    {
                        Debug.LogError("Invalid acheivement id: " + tempX);
                    }

                    if (!AchievementManager.Instance.UnlockedAchievements.Contains(tempX))
                    {
                        AchievementManager.Instance.UnlockedAchievements.Add(tempX);
                        SavesSystem.SaveGlobal("Achievements", AchievementManager.Instance.UnlockedAchievements);

                        SteamUserStats.SetAchievement(tempX);
                        SteamUserStats.StoreStats();
                        //(AchievementManager.OnAchievementUnlocked)?.Invoke(tempX);
                    }
                }
                else
                {
                    AchievementManager.Instance.Unlock(x);
                }
                
                yield return new WaitForSeconds(1);


            }

        }

    }
}
