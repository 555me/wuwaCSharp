using System;
using System.Collections.Generic;

namespace UnrealEngine.Service;

public class IConsoleManager
{
	public static void RegisterConsoleCommand(string Name, string Help, Action Command, EConsoleVariableFlags Flags)
	{
		FSharpherealConsoleCommandDelegate Command2 = new FSharpherealConsoleCommandDelegate();
		Command2.Bind(Command);
		UConsoleCommandBPL.RegisterConsoleCommand(Name, Help, in Command2, (uint)Flags);
	}

	public static void RegisterConsoleCommand(string Name, string Help, FSharpherealConsoleCommandWithArgsDelegate.FSharpherealConsoleCommandWithArgsDelegate_ScriptDelegate Command, EConsoleVariableFlags Flags)
	{
		FSharpherealConsoleCommandWithArgsDelegate Command2 = new FSharpherealConsoleCommandWithArgsDelegate();
		Command2.Bind(Command);
		UConsoleCommandBPL.RegisterConsoleCommandWithArgs(Name, Help, in Command2, (uint)Flags);
	}

	public static void RegisterConsoleCommand(string Name, string Help, Action<UWorld?> Command, EConsoleVariableFlags Flags)
	{
		FSharpherealConsoleCommandWithWorldDelegate Command2 = new FSharpherealConsoleCommandWithWorldDelegate();
		Command2.Bind(Command);
		UConsoleCommandBPL.RegisterConsoleCommandWithWorld(Name, Help, in Command2, (uint)Flags);
	}

	public static void RegisterConsoleCommand(string Name, string Help, FSharpherealConsoleCommandWithWorldAndArgsDelegate.FSharpherealConsoleCommandWithWorldAndArgsDelegate_ScriptDelegate Command, EConsoleVariableFlags Flags)
	{
		FSharpherealConsoleCommandWithWorldAndArgsDelegate Command2 = new FSharpherealConsoleCommandWithWorldAndArgsDelegate();
		Command2.Bind(Command);
		UConsoleCommandBPL.RegisterConsoleCommandWithWorldAndArgs(Name, Help, in Command2, (uint)Flags);
	}

	public static bool GetConsoleBoolVariable(string Name)
	{
		bool Result = false;
		if (!UConsoleCommandBPL.GetConsoleBoolVariable(Name, ref Result))
		{
			throw new KeyNotFoundException();
		}
		return Result;
	}

	public static int GetConsoleIntVariable(string Name)
	{
		int Result = 0;
		if (!UConsoleCommandBPL.GetConsoleIntVariable(Name, ref Result))
		{
			throw new KeyNotFoundException();
		}
		return Result;
	}

	public static float GetConsoleFloatVariable(string Name)
	{
		float Result = 0f;
		if (!UConsoleCommandBPL.GetConsoleFloatVariable(Name, ref Result))
		{
			throw new KeyNotFoundException();
		}
		return Result;
	}

	public static string GetConsoleStringVariable(string Name)
	{
		string Result = null;
		if (!UConsoleCommandBPL.GetConsoleStringVariable(Name, ref Result))
		{
			throw new KeyNotFoundException();
		}
		return Result;
	}

	public static bool SetConsoleVariable(string Name, bool Value, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_SetByCode)
	{
		return UConsoleCommandBPL.SetConsoleBoolVariable(Name, Value, (uint)Flags);
	}

	public static bool SetConsoleVariable(string Name, int Value, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_SetByCode)
	{
		return UConsoleCommandBPL.SetConsoleIntVariable(Name, Value, (uint)Flags);
	}

	public static bool SetConsoleVariable(string Name, float Value, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_SetByCode)
	{
		return UConsoleCommandBPL.SetConsoleFloatVariable(Name, Value, (uint)Flags);
	}

	public static bool SetConsoleVariable(string Name, string Value, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_SetByCode)
	{
		return UConsoleCommandBPL.SetConsoleStringVariable(Name, Value, (uint)Flags);
	}

	public static void RegisterConsoleVariable(string Name, bool DefaultValue, string Help, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_Default)
	{
		UConsoleCommandBPL.RegisterConsoleBoolVariable(Name, DefaultValue, Help, (uint)Flags);
	}

	public static void RegisterConsoleVariable(string Name, int DefaultValue, string Help, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_Default)
	{
		UConsoleCommandBPL.RegisterConsoleIntVariable(Name, DefaultValue, Help, (uint)Flags);
	}

	public static void RegisterConsoleVariable(string Name, float DefaultValue, string Help, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_Default)
	{
		UConsoleCommandBPL.RegisterConsoleFloatVariable(Name, DefaultValue, Help, (uint)Flags);
	}

	public static void RegisterConsoleVariable(string Name, string DefaultValue, string Help, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_Default)
	{
		UConsoleCommandBPL.RegisterConsoleStringVariable(Name, DefaultValue, Help, (uint)Flags);
	}
}
