using System;
using System.Reflection;
using MonoMod.Utils;

namespace DiscordRPC;

public static class Utils {
    public static MethodInfo GetAsyncStateMachineTarget(this MethodInfo method) {
        Type t_StateMachineAttribute = typeof(object).Assembly.GetType("System.Runtime.CompilerServices.AsyncStateMachineAttribute");
        PropertyInfo p_StateMachineType = t_StateMachineAttribute?.GetProperty("StateMachineType");

        foreach (Attribute attrib in method.GetCustomAttributes(false)) {
            if (t_StateMachineAttribute.IsCompatible(attrib.GetType())) {
                return (p_StateMachineType.GetValue(attrib, null) as Type)?.GetMethod("MoveNext",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            }
        }
        return null;
    }
}