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
    
    // TODO: join lobby time
    
    private Discord.Activity NextPresence;
    private bool ShouldUpdatePresence;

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
            Hooks.MultiplayerManagerHooks.IL_LobbyCreate);
        
        On.MainMenuUIController.Awake += Hooks.MainMenuUIControllerHooks.On_MainMenu;

        Hook Hook_IsFocus = new Hook(
            typeof(PlayerFocusController).GetProperty("IsFocus")!.GetSetMethod(),
            typeof(Hooks.PlayerFocusControllerHooks).GetMethod("On_set_IsFocus", BindingFlags.Public | BindingFlags.Static)!);
        
        Hook Hook_PomodoroType = new Hook(
            typeof(PomodoroController).GetProperty("PomodoroType")!.GetSetMethod(),
            typeof(Hooks.PomodoroControllerHooks).GetMethod("On_set_PomodoroType", BindingFlags.Public | BindingFlags.Static)!);
        
        Plugin.ManualLogger.LogInfo("Discord Game SDK initialized!");
    }

    private static readonly Dictionary<Discord.LogLevel, BepInEx.Logging.LogLevel> ConvertLogLevel = new() {
        { Discord.LogLevel.Error, BepInEx.Logging.LogLevel.Error },
        { Discord.LogLevel.Warn, BepInEx.Logging.LogLevel.Warning },
        { Discord.LogLevel.Info, BepInEx.Logging.LogLevel.Info },
        { Discord.LogLevel.Debug, BepInEx.Logging.LogLevel.Debug }
    };
    
    public void UpdatePresence(Discord.Activity activity) {
        NextPresence = activity;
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

    internal static long DateTimeToDiscordTime(DateTime time) {
        return (long) Math.Floor((time.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);
    }
    
    public static class State {
        public static Discord.Activity MainMenu() {
            return new() {
                Details = "In the main menu"
            };
        }
        
        public static Discord.Activity Lobby() {
            return new() {
                State = "In a lobby"
            };
        }

        public static Discord.Activity Focus(string focusType) {
            return new() {
                State = "Focused: " + focusType
            };
        }
        
        public static Discord.Activity Pomodoro(bool isBreak, DateTime endTime, string focusType) {
            if (!isBreak) {
                return new() {
                    State = "Focused: " + focusType,
                    Details = "Pomodoro timer active",
                    Timestamps = { End = DateTimeToDiscordTime(endTime) }
                };
            }
            
            return new() {
                State = "On a break",
                Timestamps = { End = DateTimeToDiscordTime(endTime) }
            };
        }
    }
}