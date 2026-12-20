using System;
using System.Reflection;

namespace UnrealEngine.Utils;

public static class ScriptEvent
{
	public static Action? OnTeardown;

	public static Action<bool>? OnEnginePreGarbageCollectDelegate;

	[Obfuscation]
	internal static void TriggerTeardown()
	{
		OnTeardown?.Invoke();
	}

	[Obfuscation]
	internal static void TriggerPreGarbageCollectDelegate(bool IsLowMemory)
	{
		OnEnginePreGarbageCollectDelegate?.Invoke(IsLowMemory);
	}
}
