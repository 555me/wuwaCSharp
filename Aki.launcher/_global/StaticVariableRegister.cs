using System;
using Sharphereal.Core;
using UnrealEngine.Utils;

[StaticVariableRuleIgnore]
public static class StaticVariableRegister
{
	public static void RegisterAndExecute(Action initAction, Action resetAction)
	{
		try
		{
			StaticVariableRegistry.RegisterAndExecute(initAction, resetAction);
		}
		catch (Exception item)
		{
			UnrealLogger.Error("LRX->执行静态变量创建函数异常", new ReadOnlySpan<(string, object)>(("Exception: ", (object)item)));
		}
	}

	public static void CreateRequiredStaticDefaultValue()
	{
		UnrealLogger.Info("LRX->执行静态变量创建", new ReadOnlySpan<(string, object)>(("Count: ", (object)StaticVariableRegistry.Count)));
		StaticVariableRegistry.CreateRequiredStaticDefaultValue();
	}

	public static void ResetRequiredStaticDefaultValue()
	{
		UnrealLogger.Info("LRX->执行静态变量重置", new ReadOnlySpan<(string, object)>(("Count: ", (object)StaticVariableRegistry.Count)));
		StaticVariableRegistry.ResetRequiredStaticDefaultValue();
	}
}
