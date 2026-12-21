using System;
using HarmonyLib;
using UnityEngine;

namespace RB8
{
    // Temporary diagnostic: writes how the vote screen is built to the BepInEx log. Changes nothing.
    [HarmonyPatch(typeof(SessionSelector_Client), nameof(SessionSelector_Client.OnEnable))]
    static class VoteDumpOpen { static void Postfix() => VoteDump.Run("open"); }

    // runs after voting, when all panels are set up
    [HarmonyPatch(typeof(SessionSelector_Client), nameof(SessionSelector_Client.RepFunc_StartPickFlow))]
    static class VoteDumpPick { static void Postfix() => VoteDump.Run("pick"); }

    static class VoteDump
    {
        public static void Run(string when)
        {
            try
            {
                Plugin.L.LogInfo("VOTE DUMP " + when);
                foreach (var s in Resources.FindObjectsOfTypeAll<SessionSelector>())
                {
                    var list = s.votingPlayers;
                    Plugin.L.LogInfo($"selector {Describe(s)} votingPlayers={(list == null ? -1 : list.Count)}");
                    if (list == null) continue;
                    for (int i = 0; i < list.Count; i++)
                        Plugin.L.LogInfo($"  list[{i}] = {(list[i] == null ? "null" : Describe(list[i]))}");
                }
                foreach (var h in Resources.FindObjectsOfTypeAll<VotingPanelPlayerHandler>())
                    Plugin.L.LogInfo($"handler {Describe(h)} players={(h.players == null ? -1 : h.players.Length)}");
                foreach (var p in Resources.FindObjectsOfTypeAll<VotingPanelPlayer>())
                    Plugin.L.LogInfo($"panel {Describe(p)} index={p.index} vote={p.vote} owned={p.Owned} pos={p.transform.localPosition}");
            }
            catch (Exception e) { Plugin.L.LogError("vote dump: " + e); }
        }

        static string Describe(Component c)
        {
            string path = c.name;
            for (var t = c.transform.parent; t != null; t = t.parent) path = t.name + "/" + path;
            string parts = "";
            foreach (var x in c.gameObject.GetComponents<Component>())
                if (x != null) parts += x.GetIl2CppType().Name + " ";
            return $"'{path}' scene='{c.gameObject.scene.name}' active={c.gameObject.activeInHierarchy} [{parts.Trim()}]";
        }
    }
}
