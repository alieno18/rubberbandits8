using System;
using HarmonyLib;

namespace RB8
{
    // The game calls these itself, so the mod no longer has to search for the objects.

    [HarmonyPatch(typeof(TopBarController), nameof(TopBarController.Awake))]
    static class TopBarAwake { static void Postfix(TopBarController __instance) => TopBar8.Apply(__instance); }

    [HarmonyPatch(typeof(PointsScreenController_Client), nameof(PointsScreenController_Client.Awake))]
    static class PointsClientAwake { static void Postfix(PointsScreenController_Client __instance) => Points8.Client(__instance); }

    // no Awake or Start on the server controller; the check is cheap once the arrays have 8 entries
    [HarmonyPatch(typeof(PointsScreenController_Server), nameof(PointsScreenController_Server.Update))]
    static class PointsServerUpdate { static void Prefix(PointsScreenController_Server __instance) => Points8.Server(__instance); }

    // Update rather than Start, in case the game rebuilds the list later
    [HarmonyPatch(typeof(RagdollPioNetPlayer_Client), nameof(RagdollPioNetPlayer_Client.Update))]
    static class ClientPlayerUpdate { static void Prefix(RagdollPioNetPlayer_Client __instance) => PlayerList.Pad(__instance); }

    [HarmonyPatch(typeof(RagdollPioNetPlayer_Server), nameof(RagdollPioNetPlayer_Server.Update))]
    static class ServerPlayerUpdate { static void Prefix(RagdollPioNetPlayer_Server __instance) => PlayerList.Pad(__instance); }

    // the network code can ask for input before the player's first Update
    [HarmonyPatch(typeof(RagdollPioNetPlayer_Client), nameof(RagdollPioNetPlayer_Client.CreateInput))]
    static class ClientPlayerInput { static void Prefix(RagdollPioNetPlayer_Client __instance) => PlayerList.Pad(__instance); }

    // Awake on this object does not seem to fire, so take the reference from Update as well
    [HarmonyPatch(typeof(InputSystemSingleton_Client), nameof(InputSystemSingleton_Client.Update))]
    static class InputSingletonUpdate { static void Prefix(InputSystemSingleton_Client __instance) => PadSlots.isc = __instance; }

    static class PlayerList
    {
        public static void Pad(RagdollPioNetPlayer p)
        {
            try
            {
                var l = p.m_playerInfos;
                if (l == null) return;
                while (l.Count < Lists.Indices) l.Add(null);
            }
            catch (Exception e) { Plugin.L.LogError("player list: " + e.Message); }
        }
    }
}
