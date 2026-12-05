using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TKurotatoConditionStepUnion
{
	public TKurotatoConditionStep Type { get; set; }

	public object Value { get; set; }

	public TKurotatoConditionStepUnion()
	{
		Type = TKurotatoConditionStep.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IKurotatoConditionStepBattleT AsIKurotatoConditionStepBattle()
	{
		return As<IKurotatoConditionStepBattleT>();
	}

	public static TKurotatoConditionStepUnion FromIKurotatoConditionStepBattle(IKurotatoConditionStepBattleT _ikurotatoconditionstepbattle)
	{
		return new TKurotatoConditionStepUnion
		{
			Type = TKurotatoConditionStep.IKurotatoConditionStepBattle,
			Value = _ikurotatoconditionstepbattle
		};
	}

	public IKurotatoConditionStepChestRewardT AsIKurotatoConditionStepChestReward()
	{
		return As<IKurotatoConditionStepChestRewardT>();
	}

	public static TKurotatoConditionStepUnion FromIKurotatoConditionStepChestReward(IKurotatoConditionStepChestRewardT _ikurotatoconditionstepchestreward)
	{
		return new TKurotatoConditionStepUnion
		{
			Type = TKurotatoConditionStep.IKurotatoConditionStepChestReward,
			Value = _ikurotatoconditionstepchestreward
		};
	}

	public IKurotatoConditionStepEndT AsIKurotatoConditionStepEnd()
	{
		return As<IKurotatoConditionStepEndT>();
	}

	public static TKurotatoConditionStepUnion FromIKurotatoConditionStepEnd(IKurotatoConditionStepEndT _ikurotatoconditionstepend)
	{
		return new TKurotatoConditionStepUnion
		{
			Type = TKurotatoConditionStep.IKurotatoConditionStepEnd,
			Value = _ikurotatoconditionstepend
		};
	}

	public IKurotatoConditionStepPrepareT AsIKurotatoConditionStepPrepare()
	{
		return As<IKurotatoConditionStepPrepareT>();
	}

	public static TKurotatoConditionStepUnion FromIKurotatoConditionStepPrepare(IKurotatoConditionStepPrepareT _ikurotatoconditionstepprepare)
	{
		return new TKurotatoConditionStepUnion
		{
			Type = TKurotatoConditionStep.IKurotatoConditionStepPrepare,
			Value = _ikurotatoconditionstepprepare
		};
	}

	public IKurotatoConditionStepSaveRoleT AsIKurotatoConditionStepSaveRole()
	{
		return As<IKurotatoConditionStepSaveRoleT>();
	}

	public static TKurotatoConditionStepUnion FromIKurotatoConditionStepSaveRole(IKurotatoConditionStepSaveRoleT _ikurotatoconditionstepsaverole)
	{
		return new TKurotatoConditionStepUnion
		{
			Type = TKurotatoConditionStep.IKurotatoConditionStepSaveRole,
			Value = _ikurotatoconditionstepsaverole
		};
	}

	public IKurotatoConditionStepShoppingT AsIKurotatoConditionStepShopping()
	{
		return As<IKurotatoConditionStepShoppingT>();
	}

	public static TKurotatoConditionStepUnion FromIKurotatoConditionStepShopping(IKurotatoConditionStepShoppingT _ikurotatoconditionstepshopping)
	{
		return new TKurotatoConditionStepUnion
		{
			Type = TKurotatoConditionStep.IKurotatoConditionStepShopping,
			Value = _ikurotatoconditionstepshopping
		};
	}

	public IKurotatoConditionStepUpdateBatchT AsIKurotatoConditionStepUpdateBatch()
	{
		return As<IKurotatoConditionStepUpdateBatchT>();
	}

	public static TKurotatoConditionStepUnion FromIKurotatoConditionStepUpdateBatch(IKurotatoConditionStepUpdateBatchT _ikurotatoconditionstepupdatebatch)
	{
		return new TKurotatoConditionStepUnion
		{
			Type = TKurotatoConditionStep.IKurotatoConditionStepUpdateBatch,
			Value = _ikurotatoconditionstepupdatebatch
		};
	}

	public IKurotatoConditionStepUpgradeRewardT AsIKurotatoConditionStepUpgradeReward()
	{
		return As<IKurotatoConditionStepUpgradeRewardT>();
	}

	public static TKurotatoConditionStepUnion FromIKurotatoConditionStepUpgradeReward(IKurotatoConditionStepUpgradeRewardT _ikurotatoconditionstepupgradereward)
	{
		return new TKurotatoConditionStepUnion
		{
			Type = TKurotatoConditionStep.IKurotatoConditionStepUpgradeReward,
			Value = _ikurotatoconditionstepupgradereward
		};
	}

	public static int Pack(FlatBufferBuilder builder, TKurotatoConditionStepUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TKurotatoConditionStep.IKurotatoConditionStepBattle => IKurotatoConditionStepBattle.Pack(builder, _o.AsIKurotatoConditionStepBattle()).Value, 
			TKurotatoConditionStep.IKurotatoConditionStepChestReward => IKurotatoConditionStepChestReward.Pack(builder, _o.AsIKurotatoConditionStepChestReward()).Value, 
			TKurotatoConditionStep.IKurotatoConditionStepEnd => IKurotatoConditionStepEnd.Pack(builder, _o.AsIKurotatoConditionStepEnd()).Value, 
			TKurotatoConditionStep.IKurotatoConditionStepPrepare => IKurotatoConditionStepPrepare.Pack(builder, _o.AsIKurotatoConditionStepPrepare()).Value, 
			TKurotatoConditionStep.IKurotatoConditionStepSaveRole => IKurotatoConditionStepSaveRole.Pack(builder, _o.AsIKurotatoConditionStepSaveRole()).Value, 
			TKurotatoConditionStep.IKurotatoConditionStepShopping => IKurotatoConditionStepShopping.Pack(builder, _o.AsIKurotatoConditionStepShopping()).Value, 
			TKurotatoConditionStep.IKurotatoConditionStepUpdateBatch => IKurotatoConditionStepUpdateBatch.Pack(builder, _o.AsIKurotatoConditionStepUpdateBatch()).Value, 
			TKurotatoConditionStep.IKurotatoConditionStepUpgradeReward => IKurotatoConditionStepUpgradeReward.Pack(builder, _o.AsIKurotatoConditionStepUpgradeReward()).Value, 
			_ => 0, 
		};
	}
}
