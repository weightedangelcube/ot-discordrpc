using System;
using System.Collections.Generic;
using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;

namespace DiscordRPC;

public class RichPresence {
    private Discord.Discord DiscordInstance;
    public static RichPresence Instance { get; internal set; }
    
    public enum State { MainMenu, Lobby, Focus, Pomodoro }
    
    private Discord.Activity NextPresence;
    private bool ShouldUpdatePresence;

    private long StartTimestamp = 0;

    internal void Awake() {
        Plugin.ManualLogger.LogInfo("Discord Game SDK initializing...");
        try {
            DiscordInstance = new Discord.Discord(1486179296673534094, (ulong) Discord.CreateFlags.NoRequireDiscord);
        } catch (Exception e) {
            Plugin.ManualLogger.LogError("Could not initialize Discord Game SDK!");
            Plugin.ManualLogger.LogInfo(e);
            return;
        }
        DiscordInstance.SetLogHook(Discord.LogLevel.Debug, LogHandler);
        DiscordInstance.GetUserManager().OnCurrentUserUpdate += () => {
            Discord.User user = DiscordInstance.GetUserManager().GetCurrentUser();
            Plugin.ManualLogger.LogInfo($"Connected to user {user.Username}!");
        };
        
        ILHook OnLobbyCreate = new ILHook(
            typeof(MultiplayerManager).GetMethod("CreateLobby", BindingFlags.Public | BindingFlags.Instance)!.GetAsyncStateMachineTarget(), 
            ILLobbyCreate);
        
        On.MainMenuUIController.Awake += OnMainMenu;

        Hook Hook_IsFocus = new Hook(
            typeof(PlayerFocusController).GetProperty("IsFocus")!.GetSetMethod(),
            typeof(Hooks.IsFocus).GetMethod("On_IsFocus", BindingFlags.Public | BindingFlags.Static)!);
        
        Plugin.ManualLogger.LogInfo("Discord Game SDK initialized!");
    }
    
    private static readonly Dictionary<Discord.LogLevel, BepInEx.Logging.LogLevel> ConvertLogLevel = new() {
        { Discord.LogLevel.Error, BepInEx.Logging.LogLevel.Error },
        { Discord.LogLevel.Warn, BepInEx.Logging.LogLevel.Warning},
        { Discord.LogLevel.Info, BepInEx.Logging.LogLevel.Info },
        { Discord.LogLevel.Debug, BepInEx.Logging.LogLevel.Debug }
    };
    
    public void UpdatePresence(State state) {
        switch (state) {
            case State.MainMenu:
                NextPresence = new Discord.Activity {
                    Details = "In the main menu"
                };
                break;
            case State.Lobby:
                NextPresence = new Discord.Activity {
                    Details = "In a lobby"
                };
                break;
            case State.Focus:
                NextPresence = new Discord.Activity {
                    Details = "Focused",
                    State = ""
                };
                break;
            case State.Pomodoro:
                NextPresence = new Discord.Activity {
                    Details = "Pomodoro"
                };
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(state), state, "How did this even happen?");
        }
        
        ShouldUpdatePresence = true;
    }
    
    internal void Update() {
        if (ShouldUpdatePresence) {
            Plugin.ManualLogger.LogDebug("Changing activity! " +
                        $"State: {NextPresence.State}, " + 
                        $"Details: {NextPresence.Details}, " +
                        $"Timestamp: {NextPresence.Timestamps.Start}");
            
            DiscordInstance.GetActivityManager().UpdateActivity(NextPresence, (result) => {
                if (result == Discord.Result.Ok) {
                    Plugin.ManualLogger.LogDebug("Presence changed successfully!");
                } else {
                    Plugin.ManualLogger.LogWarning($"Failed to change presence: {result}");
                }
            });
        }
        
        ShouldUpdatePresence = false;
        
        try {
            DiscordInstance.RunCallbacks();
        } catch (Discord.ResultException e) {
            Plugin.ManualLogger.LogWarning($"Failed to run Discord callbacks ({e.Message})! Disposing Game SDK.");
            Dispose();
        }
    }

    private void Dispose() {
        DiscordInstance?.Dispose();
        
        Plugin.ManualLogger.LogInfo("Discord Game SDK disposed.");
    }
    
    private void LogHandler(Discord.LogLevel level, string message) {
        Plugin.ManualLogger.Log(ConvertLogLevel[level], message);
    }
    
    private static long DateTimeToDiscordTime(DateTime time) {
        return (long) Math.Floor((time.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);
    }
    
    private static void OnMainMenu(On.MainMenuUIController.orig_Awake orig, MainMenuUIController self) {
        Plugin.ManualLogger.LogDebug("On-hooking MainMenuUIController.Awake!");
        Instance.UpdatePresence(State.MainMenu);
        orig(self);
    }
    
    private static void ILLobbyCreate(ILContext il) {
        Plugin.ManualLogger.LogDebug("IL-hooking MultiplayerManager.CreateLobby!");
        
        if (Instance.StartTimestamp == 0) {
            Instance.StartTimestamp = DateTimeToDiscordTime(DateTime.UtcNow);
        }
        
        ILCursor cursor = new(il);

        cursor.GotoNext(MoveType.After,
            instr => instr.MatchCallvirt<PurrLobby.LobbyManager>("SetLobbyStarted"));
        
        cursor.Emit(OpCodes.Call, typeof(RichPresence).GetMethod("get_Instance"));
        cursor.Emit(OpCodes.Ldc_I4_1);
        cursor.Emit(OpCodes.Call, typeof(RichPresence).GetMethod("UpdatePresence"));
    }
}