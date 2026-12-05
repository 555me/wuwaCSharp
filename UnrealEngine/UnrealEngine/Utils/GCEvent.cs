using System;
using System.Reflection;

namespace UnrealEngine.Utils;

public static class GCEvent
{
	public static Action<bool>? OnEnginePreGarbageCollectDelegate;

	[Obfuscation]
	internal static void TriggerPreGarbageCollectDelegate(bool IsLowMemory)
	{
		OnEnginePreGarbageCollectDelegate?.Invoke(IsLowMemory);
	}
}
