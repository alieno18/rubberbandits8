using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace RB8
{
    // EXPERIMENTAL: gives the vote screen 8 panels. They are added to the live UI just before
    // the game registers it for networking. Delete this file and rebuild to undo.
    [HarmonyPatch(typeof(PioNet.PioNetId), nameof(PioNet.PioNetId.Register))]
    static class VoteSlotsHook
    {
        static void Prefix(GameObject __0) => VoteSlots.Apply(__0); // __0 = object being registered
    }

    // every vote card has one marker per player: add markers 5-8
    [HarmonyPatch(typeof(NextRoundCategoryItemBehaviour), nameof(NextRoundCategoryItemBehaviour.Start))]
    static class VotePawnsHook
    {
        static void Postfix(NextRoundCategoryItemBehaviour __instance)
        {
            try
            {
                var old = __instance.VotingPawns;
                if (old == null || old.Length != 4) return;
                var pawns = new Il2CppReferenceArray<GameObject>(8);
                for (int i = 0; i < 4; i++)
                {
                    var src = old[i];
                    var copy = UnityEngine.Object.Instantiate(src, src.transform.parent);
                    pawns[i] = src;
                    pawns[i + 4] = copy;
                    // without an automatic layout the copy would cover the original, so move it down
                    var rect = copy.transform.TryCast<RectTransform>();
                    if (rect != null && src.transform.parent.GetComponent<UnityEngine.UI.LayoutGroup>() == null)
                        rect.anchoredPosition += new Vector2(0f, -0.6f * rect.rect.height);
                }
                __instance.VotingPawns = pawns;
            }
            catch (Exception e) { Plugin.L.LogError("vote pawns: " + e); }
        }
    }

    static class VoteSlots
    {
        const float Shrink = 0.7f; // 8 panels side by side would be wider than the screen

        public static void Apply(GameObject root)
        {
            try
            {
                if (root == null || !root.scene.IsValid()) return; // templates cannot be edited
                var selector = root.GetComponentInChildren<SessionSelector>(true);
                if (selector == null || selector.votingPlayers == null || selector.votingPlayers.Count != 4) return;
                Extend(selector);
                bool client = selector.TryCast<SessionSelector_Client>() != null;
                if (client) selector.votingPlayers[0].transform.parent.localScale *= Shrink;
                Plugin.L.LogInfo($"vote slots: {(client ? "client" : "server")} now {selector.votingPlayers.Count} (registering '{root.name}')");
            }
            catch (Exception e) { Plugin.L.LogError("vote slots: " + e); }
        }

        static void Extend(SessionSelector selector)
        {
            var list = selector.votingPlayers;
            for (int i = 0; i < 4; i++)
            {
                var src = list[i];
                var copy = UnityEngine.Object.Instantiate(src.gameObject, src.transform.parent);
                if (copy.transform.parent != src.transform.parent)
                {
                    UnityEngine.Object.Destroy(copy);
                    throw new InvalidOperationException("the game refused to add a panel to the template");
                }
                copy.name = "PFB_VotingPanelPlayer (" + (i + 4) + ")";
                var panel = copy.GetComponent<VotingPanelPlayer>();
                panel.index = i + 4;
                list.Add(panel);
            }
        }
    }
}
