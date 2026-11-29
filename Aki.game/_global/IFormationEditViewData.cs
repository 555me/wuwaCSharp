using System;

public class IFormationEditViewData
{
	public int? InitialFormationId;

	public Func<int, bool>? SwitchFormationCallback;

	public Action<int>? RenameFormationCallback;

	public Action? CloseCallback;

	public Action? ConfirmCallback;

	public Action<int>? QuickSelectConfirmCallback;
}
