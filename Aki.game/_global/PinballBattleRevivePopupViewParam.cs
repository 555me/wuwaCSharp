using System;

public class PinballBattleRevivePopupViewParam : IPinballBattleRevivePopupViewParam
{
	public Action? ConfirmCallback { get; set; }

	public Action? CancelCallback { get; set; }
}
