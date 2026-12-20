using System;
using System.Collections.Generic;

namespace CSharpScript.Game.InputSetting;

public sealed class InputActionKeysChangedBatch
{
	private readonly HashSet<string> ChangedActionNames;

	public IReadOnlyList<string> ActionNames { get; }

	internal InputActionKeysChangedBatch(List<string> actionNames)
	{
		ActionNames = actionNames.ToArray();
		ChangedActionNames = new HashSet<string>(actionNames, StringComparer.Ordinal);
	}

	public bool Contains(string? actionName)
	{
		if (actionName != null)
		{
			return ChangedActionNames.Contains(actionName);
		}
		return false;
	}
}
