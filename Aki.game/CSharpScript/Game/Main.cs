using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Utils;

namespace CSharpScript.Game;

public class Main
{
	[ModuleInitializer]
	public static void Init()
	{
		ScriptEvent.OnEnginePreGarbageCollectDelegate = (Action<bool>)Delegate.Combine(ScriptEvent.OnEnginePreGarbageCollectDelegate, new Action<bool>(OnPreGC));
	}

	private static void OnPreGC(bool IsLowMemory)
	{
		if (IsLowMemory)
		{
			GC.Collect(GC.MaxGeneration);
		}
	}

	[Obfuscation]
	public static void DoMain(UGameInstance gameInstance)
	{
		GameProcedure.Start(gameInstance);
	}
}
