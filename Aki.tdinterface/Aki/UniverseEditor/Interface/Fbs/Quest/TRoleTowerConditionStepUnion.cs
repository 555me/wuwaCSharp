using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TRoleTowerConditionStepUnion
{
	public TRoleTowerConditionStep Type { get; set; }

	public object Value { get; set; }

	public TRoleTowerConditionStepUnion()
	{
		Type = TRoleTowerConditionStep.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRoleTowerConditionStepBattleT AsIRoleTowerConditionStepBattle()
	{
		return As<IRoleTowerConditionStepBattleT>();
	}

	public static TRoleTowerConditionStepUnion FromIRoleTowerConditionStepBattle(IRoleTowerConditionStepBattleT _iroletowerconditionstepbattle)
	{
		return new TRoleTowerConditionStepUnion
		{
			Type = TRoleTowerConditionStep.IRoleTowerConditionStepBattle,
			Value = _iroletowerconditionstepbattle
		};
	}

	public IRoleTowerConditionStepLoadSubLevelT AsIRoleTowerConditionStepLoadSubLevel()
	{
		return As<IRoleTowerConditionStepLoadSubLevelT>();
	}

	public static TRoleTowerConditionStepUnion FromIRoleTowerConditionStepLoadSubLevel(IRoleTowerConditionStepLoadSubLevelT _iroletowerconditionsteploadsublevel)
	{
		return new TRoleTowerConditionStepUnion
		{
			Type = TRoleTowerConditionStep.IRoleTowerConditionStepLoadSubLevel,
			Value = _iroletowerconditionsteploadsublevel
		};
	}

	public IRoleTowerConditionStepPrepareT AsIRoleTowerConditionStepPrepare()
	{
		return As<IRoleTowerConditionStepPrepareT>();
	}

	public static TRoleTowerConditionStepUnion FromIRoleTowerConditionStepPrepare(IRoleTowerConditionStepPrepareT _iroletowerconditionstepprepare)
	{
		return new TRoleTowerConditionStepUnion
		{
			Type = TRoleTowerConditionStep.IRoleTowerConditionStepPrepare,
			Value = _iroletowerconditionstepprepare
		};
	}

	public IRoleTowerConditionStepSettleT AsIRoleTowerConditionStepSettle()
	{
		return As<IRoleTowerConditionStepSettleT>();
	}

	public static TRoleTowerConditionStepUnion FromIRoleTowerConditionStepSettle(IRoleTowerConditionStepSettleT _iroletowerconditionstepsettle)
	{
		return new TRoleTowerConditionStepUnion
		{
			Type = TRoleTowerConditionStep.IRoleTowerConditionStepSettle,
			Value = _iroletowerconditionstepsettle
		};
	}

	public IRoleTowerConditionStepTeamUpgradeT AsIRoleTowerConditionStepTeamUpgrade()
	{
		return As<IRoleTowerConditionStepTeamUpgradeT>();
	}

	public static TRoleTowerConditionStepUnion FromIRoleTowerConditionStepTeamUpgrade(IRoleTowerConditionStepTeamUpgradeT _iroletowerconditionstepteamupgrade)
	{
		return new TRoleTowerConditionStepUnion
		{
			Type = TRoleTowerConditionStep.IRoleTowerConditionStepTeamUpgrade,
			Value = _iroletowerconditionstepteamupgrade
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRoleTowerConditionStepUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRoleTowerConditionStep.IRoleTowerConditionStepBattle => IRoleTowerConditionStepBattle.Pack(builder, _o.AsIRoleTowerConditionStepBattle()).Value, 
			TRoleTowerConditionStep.IRoleTowerConditionStepLoadSubLevel => IRoleTowerConditionStepLoadSubLevel.Pack(builder, _o.AsIRoleTowerConditionStepLoadSubLevel()).Value, 
			TRoleTowerConditionStep.IRoleTowerConditionStepPrepare => IRoleTowerConditionStepPrepare.Pack(builder, _o.AsIRoleTowerConditionStepPrepare()).Value, 
			TRoleTowerConditionStep.IRoleTowerConditionStepSettle => IRoleTowerConditionStepSettle.Pack(builder, _o.AsIRoleTowerConditionStepSettle()).Value, 
			TRoleTowerConditionStep.IRoleTowerConditionStepTeamUpgrade => IRoleTowerConditionStepTeamUpgrade.Pack(builder, _o.AsIRoleTowerConditionStepTeamUpgrade()).Value, 
			_ => 0, 
		};
	}
}
