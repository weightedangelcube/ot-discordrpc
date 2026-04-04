using System;

namespace DiscordRPC.Hooks;

public class PomodoroControllerHooks {
    public delegate void orig_PomodoroController_set_PomodoroType(PomodoroController self, PomodoroType type);

    // TODO: change this to an IL hook so it runs exactly when Play() is called, so there's not a ~6 sec offset
    
    public static void On_set_PomodoroType(orig_PomodoroController_set_PomodoroType orig, PomodoroController self,
        PomodoroType type) {
        Plugin.ManualLogger.LogDebug("On-hooking PomodoroController.set_PomodoroType!");
        DateTime focusTimerEnds = DateTime.Now + new TimeSpan(0, MonoSingleton<DataManager>.I.PlayerData.FocusMinute, 0);
        DateTime shortBreakEnds = DateTime.Now + new TimeSpan(0, MonoSingleton<DataManager>.I.PlayerData.ShortMinute, 0);
        DateTime longBreakEnds = DateTime.Now + new TimeSpan(0, MonoSingleton<DataManager>.I.PlayerData.LongMinute, 0);
        var focusType = NetworkSingleton<TextChannelManager>.I.MainFocusController.FocusType.ToString();
        
        switch (type) {
            case PomodoroType.None:
                RichPresence.Instance.UpdatePresence(RichPresence.State.Focus(focusType));
                orig(self, type);
                break;
            case PomodoroType.Study:
                RichPresence.Instance.UpdatePresence(RichPresence.State.Pomodoro(false, focusTimerEnds, focusType));
                orig(self, type);
                break;
            case PomodoroType.Break:
                RichPresence.Instance.UpdatePresence(RichPresence.State.Pomodoro(true, shortBreakEnds, focusType));
                orig(self, type);
                break;
            case PomodoroType.LongBreak:
                RichPresence.Instance.UpdatePresence(RichPresence.State.Pomodoro(true, longBreakEnds, focusType));
                orig(self, type);
                break;
        }
    }
}