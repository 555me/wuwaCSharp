using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public class PhantomArenaBattleGuideEndTime : PhantomArenaBattleGuideDataBase<IBvbEndTurn>
{
	public PhantomArenaBattleGuideEndTime(EBvbPlayerOperationType type, BvbPlayerOperationConstraint param)
		: base(type, param)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public override bool CheckCanExecute(params object[] params_)
	{
		return true;
	}
}
