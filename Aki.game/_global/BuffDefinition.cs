using System;

public class BuffDefinition
{
	public long? Id;

	public string Desc = "";

	public EBuffFormationPolicy FormationPolicy;

	public int Probability = 10000;

	public long[]? PrematureExpirationEffects;

	public long[]? RoutineExpirationEffects;

	public long[]? OverflowEffects;

	public IBuffModifierData[] Modifiers = Array.Empty<IBuffModifierData>();

	public int StackLimitCount = 1;

	public EBuffStackingType StackingType;

	public int DefaultStackCount = 1;

	public int StackAppendCount;

	public bool DenyOverflowAdd;

	public bool ClearStackOnOverflow;

	public EBuffDurationType DurationPolicy;

	public float[]? DurationMagnitude;

	public float[]? DurationMagnitude2;

	public int[]? DurationCalculationPolicy;

	public long[]? GameplayCueIds;

	public float Period;

	public bool ExecutePeriodicOnAdd;

	public EBuffPeriodicInhibitionPolicy PeriodicInhibitionPolicy;

	public EBuffStackDurationRefreshPolicy StackDurationRefreshPolicy = EBuffStackDurationRefreshPolicy.None;

	public EBuffStackPeriodResetPolicy StackPeriodResetPolicy = EBuffStackPeriodResetPolicy.None;

	public int StackExpirationRemoveNumber;

	public bool DurationAffectedByBulletTime;

	public int[]? RemoveBuffWithTags;

	public int[]? RemoveBuffWithTags2;

	public int[]? GrantedTags;

	public int[]? AddInstigatorTagRequirements;

	public int[]? AddInstigatorTagIgnores;

	public int[]? AddTagRequirements;

	public int[]? AddTagIgnores;

	public int[]? ActivateTagRequirements;

	public int[]? ActivateTagIgnores;

	public int[]? RemoveTagExistAll;

	public int[]? RemoveTagIgnores;

	public int[]? ImmuneTags;

	public int[]? ImmuneTagIgnores;

	public int[]? RemoveTagExistAny;

	public long[]? BuffsAddedByStackCountOnRemoved;

	public TBuffAction[]? BuffAction;

	public bool HasBuffEffect;

	public bool HasBuffPeriodExecution;

	public ExtraEffectParameters[] EffectInfos = Array.Empty<ExtraEffectParameters>();

	public bool DeadRemove = true;

	public bool DyingRemove = true;

	public bool OnlyLocalAdd;

	public IConfigOverrideRule[]? ConfigOverrides;
}
