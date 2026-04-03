using BepInEx;
using BepInEx.Logging;

namespace DiscordRPC;

[BepInPlugin(modGUID, modName, modVersion)]
public class Plugin : BaseUnityPlugin {
    public static ManualLogSource ManualLogger = BepInEx.Logging.Logger.CreateLogSource(modGUID);

    public const string modGUID = "dev.angelcube.ontogether.discordrpc";
    public const string modName = "Discord RPC";
    public const string modVersion = "0.1.0";
    
    private void Awake() {
        ManualLogger.LogInfo("Initializing Discord RPC plugin!");
        RichPresence.Instance = new RichPresence();
        RichPresence.Instance.Awake();
    }

    private void Update() {
        RichPresence.Instance.Update();
    }


    

    
    
    
    
}