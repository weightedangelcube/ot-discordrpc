namespace DiscordRPC.Hooks;

public class PlayerFocusControllerHooks {
    public delegate void orig_PlayerFocusController_set_IsFocus(PlayerFocusController self, bool value);

    // FIXME: for some reason, this doesn't run for the grass activities.
    
    public static void On_set_IsFocus(orig_PlayerFocusController_set_IsFocus orig, PlayerFocusController self, bool shouldFocus) {
        Plugin.ManualLogger.LogDebug("On-hooking PlayerFocusController.set_IsFocus!");

        if (shouldFocus) {
            RichPresence.Instance.UpdatePresence(RichPresence.State.Focus());
            orig(self, true);
        } else {
            RichPresence.Instance.UpdatePresence(RichPresence.State.Lobby());
            orig(self, false);
        }
    }
}