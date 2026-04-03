using MonoMod.RuntimeDetour;

namespace DiscordRPC.Hooks;

public class PlayerFocusController {
    public delegate void orig_PlayerFocusController_set_IsFocus(global::PlayerFocusController self, bool value);

    public static void On_IsFocus(orig_PlayerFocusController_set_IsFocus orig, global::PlayerFocusController self, bool shouldFocus) {
        Plugin.ManualLogger.LogDebug("On-hooking PlayerFocusController.set_IsFocus!");

        if (shouldFocus) {
            RichPresence.Instance.UpdatePresence(RichPresence.State.Focus);
            orig(self, true);
        } else {
            RichPresence.Instance.UpdatePresence(RichPresence.State.Lobby);
            orig(self, false);
        }
    }
}