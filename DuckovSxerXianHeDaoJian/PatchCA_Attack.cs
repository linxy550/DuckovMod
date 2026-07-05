using Duckov.Modding;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace DuckovSxerXianHeDaoJian
{
    [HarmonyPatch(typeof(CA_Attack), "IsReady")]
    public static class PatchCA_Attack
    {
        [HarmonyPrefix]
        public static bool Prefix(ref bool __result, CA_Attack __instance)
        {
            try
            {
                if (__instance.characterController == CharacterMainControl.Main)
                {
                    ModInfo inf = new ModInfo();
                    inf.name = "DuckovSxerXianHeDaoJian";
                    ModBehaviour mod = (ModBehaviour)GameManager.ModManager.GetActiveModBehaviour(inf);
                    if (mod.isOpen)
                    {
                        __result = true;
                        return false;
                    }
                }
            }
            catch {
                return true;
            }
            return true;
        }
    }
}
