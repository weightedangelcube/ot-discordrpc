namespace DiscordRPC.Hooks;

public class MainMenuUIController {
    public static void On_MainMenu(On.MainMenuUIController.orig_Awake orig, global::MainMenuUIController self) {
        Plugin.ManualLogger.LogDebug("On-hooking MainMenuUIController.Awake!");
        RichPresence.Instance.UpdatePresence(RichPresence.State.MainMenu);
        orig(self);
    }
}