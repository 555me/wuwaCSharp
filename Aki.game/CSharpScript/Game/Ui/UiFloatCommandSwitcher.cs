using System;
using System.Globalization;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public sealed class UiFloatCommandSwitcher : UiCommandSwitcherBase<float>
{
	public UiFloatCommandSwitcher(string commandName, float value, float? restoreValue = null, Action<string>? executeCommand = null)
		: base(commandName, value, restoreValue, executeCommand)
	{
	}

	protected override float GetCurrentValue()
	{
		return UKismetSystemLibrary.GetConsoleVariableFloatValue(CommandName);
	}

	protected override string FormatValue(float value)
	{
		return value.ToString("R", CultureInfo.InvariantCulture);
	}
}
