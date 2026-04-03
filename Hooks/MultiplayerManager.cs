using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace DiscordRPC.Hooks;

public class MultiplayerManager {
    public static void IL_LobbyCreate(ILContext il) {
        Plugin.ManualLogger.LogDebug("IL-hooking MultiplayerManager.CreateLobby!");
        
        RichPresence.Instance.StartTimestamp = RichPresence.DateTimeToDiscordTime(DateTime.UtcNow);
        
        ILCursor cursor = new(il);

        cursor.GotoNext(MoveType.After,
            instr => instr.MatchCallvirt<PurrLobby.LobbyManager>("SetLobbyStarted"));
        
        cursor.Emit(OpCodes.Call, typeof(RichPresence).GetMethod("get_Instance"));
        cursor.Emit(OpCodes.Ldc_I4_1);
        cursor.Emit(OpCodes.Call, typeof(RichPresence).GetMethod("UpdatePresence"));
    }
}