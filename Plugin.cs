using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;

namespace DiscordRPC;

[BepInPlugin(modGUID, modName, modVersion)]
public class Plugin : BaseUnityPlugin {
    public static ManualLogSource mls = BepInEx.Logging.Logger.CreateLogSource(modGUID);

    public const string modGUID = "dev.angelcube.ontogether.discordrpc";
    public const string modName = "Discord RPC";
    public const string modVersion = "0.1.0";
    
    public static Plugin Instance { get; private set; } = null;
    private Discord.Discord DiscordInstance;
    
    private Discord.Activity NextPresence;
    private bool ShouldUpdatePresence;

    private long StartTimestamp = 0;
    
    private static readonly Dictionary<Discord.LogLevel, LogLevel> ConvertLogLevel = new Dictionary<Discord.LogLevel, LogLevel>() {
        { Discord.LogLevel.Error, LogLevel.Error },
        { Discord.LogLevel.Warn, LogLevel.Warning},
        { Discord.LogLevel.Info, LogLevel.Info },
        { Discord.LogLevel.Debug, LogLevel.Debug }
    };

    private void Awake() {
        mls.LogInfo("Initializing Discord RPC plugin!");
        
        mls.LogInfo("Discord Game SDK initializing...");
        try {
            DiscordInstance = new Discord.Discord(1482820139127672874, (ulong) Discord.CreateFlags.NoRequireDiscord);
        } catch (Exception e) {
            mls.LogError("Could not initialize Discord Game SDK!");
            mls.LogInfo(e);
            return;
        }
        DiscordInstance.SetLogHook(Discord.LogLevel.Debug, LogHandler);
        DiscordInstance.GetUserManager().OnCurrentUserUpdate += () => {
            Discord.User user = DiscordInstance.GetUserManager().GetCurrentUser();
            mls.LogInfo($"Connected to user {user.Username}!");
        };
        
        On.MainMenuUIController.Awake += OnMainMenu;
        
        mls.LogInfo("Discord Game SDK initialized!");
    }


    public void Update() {
        if (ShouldUpdatePresence) {
            mls.LogDebug("Changing activity! " +
                                $"State: {NextPresence.State}, " + 
                                $"Details: {NextPresence.Details}, " +
                                $"Timestamp: {NextPresence.Timestamps.Start}");
            
            DiscordInstance.GetActivityManager().UpdateActivity(NextPresence, (result) => {
                if (result == Discord.Result.Ok) {
                    mls.LogDebug("Presence changed successfully!");
                } else {
                    mls.LogWarning($"Failed to change presence: {result}");
                }
            });
        }
        
        ShouldUpdatePresence = false;
        
        try {
            DiscordInstance.RunCallbacks();
        } catch (Discord.ResultException e) {
            mls.LogWarning($"Failed to run Discord callbacks ({e.Message})! Disposing Game SDK.");
            Dispose();
        }
    }

    private void Dispose() {
        DiscordInstance?.Dispose();
        Instance = null;
        
        mls.LogInfo("Discord Game SDK disposed.");
    }
    
    private void LogHandler(Discord.LogLevel level, string message) {
        mls.Log(ConvertLogLevel[level], message);
    }

    private void OnMainMenu(On.MainMenuUIController.orig_Awake orig, MainMenuUIController self) {
        UpdatePresence();
        orig(self);
    }
    
    internal void UpdatePresence() {
        if (true) {
            NextPresence = new Discord.Activity {
                Details = "In Menus"
            };
        } else {
            // TODO: implement in game presence...
        }
        
        ShouldUpdatePresence = true;
    }
}