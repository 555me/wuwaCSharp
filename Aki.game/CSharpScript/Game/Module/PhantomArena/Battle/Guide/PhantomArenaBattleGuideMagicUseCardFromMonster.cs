using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public class PhantomArenaBattleGuideMagicUseCardFromMonster : PhantomArenaBattleGuideDataBase<IBvbChangeBoardCard>
{
	public PhantomArenaBattleGuideMagicUseCardFromMonster(EBvbPlayerOperationType type, BvbPlayerOperationConstraint param)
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
			Log.Instance.Error((ELogModule)272, (ELogAuthor)10, "PhantomArenaBattleGuideMagicUseCardFromMonster invalid value", new ReadOnlySpan<(string, object)>(("battleIndex", (object)num)));
		}
		if (Data.BoardPosIndexList != null && !Data.BoardPosIndexList.Contains(num + 1))
		{
			return false;
		}
		return true;
	}
}
