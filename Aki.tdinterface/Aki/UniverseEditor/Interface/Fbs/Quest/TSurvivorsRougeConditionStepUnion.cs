using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TSurvivorsRougeConditionStepUnion
{
	public TSurvivorsRougeConditionStep Type { get; set; }

	public object Value { get; set; }

	public TSurvivorsRougeConditionStepUnion()
	{
		Type = TSurvivorsRougeConditionStep.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISurvivorsRougeConditionStepBattleT AsISurvivorsRougeConditionStepBattle()
	{
		return As<ISurvivorsRougeConditionStepBattleT>();
	}

	public static TSurvivorsRougeConditionStepUnion FromISurvivorsRougeConditionStepBattle(ISurvivorsRougeConditionStepBattleT _isurvivorsrougeconditionstepbattle)
	{
		return new TSurvivorsRougeConditionStepUnion
		{
			Type = TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepBattle,
			Value = _isurvivorsrougeconditionstepbattle
		};
	}

	public ISurvivorsRougeConditionStepChestRewardT AsISurvivorsRougeConditionStepChestReward()
	{
		return As<ISurvivorsRougeConditionStepChestRewardT>();
	}

	public static TSurvivorsRougeConditionStepUnion FromISurvivorsRougeConditionStepChestReward(ISurvivorsRougeConditionStepChestRewardT _isurvivorsrougeconditionstepchestreward)
	{
		return new TSurvivorsRougeConditionStepUnion
		{
			Type = TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepChestReward,
			Value = _isurvivorsrougeconditionstepchestreward
		};
	}

	public ISurvivorsRougeConditionStepChooseItemT AsISurvivorsRougeConditionStepChooseItem()
	{
		return As<ISurvivorsRougeConditionStepChooseItemT>();
	}

	public static TSurvivorsRougeConditionStepUnion FromISurvivorsRougeConditionStepChooseItem(ISurvivorsRougeConditionStepChooseItemT _isurvivorsrougeconditionstepchooseitem)
	{
		return new TSurvivorsRougeConditionStepUnion
		{
			Type = TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepChooseItem,
			Value = _isurvivorsrougeconditionstepchooseitem
		};
	}

	public ISurvivorsRougeConditionStepChooseWeaponT AsISurvivorsRougeConditionStepChooseWeapon()
	{
		return As<ISurvivorsRougeConditionStepChooseWeaponT>();
	}

	public static TSurvivorsRougeConditionStepUnion FromISurvivorsRougeConditionStepChooseWeapon(ISurvivorsRougeConditionStepChooseWeaponT _isurvivorsrougeconditionstepchooseweapon)
	{
		return new TSurvivorsRougeConditionStepUnion
		{
			Type = TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepChooseWeapon,
			Value = _isurvivorsrougeconditionstepchooseweapon
		};
	}

	public ISurvivorsRougeConditionStepEndT AsISurvivorsRougeConditionStepEnd()
	{
		return As<ISurvivorsRougeConditionStepEndT>();
	}

	public static TSurvivorsRougeConditionStepUnion FromISurvivorsRougeConditionStepEnd(ISurvivorsRougeConditionStepEndT _isurvivorsrougeconditionstepend)
	{
		return new TSurvivorsRougeConditionStepUnion
		{
			Type = TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepEnd,
			Value = _isurvivorsrougeconditionstepend
		};
	}

	public ISurvivorsRougeConditionStepPrepareT AsISurvivorsRougeConditionStepPrepare()
	{
		return As<ISurvivorsRougeConditionStepPrepareT>();
	}

	public static TSurvivorsRougeConditionStepUnion FromISurvivorsRougeConditionStepPrepare(ISurvivorsRougeConditionStepPrepareT _isurvivorsrougeconditionstepprepare)
	{
		return new TSurvivorsRougeConditionStepUnion
		{
			Type = TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepPrepare,
			Value = _isurvivorsrougeconditionstepprepare
		};
	}

	public ISurvivorsRougeConditionStepShoppingT AsISurvivorsRougeConditionStepShopping()
	{
		return As<ISurvivorsRougeConditionStepShoppingT>();
	}

	public static TSurvivorsRougeConditionStepUnion FromISurvivorsRougeConditionStepShopping(ISurvivorsRougeConditionStepShoppingT _isurvivorsrougeconditionstepshopping)
	{
		return new TSurvivorsRougeConditionStepUnion
		{
			Type = TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepShopping,
			Value = _isurvivorsrougeconditionstepshopping
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSurvivorsRougeConditionStepUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepBattle => ISurvivorsRougeConditionStepBattle.Pack(builder, _o.AsISurvivorsRougeConditionStepBattle()).Value, 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepChestReward => ISurvivorsRougeConditionStepChestReward.Pack(builder, _o.AsISurvivorsRougeConditionStepChestReward()).Value, 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepChooseItem => ISurvivorsRougeConditionStepChooseItem.Pack(builder, _o.AsISurvivorsRougeConditionStepChooseItem()).Value, 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepChooseWeapon => ISurvivorsRougeConditionStepChooseWeapon.Pack(builder, _o.AsISurvivorsRougeConditionStepChooseWeapon()).Value, 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepEnd => ISurvivorsRougeConditionStepEnd.Pack(builder, _o.AsISurvivorsRougeConditionStepEnd()).Value, 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepPrepare => ISurvivorsRougeConditionStepPrepare.Pack(builder, _o.AsISurvivorsRougeConditionStepPrepare()).Value, 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepShopping => ISurvivorsRougeConditionStepShopping.Pack(builder, _o.AsISurvivorsRougeConditionStepShopping()).Value, 
			_ => 0, 
		};
	}
}
