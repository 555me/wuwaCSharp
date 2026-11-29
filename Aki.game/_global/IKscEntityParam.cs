using System;
using System.Collections.Generic;
using UnrealEngine;

public interface IKscEntityParam
{
	long CreatureId { get; set; }

	int SimpleCombatId { get; set; }

	string AssetPath { get; set; }

	int PropertyId { get; set; }

	FTransformDouble Transform { get; set; }

	USplineComponent? Spline { get; set; }

	Dictionary<int, int>? Buffs { get; set; }

	Dictionary<int, int>? AttributeMap { get; set; }

	Nullable Faction { get; set; }

	AActor? RenderActor { get; set; }

	bool? IsPreview { get; set; }

	Action<AKSC_Entity>? OnEntityAdd { get; set; }

	Action<AKSC_Entity>? FinishCallback { get; set; }

	Nullable WaitToBegin { get; set; }
}
