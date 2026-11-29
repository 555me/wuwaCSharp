using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

public sealed class SummonedSkillConfig
{
	public int SkillId { get; init; }

	public FVectorDouble Location
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		init
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FRotator Rotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		init
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool EnableEntity { get; init; } = true;

	public bool SyncHitStop { get; init; }

	public bool HideOnSkillEnd { get; init; } = true;

	public bool HideOnSummonerSkillEnd { get; init; }

	public bool HideOnTagCondition { get; init; }

	public IReadOnlyList<int> Tags { get; init; } = Array.Empty<int>();

	public bool AnyTag { get; init; }

	public bool ReverseTagCondition { get; init; }

	public bool HideOnDistanceCondition { get; init; }

	public bool IgnoreZ { get; init; }

	public ESkillBehaviorComparisonLogic DistanceComparison { get; init; }

	public float Distance { get; init; }

	public float DistanceRangeMin { get; init; }

	public float DistanceRangeMax { get; init; }

	public bool ReverseDistanceCondition { get; init; }

	public bool HideOnResummon { get; init; }

	public bool BlendOnResummon { get; init; } = true;

	public float ResummonBlendTime { get; init; } = 0.2f;

	public float SkillEndHideDelay { get; init; }

	public PD_CharacterControllerData_C? StartMaterial { get; init; }

	public TSoftObjectPtr<UEffectModelBase>? StartEffect { get; init; }

	public PD_CharacterControllerData_C? EndMaterial { get; init; }

	public TSoftObjectPtr<UEffectModelBase>? EndEffect { get; init; }

	public FVector EffectLocationOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		init
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public string Reason { get; init; } = "SummonedSkillUtil";
}
