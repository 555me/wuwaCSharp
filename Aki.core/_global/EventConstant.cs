using System;
using System.Collections.Generic;
using System.Reflection;
using CSharpScript.Core.Utils.StaticVariableReset;

[StaticVariablePriority(100)]
public class EventConstant : IStaticVariableResetter
{
	public static Dictionary<Enum, Stat> NameStateMap;

	public static Dictionary<MethodInfo, Stat> HandleStatMap;

	static EventConstant()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		NameStateMap = new Dictionary<Enum, Stat>();
		HandleStatMap = new Dictionary<MethodInfo, Stat>();
	}

	public static void ResetStaticDefaultValue()
	{
		NameStateMap = null;
		HandleStatMap = null;
	}
}
