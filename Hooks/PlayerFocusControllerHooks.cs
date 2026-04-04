namespace DiscordRPC.Hooks;

public class PlayerFocusControllerHooks {
    public delegate void orig_PlayerFocusController_set_IsFocus(PlayerFocusController self, bool value);
    
    public static void On_set_IsFocus(orig_PlayerFocusController_set_IsFocus orig, PlayerFocusController self, bool shouldFocus) {
        Plugin.ManualLogger.LogDebug("On-hooking PlayerFocusController.set_IsFocus!");
        var focusType = NetworkSingleton<TextChannelManager>.I.MainFocusController.FocusType.ToString();
        
        if (shouldFocus) {
            RichPresence.Instance.UpdatePresence(RichPresence.State.Focus(focusType));
            orig(self, true);
        } else {
            RichPresence.Instance.UpdatePresence(RichPresence.State.Lobby());
            orig(self, false);
        }
    }
}