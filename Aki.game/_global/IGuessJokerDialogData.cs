using System;
using UnrealEngine;

public interface IGuessJokerDialogData
{
	Func<EGuessJokerPlayerType, UUIItem?>? GetDialogItem { get; }

	Func<EGuessJokerPlayerType, UUIText?>? GetDialogText { get; }

	Action<EGuessJokerPlayerType, string, Action>? OnDialogStart { get; }

	Action<EGuessJokerPlayerType, Action>? OnDialogEnd { get; }

	Action<EGuessJokerPlayerType>? OnCancelDialogStartAnim { get; }
}
