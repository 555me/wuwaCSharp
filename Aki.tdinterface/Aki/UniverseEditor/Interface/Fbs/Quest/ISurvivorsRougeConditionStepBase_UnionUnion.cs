using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISurvivorsRougeConditionStepBase_UnionUnion
{
	public ISurvivorsRougeConditionStepBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISurvivorsRougeConditionStepBase_UnionUnion()
	{
		Type = ISurvivorsRougeConditionStepBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISurvivorsRougeConditionStepBaseT AsISurvivorsRougeConditionStepBase()
	{
		return As<ISurvivorsRougeConditionStepBaseT>();
	}

	public static ISurvivorsRougeConditionStepBase_UnionUnion FromISurvivorsRougeConditionStepBase(ISurvivorsRougeConditionStepBaseT _isurvivorsrougeconditionstepbase)
	{
		return new ISurvivorsRougeConditionStepBase_UnionUnion
		{
			Type = ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepBase,
			Value = _isurvivorsrougeconditionstepbase
		};
	}

	public ISurvivorsRougeConditionStepPrepareT AsISurvivorsRougeConditionStepPrepare()
	{
		return As<ISurvivorsRougeConditionStepPrepareT>();
	}

	public static ISurvivorsRougeConditionStepBase_UnionUnion FromISurvivorsRougeConditionStepPrepare(ISurvivorsRougeConditionStepPrepareT _isurvivorsrougeconditionstepprepare)
	{
		return new ISurvivorsRougeConditionStepBase_UnionUnion
		{
			Type = ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepPrepare,
			Value = _isurvivorsrougeconditionstepprepare
		};
	}

	public ISurvivorsRougeConditionStepBattleT AsISurvivorsRougeConditionStepBattle()
	{
		return As<ISurvivorsRougeConditionStepBattleT>();
	}

	public static ISurvivorsRougeConditionStepBase_UnionUnion FromISurvivorsRougeConditionStepBattle(ISurvivorsRougeConditionStepBattleT _isurvivorsrougeconditionstepbattle)
	{
		return new ISurvivorsRougeConditionStepBase_UnionUnion
		{
			Type = ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepBattle,
			Value = _isurvivorsrougeconditionstepbattle
		};
	}

	public ISurvivorsRougeConditionStepEndT AsISurvivorsRougeConditionStepEnd()
	{
		return As<ISurvivorsRougeConditionStepEndT>();
	}

	public static ISurvivorsRougeConditionStepBase_UnionUnion FromISurvivorsRougeConditionStepEnd(ISurvivorsRougeConditionStepEndT _isurvivorsrougeconditionstepend)
	{
		return new ISurvivorsRougeConditionStepBase_UnionUnion
		{
			Type = ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepEnd,
			Value = _isurvivorsrougeconditionstepend
		};
	}

	public ISurvivorsRougeConditionStepChestRewardT AsISurvivorsRougeConditionStepChestReward()
	{
		return As<ISurvivorsRougeConditionStepChestRewardT>();
	}

	public static ISurvivorsRougeConditionStepBase_UnionUnion FromISurvivorsRougeConditionStepChestReward(ISurvivorsRougeConditionStepChestRewardT _isurvivorsrougeconditionstepchestreward)
	{
		return new ISurvivorsRougeConditionStepBase_UnionUnion
		{
			Type = ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepChestReward,
			Value = _isurvivorsrougeconditionstepchestreward
		};
	}

	public ISurvivorsRougeConditionStepChooseWeaponT AsISurvivorsRougeConditionStepChooseWeapon()
	{
		return As<ISurvivorsRougeConditionStepChooseWeaponT>();
	}

	public static ISurvivorsRougeConditionStepBase_UnionUnion FromISurvivorsRougeConditionStepChooseWeapon(ISurvivorsRougeConditionStepChooseWeaponT _isurvivorsrougeconditionstepchooseweapon)
	{
		return new ISurvivorsRougeConditionStepBase_UnionUnion
		{
			Type = ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepChooseWeapon,
			Value = _isurvivorsrougeconditionstepchooseweapon
		};
	}

	public ISurvivorsRougeConditionStepChooseItemT AsISurvivorsRougeConditionStepChooseItem()
	{
		return As<ISurvivorsRougeConditionStepChooseItemT>();
	}

	public static ISurvivorsRougeConditionStepBase_UnionUnion FromISurvivorsRougeConditionStepChooseItem(ISurvivorsRougeConditionStepChooseItemT _isurvivorsrougeconditionstepchooseitem)
	{
		return new ISurvivorsRougeConditionStepBase_UnionUnion
		{
			Type = ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepChooseItem,
			Value = _isurvivorsrougeconditionstepchooseitem
		};
	}

	public ISurvivorsRougeConditionStepShoppingT AsISurvivorsRougeConditionStepShopping()
	{
		return As<ISurvivorsRougeConditionStepShoppingT>();
	}

	public static ISurvivorsRougeConditionStepBase_UnionUnion FromISurvivorsRougeConditionStepShopping(ISurvivorsRougeConditionStepShoppingT _isurvivorsrougeconditionstepshopping)
	{
		return new ISurvivorsRougeConditionStepBase_UnionUnion
		{
			Type = ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepShopping,
			Value = _isurvivorsrougeconditionstepshopping
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISurvivorsRougeConditionStepBase_UnionUnion _o)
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
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepBase => ISurvivorsRougeConditionStepBase.Pack(builder, _o.AsISurvivorsRougeConditionStepBase()).Value, 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepPrepare => ISurvivorsRougeConditionStepPrepare.Pack(builder, _o.AsISurvivorsRougeConditionStepPrepare()).Value, 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepBattle => ISurvivorsRougeConditionStepBattle.Pack(builder, _o.AsISurvivorsRougeConditionStepBattle()).Value, 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepEnd => ISurvivorsRougeConditionStepEnd.Pack(builder, _o.AsISurvivorsRougeConditionStepEnd()).Value, 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepChestReward => ISurvivorsRougeConditionStepChestReward.Pack(builder, _o.AsISurvivorsRougeConditionStepChestReward()).Value, 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepChooseWeapon => ISurvivorsRougeConditionStepChooseWeapon.Pack(builder, _o.AsISurvivorsRougeConditionStepChooseWeapon()).Value, 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepChooseItem => ISurvivorsRougeConditionStepChooseItem.Pack(builder, _o.AsISurvivorsRougeConditionStepChooseItem()).Value, 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepShopping => ISurvivorsRougeConditionStepShopping.Pack(builder, _o.AsISurvivorsRougeConditionStepShopping()).Value, 
			_ => 0, 
		};
	}
}
