using System;

namespace CSharpScript.Game.Ui;

public abstract class UiCommandSwitcherBase<T> : UiCommandSwitcher where T : struct, IEquatable<T>
{
	private readonly T StartValue;

	private readonly T? EndValue;

	private T OriginalValue;

	internal T RestoreValue => EndValue ?? OriginalValue;

	protected UiCommandSwitcherBase(string commandName, T value, T? restoreValue, Action<string>? executeCommand)
		: base(commandName, executeCommand)
	{
		StartValue = value;
		EndValue = restoreValue;
	}

	protected override void ApplyInternal()
	{
		if (!EndValue.HasValue)
		{
			OriginalValue = GetCurrentValue();
		}
		base.ApplyInternal();
	}

	internal override bool IsSameRequest(UiCommandSwitcher other)
	{
		if (other is UiCommandSwitcherBase<T> uiCommandSwitcherBase && base.IsSameRequest(other) && StartValue.Equals(uiCommandSwitcherBase.StartValue))
		{
			return Nullable.Equals(EndValue, uiCommandSwitcherBase.EndValue);
		}
		return false;
	}

	internal override void RunStartCommand()
	{
		SetValue(StartValue);
	}

	internal override Action CreateRestoreCommand()
	{
		T restoreValue = RestoreValue;
		return () =>
		{
			SetValue(restoreValue);
		};
	}

	private void SetValue(T value)
	{
		if (!value.Equals(GetCurrentValue()))
		{
			RunCommand(CommandName + " " + FormatValue(value));
		}
	}

	protected abstract T GetCurrentValue();

	protected abstract string FormatValue(T value);
}
