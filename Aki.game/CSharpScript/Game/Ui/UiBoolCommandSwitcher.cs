using System;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public sealed class UiBoolCommandSwitcher : UiCommandSwitcherBase<bool>
{
	public UiBoolCommandSwitcher(string commandName, bool value, bool? restoreValue = null, Action<string>? executeCommand = null)
		: base(commandName, value, restoreValue, executeCommand)
	{
	}

	protected override bool GetCurrentValue()
	{
		return UKismetSystemLibrary.GetConsoleVariableBoolValue(CommandName);
	}

	protected override string FormatValue(bool value)
	{
		if (!value)
		{
			return "0";
		}
		return "1";
	}
}
