using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public class PhantomArenaBattleGuideUseItemCardSkill(EBvbPlayerOperationType type, BvbPlayerOperationConstraint param) : PhantomArenaBattleGuideDataBase<IBvbUseItemCardSkill>(type, param)
{
	protected int CardId = -1;

	public override bool CheckCanExecute(params object[] params_)
	{
		if (params_.Length < 1)
		{
			return false;
		}
		int num = (int)params_[0];
		if (num == -1)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)10, "PhantomArenaBattleGuideUseItemCardSkill invalid value", new ReadOnlySpan<(string, object)>(("battleIndex", (object)num)));
		}
		if (Data.BoardPosIndexList != null && !Data.BoardPosIndexList.Contains(num + 1))
		{
			return false;
		}
		return true;
	}

	public override void CacheGuideData(params object[] params_)
	{
		if (params_.Length >= 1)
		{
			CardId = (int)params_[0];
		}
	}

	public override bool CheckCanFinishGuide(params object[] params_)
	{
		if (params_.Length < 2)
		{
			return false;
		}
		EPhantomArenaSkillInteractExecuteResult ePhantomArenaSkillInteractExecuteResult = (EPhantomArenaSkillInteractExecuteResult)params_[0];
		IPhantomArenaGuideCardSkillData phantomArenaGuideCardSkillData = (IPhantomArenaGuideCardSkillData)params_[1];
		if (ePhantomArenaSkillInteractExecuteResult != EPhantomArenaSkillInteractExecuteResult.Success)
		{
			return false;
		}
		if (phantomArenaGuideCardSkillData.BuffType.HasValue && PhantomArenaSkillInteractFactory.HasSkillInteract((int)phantomArenaGuideCardSkillData.BuffType.Value))
		{
			return false;
		}
		if (phantomArenaGuideCardSkillData.CardId != CardId)
		{
			return false;
		}
		return true;
	}
}
