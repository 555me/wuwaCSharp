using System;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiCommandSwitcher : UiSwitcherBase
{
	internal readonly string CommandName;

	private readonly string? StartCommand;

	private readonly string? EndCommand;

	private readonly Action<string>? ExecuteCommand;

	protected UiCommandSwitcher(string commandName, Action<string>? executeCommand)
		: base(commandName)
	{
		CommandName = commandName;
		ExecuteCommand = executeCommand;
	}

	public UiCommandSwitcher(string startCommand, string endCommand, Action<string>? executeCommand = null)
		: base(startCommand)
	{
		CommandName = startCommand.Split(' ')[0];
		StartCommand = startCommand;
		EndCommand = endCommand;
		ExecuteCommand = executeCommand;
	}

	protected override void ApplyInternal()
	{
		UiManager.Instance.CommandSwitcherManager.Apply(this);
	}

	protected override void RestoreInternal()
	{
		UiManager.Instance.CommandSwitcherManager.Restore(this);
	}

	internal void Reapply()
	{
		if (!UiManager.Instance.CommandSwitcherManager.Reapply(this))
		{
			ApplyInternal();
		}
	}

	internal virtual bool IsSameRequest(UiCommandSwitcher other)
	{
		if (GetType() == other.GetType() && ExecuteCommand == other.ExecuteCommand && StartCommand == other.StartCommand)
		{
			return EndCommand == other.EndCommand;
		}
		return false;
	}

	internal virtual void RunStartCommand()
	{
		RunCommand(StartCommand);
	}

	internal virtual Action CreateRestoreCommand()
	{
		return () =>
		{
			RunCommand(EndCommand);
		};
	}

	protected void RunCommand(string command)
	{
		if (ExecuteCommand != null)
		{
			ExecuteCommand(command);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, command, (APlayerController)null);
		}
	}
}
