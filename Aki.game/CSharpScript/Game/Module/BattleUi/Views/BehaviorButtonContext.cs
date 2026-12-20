using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public sealed class BehaviorButtonContext
{
	private readonly Func<bool> IsPressingCallback;

	private readonly Func<bool> CanInteractCallback;

	public AActor ButtonActor { get; }

	internal BehaviorButtonContext(AActor buttonActor, Func<bool> isPressing, Func<bool> canInteract)
	{
		ButtonActor = buttonActor;
		IsPressingCallback = isPressing;
		CanInteractCallback = canInteract;
	}

	public bool IsPressing()
	{
		return IsPressingCallback();
	}

	public bool CanInteract()
	{
		return CanInteractCallback();
	}
}
