using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public interface IEventStepItem
{
	int StepId { get; }

	EStepType StepType { get; }

	Action<int, EStepType>? CanInteractCallback { get; set; }

	Action<int, int>? ExecuteStep { get; set; }

	void MaskClick();

	UUIItem? GetOriginalItem();
}
