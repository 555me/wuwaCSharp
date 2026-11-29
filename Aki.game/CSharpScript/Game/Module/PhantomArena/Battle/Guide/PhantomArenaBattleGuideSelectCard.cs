using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public class PhantomArenaBattleGuideSelectCard : PhantomArenaBattleGuideDataBase<IBvbSelectCard>
{
	public PhantomArenaBattleGuideSelectCard(EBvbPlayerOperationType type, BvbPlayerOperationConstraint param)
		: base(type, param)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public override bool CheckCanExecute(params object[] params_)
	{
		if (params_.Length < 1)
		{
			return false;
		}
		int num = (int)params_[0];
		if (num == -1)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)10, "PhantomArenaBattleGuideRecycleCardFromMonster invalid value", new ReadOnlySpan<(string, object)>(("cardId", (object)num)));
		}
		if (Data.CardIdList != null && !Data.CardIdList.Contains(num))
		{
			return false;
		}
		return true;
	}
}
