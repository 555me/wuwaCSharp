using System;
using System.Globalization;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public sealed class UiIntCommandSwitcher : UiCommandSwitcherBase<int>
{
	public UiIntCommandSwitcher(string commandName, int value, int? restoreValue = null, Action<string>? executeCommand = null)
		: base(commandName, value, restoreValue, executeCommand)
	{
	}

	protected override int GetCurrentValue()
	{
		return UKismetSystemLibrary.GetConsoleVariableIntValue(CommandName);
	}

	protected override string FormatValue(int value)
	{
		return value.ToString(CultureInfo.InvariantCulture);
	}
}
