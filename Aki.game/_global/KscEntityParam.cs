using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnrealEngine;

public class KscEntityParam : IKscEntityParam
{
	public long CreatureId { get; set; }

	public int SimpleCombatId { get; set; }

	public string AssetPath { get; set; }

	public int PropertyId { get; set; }

	public FTransformDouble Transform
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public USplineComponent? Spline { get; set; }

	public Dictionary<int, int>? Buffs { get; set; }

	public Dictionary<int, int>? AttributeMap { get; set; }

	public Nullable Faction { get; set; }

	public AActor? RenderActor { get; set; }

	public bool? IsPreview { get; set; }

	public Action<AKSC_Entity>? OnEntityAdd { get; set; }

	public Action<AKSC_Entity>? FinishCallback { get; set; }

	public Nullable WaitToBegin { get; set; }
}
