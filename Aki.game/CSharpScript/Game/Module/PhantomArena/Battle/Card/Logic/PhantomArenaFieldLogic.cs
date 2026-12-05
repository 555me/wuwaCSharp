using System;
using CSharpScript.Game.Module.PhantomArena.Battle.View;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card.Logic;

public class PhantomArenaFieldLogic : PhantomArenaCardLogic
{
	public PhantomArenaFieldLogic(PhantomArenaCard card, PhantomArenaBattleProxy viewProxy)
		: base(card, viewProxy)
	{
	}

	public override Tuple<bool, EPhantomCardSettingFailReason> CheckFunctionalSettingCondition(PhantomArenaCard oldCard)
	{
		if (oldCard != null)
		{
			return Tuple.Create(item1: false, EPhantomCardSettingFailReason.ExistCard);
		}
		return Tuple.Create(item1: true, EPhantomCardSettingFailReason.None);
	}

	public override Tuple<bool, EPhantomCardSettingFailReason> CheckMonsterSettingCondition(PhantomArenaCard oldCard)
	{
		return Tuple.Create(item1: false, EPhantomCardSettingFailReason.FieldCantDragToMonster);
	}

	protected override Tuple<bool, EPhantomCardSettingFailReason> OnCheckRecycleSettingConditionFromHead()
	{
		return Tuple.Create(item1: false, EPhantomCardSettingFailReason.FieldCantDragToRecycle);
	}

	protected override Tuple<bool, EPhantomCardSettingFailReason> OnCheckRecycleSettingConditionFromFunctional()
	{
		return Tuple.Create(item1: false, EPhantomCardSettingFailReason.FieldCantDragToRecycle);
	}
}
