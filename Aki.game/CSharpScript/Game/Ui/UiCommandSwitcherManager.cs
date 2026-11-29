using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

internal sealed class UiCommandSwitcherManager
{
	private sealed class CommandState(UiCommandSwitcher firstSwitcher)
	{
		public readonly List<UiCommandSwitcher> Switchers = new List<UiCommandSwitcher>();

		public readonly Action RestoreCommand = firstSwitcher.CreateRestoreCommand();
	}

	private readonly Dictionary<string, CommandState> CommandStates = new Dictionary<string, CommandState>(StringComparer.OrdinalIgnoreCase);

	internal void Apply(UiCommandSwitcher switcher)
	{
		if (!CommandStates.TryGetValue(switcher.CommandName, out CommandState value))
		{
			value = new CommandState(switcher);
			CommandStates.Add(switcher.CommandName, value);
		}
		value.Switchers.Add(switcher);
		switcher.RunStartCommand();
	}

	internal bool Reapply(UiCommandSwitcher switcher)
	{
		if (!CommandStates.TryGetValue(switcher.CommandName, out CommandState value) || !value.Switchers.Remove(switcher))
		{
			return false;
		}
		value.Switchers.Add(switcher);
		switcher.RunStartCommand();
		return true;
	}

	internal void Restore(UiCommandSwitcher switcher)
	{
		if (!CommandStates.TryGetValue(switcher.CommandName, out CommandState value))
		{
			return;
		}
		int num = value.Switchers.IndexOf(switcher);
		if (num < 0)
		{
			return;
		}
		if (num == value.Switchers.Count - 1)
		{
			if (num > 0)
			{
				value.Switchers[num - 1].RunStartCommand();
			}
			else
			{
				value.RestoreCommand();
			}
		}
		value.Switchers.RemoveAt(num);
		if (value.Switchers.Count == 0)
		{
			CommandStates.Remove(switcher.CommandName);
		}
	}
}
