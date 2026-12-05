using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public class PhantomArenaBattleGuideUseFieldCardSkill(EBvbPlayerOperationType type, BvbPlayerOperationConstraint param) : PhantomArenaBattleGuideDataBase<IBvbUseFieldCardSkill>(type, param)
{
	protected int CardId = -1;

	protected int SkillId;

	public override bool CheckCanExecute(params object[] params_)
	{
		return true;
	}

	public override void CacheGuideData(params object[] params_)
	{
		if (params_.Length >= 2)
		{
			CardId = (int)params_[0];
			SkillId = (int)params_[1];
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
