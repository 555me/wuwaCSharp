using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowTemplateInitialLookAt
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowTemplateInitialLookAt Instance;

	private Aki.TDConfigMgr.Action.IActorLookAtData _TargetCache;

	private bool _TargetInited;

	public virtual int ActorIndex => Instance.ActorIndex;

	public virtual Aki.TDConfigMgr.Action.IActorLookAtData Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadIFlowTemplateInitialLookAt_Target(Instance);
			return _TargetCache;
		}
	}

	public static IFlowTemplateInitialLookAt Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowTemplateInitialLookAt? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowTemplateInitialLookAt
		{
			Instance = instance.Value
		};
	}
}
