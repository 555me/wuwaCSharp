using System.Collections.Generic;

public static class ExtraEffectIdSets
{
	[StaticVariableRuleIgnore]
	public static readonly HashSet<EExtraEffectId> initExecutionIds = new HashSet<EExtraEffectId>
	{
		EExtraEffectId.AddBuffToAdjacentRole,
		EExtraEffectId.AddBuffToTarget,
		EExtraEffectId.QteExecution
	};

	[StaticVariableRuleIgnore]
	public static readonly HashSet<EExtraEffectId> periodExecutionIds = new HashSet<EExtraEffectId>
	{
		EExtraEffectId.AddBuffInstantByStackCount,
		EExtraEffectId.AddBulletInstantByStackCount,
		EExtraEffectId.AddEnergy,
		EExtraEffectId.ModifyFormationAttribute,
		EExtraEffectId.ExtendBuffDuration,
		EExtraEffectId.PeriodAddBuffToAdjacentEntity,
		EExtraEffectId.ModifyLife,
		EExtraEffectId.PeriodicExtraEffect,
		EExtraEffectId.PhantomAssist,
		EExtraEffectId.ReduceCd,
		EExtraEffectId.ReviveExecution,
		EExtraEffectId.ConvertBuffToAnother,
		EExtraEffectId.InvokePeriod,
		EExtraEffectId.ConvertAbnormalLight,
		EExtraEffectId.StartBattleQte,
		EExtraEffectId.RemoveBuffByFilter,
		EExtraEffectId.ModifyTeamMemberBuff,
		EExtraEffectId.BuffMapper,
		EExtraEffectId.StartCd,
		EExtraEffectId.AdjacentBuffStackToEffect,
		EExtraEffectId.ConvertBuffByGroup
	};
}
