using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace DiscordRPC.Hooks;

public class MultiplayerManagerHooks {
    public static void IL_LobbyCreate(ILContext il) {
        Plugin.ManualLogger.LogDebug("IL-hooking MultiplayerManager.CreateLobby!");
        
        ILCursor cursor = new(il);

        cursor.GotoNext(MoveType.After,
            instr => instr.MatchCallvirt<PurrLobby.LobbyManager>("SetLobbyStarted"));
        
        cursor.Emit(OpCodes.Call, typeof(RichPresence).GetMethod("get_Instance"));
        cursor.Emit(OpCodes.Call, typeof(RichPresence.State).GetMethod("Lobby"));
        cursor.Emit(OpCodes.Call, typeof(RichPresence).GetMethod("UpdatePresence"));
    }
}