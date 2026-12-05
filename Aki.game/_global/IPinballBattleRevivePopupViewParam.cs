using System;

public interface IPinballBattleRevivePopupViewParam
{
	Action? ConfirmCallback { get; }

	Action? CancelCallback { get; }
}
