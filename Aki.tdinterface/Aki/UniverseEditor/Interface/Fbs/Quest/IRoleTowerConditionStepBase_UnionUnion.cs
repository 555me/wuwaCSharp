using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerConditionStepBase_UnionUnion
{
	public IRoleTowerConditionStepBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRoleTowerConditionStepBase_UnionUnion()
	{
		Type = IRoleTowerConditionStepBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRoleTowerConditionStepBaseT AsIRoleTowerConditionStepBase()
	{
		return As<IRoleTowerConditionStepBaseT>();
	}

	public static IRoleTowerConditionStepBase_UnionUnion FromIRoleTowerConditionStepBase(IRoleTowerConditionStepBaseT _iroletowerconditionstepbase)
	{
		return new IRoleTowerConditionStepBase_UnionUnion
		{
			Type = IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepBase,
			Value = _iroletowerconditionstepbase
		};
	}

	public IRoleTowerConditionStepPrepareT AsIRoleTowerConditionStepPrepare()
	{
		return As<IRoleTowerConditionStepPrepareT>();
	}

	public static IRoleTowerConditionStepBase_UnionUnion FromIRoleTowerConditionStepPrepare(IRoleTowerConditionStepPrepareT _iroletowerconditionstepprepare)
	{
		return new IRoleTowerConditionStepBase_UnionUnion
		{
			Type = IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepPrepare,
			Value = _iroletowerconditionstepprepare
		};
	}

	public IRoleTowerConditionStepBattleT AsIRoleTowerConditionStepBattle()
	{
		return As<IRoleTowerConditionStepBattleT>();
	}

	public static IRoleTowerConditionStepBase_UnionUnion FromIRoleTowerConditionStepBattle(IRoleTowerConditionStepBattleT _iroletowerconditionstepbattle)
	{
		return new IRoleTowerConditionStepBase_UnionUnion
		{
			Type = IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepBattle,
			Value = _iroletowerconditionstepbattle
		};
	}

	public IRoleTowerConditionStepSettleT AsIRoleTowerConditionStepSettle()
	{
		return As<IRoleTowerConditionStepSettleT>();
	}

	public static IRoleTowerConditionStepBase_UnionUnion FromIRoleTowerConditionStepSettle(IRoleTowerConditionStepSettleT _iroletowerconditionstepsettle)
	{
		return new IRoleTowerConditionStepBase_UnionUnion
		{
			Type = IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepSettle,
			Value = _iroletowerconditionstepsettle
		};
	}

	public IRoleTowerConditionStepTeamUpgradeT AsIRoleTowerConditionStepTeamUpgrade()
	{
		return As<IRoleTowerConditionStepTeamUpgradeT>();
	}

	public static IRoleTowerConditionStepBase_UnionUnion FromIRoleTowerConditionStepTeamUpgrade(IRoleTowerConditionStepTeamUpgradeT _iroletowerconditionstepteamupgrade)
	{
		return new IRoleTowerConditionStepBase_UnionUnion
		{
			Type = IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepTeamUpgrade,
			Value = _iroletowerconditionstepteamupgrade
		};
	}

	public IRoleTowerConditionStepLoadSubLevelT AsIRoleTowerConditionStepLoadSubLevel()
	{
		return As<IRoleTowerConditionStepLoadSubLevelT>();
	}

	public static IRoleTowerConditionStepBase_UnionUnion FromIRoleTowerConditionStepLoadSubLevel(IRoleTowerConditionStepLoadSubLevelT _iroletowerconditionsteploadsublevel)
	{
		return new IRoleTowerConditionStepBase_UnionUnion
		{
			Type = IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepLoadSubLevel,
			Value = _iroletowerconditionsteploadsublevel
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRoleTowerConditionStepBase_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepBase => IRoleTowerConditionStepBase.Pack(builder, _o.AsIRoleTowerConditionStepBase()).Value, 
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepPrepare => IRoleTowerConditionStepPrepare.Pack(builder, _o.AsIRoleTowerConditionStepPrepare()).Value, 
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepBattle => IRoleTowerConditionStepBattle.Pack(builder, _o.AsIRoleTowerConditionStepBattle()).Value, 
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepSettle => IRoleTowerConditionStepSettle.Pack(builder, _o.AsIRoleTowerConditionStepSettle()).Value, 
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepTeamUpgrade => IRoleTowerConditionStepTeamUpgrade.Pack(builder, _o.AsIRoleTowerConditionStepTeamUpgrade()).Value, 
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepLoadSubLevel => IRoleTowerConditionStepLoadSubLevel.Pack(builder, _o.AsIRoleTowerConditionStepLoadSubLevel()).Value, 
			_ => 0, 
		};
	}
}
