namespace DiscordRPC.Hooks;

public class MainMenuUIControllerHooks {
    public static void On_MainMenu(On.MainMenuUIController.orig_Awake orig, MainMenuUIController self) {
        Plugin.ManualLogger.LogDebug("On-hooking MainMenuUIController.Awake!");
        RichPresence.Instance.UpdatePresence(RichPresence.State.MainMenu());
        orig(self);
    }
}