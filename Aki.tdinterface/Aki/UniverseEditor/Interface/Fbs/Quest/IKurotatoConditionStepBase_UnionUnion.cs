using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoConditionStepBase_UnionUnion
{
	public IKurotatoConditionStepBase_Union Type { get; set; }

	public object Value { get; set; }

	public IKurotatoConditionStepBase_UnionUnion()
	{
		Type = IKurotatoConditionStepBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IKurotatoConditionStepBaseT AsIKurotatoConditionStepBase()
	{
		return As<IKurotatoConditionStepBaseT>();
	}

	public static IKurotatoConditionStepBase_UnionUnion FromIKurotatoConditionStepBase(IKurotatoConditionStepBaseT _ikurotatoconditionstepbase)
	{
		return new IKurotatoConditionStepBase_UnionUnion
		{
			Type = IKurotatoConditionStepBase_Union.IKurotatoConditionStepBase,
			Value = _ikurotatoconditionstepbase
		};
	}

	public IKurotatoConditionStepPrepareT AsIKurotatoConditionStepPrepare()
	{
		return As<IKurotatoConditionStepPrepareT>();
	}

	public static IKurotatoConditionStepBase_UnionUnion FromIKurotatoConditionStepPrepare(IKurotatoConditionStepPrepareT _ikurotatoconditionstepprepare)
	{
		return new IKurotatoConditionStepBase_UnionUnion
		{
			Type = IKurotatoConditionStepBase_Union.IKurotatoConditionStepPrepare,
			Value = _ikurotatoconditionstepprepare
		};
	}

	public IKurotatoConditionStepBattleT AsIKurotatoConditionStepBattle()
	{
		return As<IKurotatoConditionStepBattleT>();
	}

	public static IKurotatoConditionStepBase_UnionUnion FromIKurotatoConditionStepBattle(IKurotatoConditionStepBattleT _ikurotatoconditionstepbattle)
	{
		return new IKurotatoConditionStepBase_UnionUnion
		{
			Type = IKurotatoConditionStepBase_Union.IKurotatoConditionStepBattle,
			Value = _ikurotatoconditionstepbattle
		};
	}

	public IKurotatoConditionStepEndT AsIKurotatoConditionStepEnd()
	{
		return As<IKurotatoConditionStepEndT>();
	}

	public static IKurotatoConditionStepBase_UnionUnion FromIKurotatoConditionStepEnd(IKurotatoConditionStepEndT _ikurotatoconditionstepend)
	{
		return new IKurotatoConditionStepBase_UnionUnion
		{
			Type = IKurotatoConditionStepBase_Union.IKurotatoConditionStepEnd,
			Value = _ikurotatoconditionstepend
		};
	}

	public IKurotatoConditionStepSaveRoleT AsIKurotatoConditionStepSaveRole()
	{
		return As<IKurotatoConditionStepSaveRoleT>();
	}

	public static IKurotatoConditionStepBase_UnionUnion FromIKurotatoConditionStepSaveRole(IKurotatoConditionStepSaveRoleT _ikurotatoconditionstepsaverole)
	{
		return new IKurotatoConditionStepBase_UnionUnion
		{
			Type = IKurotatoConditionStepBase_Union.IKurotatoConditionStepSaveRole,
			Value = _ikurotatoconditionstepsaverole
		};
	}

	public IKurotatoConditionStepChestRewardT AsIKurotatoConditionStepChestReward()
	{
		return As<IKurotatoConditionStepChestRewardT>();
	}

	public static IKurotatoConditionStepBase_UnionUnion FromIKurotatoConditionStepChestReward(IKurotatoConditionStepChestRewardT _ikurotatoconditionstepchestreward)
	{
		return new IKurotatoConditionStepBase_UnionUnion
		{
			Type = IKurotatoConditionStepBase_Union.IKurotatoConditionStepChestReward,
			Value = _ikurotatoconditionstepchestreward
		};
	}

	public IKurotatoConditionStepUpgradeRewardT AsIKurotatoConditionStepUpgradeReward()
	{
		return As<IKurotatoConditionStepUpgradeRewardT>();
	}

	public static IKurotatoConditionStepBase_UnionUnion FromIKurotatoConditionStepUpgradeReward(IKurotatoConditionStepUpgradeRewardT _ikurotatoconditionstepupgradereward)
	{
		return new IKurotatoConditionStepBase_UnionUnion
		{
			Type = IKurotatoConditionStepBase_Union.IKurotatoConditionStepUpgradeReward,
			Value = _ikurotatoconditionstepupgradereward
		};
	}

	public IKurotatoConditionStepShoppingT AsIKurotatoConditionStepShopping()
	{
		return As<IKurotatoConditionStepShoppingT>();
	}

	public static IKurotatoConditionStepBase_UnionUnion FromIKurotatoConditionStepShopping(IKurotatoConditionStepShoppingT _ikurotatoconditionstepshopping)
	{
		return new IKurotatoConditionStepBase_UnionUnion
		{
			Type = IKurotatoConditionStepBase_Union.IKurotatoConditionStepShopping,
			Value = _ikurotatoconditionstepshopping
		};
	}

	public IKurotatoConditionStepUpdateBatchT AsIKurotatoConditionStepUpdateBatch()
	{
		return As<IKurotatoConditionStepUpdateBatchT>();
	}

	public static IKurotatoConditionStepBase_UnionUnion FromIKurotatoConditionStepUpdateBatch(IKurotatoConditionStepUpdateBatchT _ikurotatoconditionstepupdatebatch)
	{
		return new IKurotatoConditionStepBase_UnionUnion
		{
			Type = IKurotatoConditionStepBase_Union.IKurotatoConditionStepUpdateBatch,
			Value = _ikurotatoconditionstepupdatebatch
		};
	}

	public static int Pack(FlatBufferBuilder builder, IKurotatoConditionStepBase_UnionUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepBase => IKurotatoConditionStepBase.Pack(builder, _o.AsIKurotatoConditionStepBase()).Value, 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepPrepare => IKurotatoConditionStepPrepare.Pack(builder, _o.AsIKurotatoConditionStepPrepare()).Value, 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepBattle => IKurotatoConditionStepBattle.Pack(builder, _o.AsIKurotatoConditionStepBattle()).Value, 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepEnd => IKurotatoConditionStepEnd.Pack(builder, _o.AsIKurotatoConditionStepEnd()).Value, 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepSaveRole => IKurotatoConditionStepSaveRole.Pack(builder, _o.AsIKurotatoConditionStepSaveRole()).Value, 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepChestReward => IKurotatoConditionStepChestReward.Pack(builder, _o.AsIKurotatoConditionStepChestReward()).Value, 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepUpgradeReward => IKurotatoConditionStepUpgradeReward.Pack(builder, _o.AsIKurotatoConditionStepUpgradeReward()).Value, 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepShopping => IKurotatoConditionStepShopping.Pack(builder, _o.AsIKurotatoConditionStepShopping()).Value, 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepUpdateBatch => IKurotatoConditionStepUpdateBatch.Pack(builder, _o.AsIKurotatoConditionStepUpdateBatch()).Value, 
			_ => 0, 
		};
	}
}
