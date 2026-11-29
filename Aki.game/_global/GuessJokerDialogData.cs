using System;
using UnrealEngine;

public class GuessJokerDialogData : IGuessJokerDialogData
{
	public Func<EGuessJokerPlayerType, UUIItem?>? GetDialogItem { get; set; }

	public Func<EGuessJokerPlayerType, UUIText?>? GetDialogText { get; set; }

	public Action<EGuessJokerPlayerType, string, Action>? OnDialogStart { get; set; }

	public Action<EGuessJokerPlayerType, Action>? OnDialogEnd { get; set; }

	public Action<EGuessJokerPlayerType>? OnCancelDialogStartAnim { get; set; }
}
