using System;
using System.Collections.Generic;

namespace Sharphereal.Core;

[StaticVariableRuleIgnore]
public static class StaticVariableRegistry
{
	private static readonly List<Action> Initializers = new List<Action>();

	private static readonly List<Action> Resetters = new List<Action>();

	public static int Count => Initializers.Count;

	public static void RegisterAndExecute(Action initAction, Action resetAction)
	{
		initAction();
		Initializers.Add(initAction);
		Resetters.Add(resetAction);
	}

	public static void CreateRequiredStaticDefaultValue()
	{
		foreach (Action initializer in Initializers)
		{
			initializer();
		}
	}

	public static void ResetRequiredStaticDefaultValue()
	{
		foreach (Action resetter in Resetters)
		{
			resetter();
		}
	}
}
