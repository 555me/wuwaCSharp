using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public abstract class PhantomArenaBattleGuideDataBase<T> : IPhantomArenaTabViewModelBase where T : IBvbPlayerOperationType
{
	protected T Data;

	protected BvbPlayerOperationConstraint Param;

	public string Tips { get; set; }

	public EBvbPlayerOperationType Type
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public PhantomArenaBattleGuideDataBase(EBvbPlayerOperationType type, BvbPlayerOperationConstraint param)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Type = type;
		Param = param;
		Tips = Param.TidPromptTxt;
		Data = (T)(object)Param.EnableOperation;
	}

	public abstract bool CheckCanExecute(params object[] params_);

	public virtual void CacheGuideData(params object[] params_)
	{
	}

	public virtual bool CheckCanFinishGuide(params object[] params_)
	{
		return true;
	}
}
