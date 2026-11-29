using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RemoveFlowInteractOption : ActionParams
{
	private IRemoveFlowInteractOption Instance;

	private IFlowIndex? _FlowCache;

	private bool _FlowInited;

	public virtual IFlowIndex Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = IFlowIndex.Create(Instance.Flow);
			return _FlowCache;
		}
	}

	public virtual int EntityId => Instance.EntityId;

	public virtual string? InteractToken => Instance.InteractToken;

	public static RemoveFlowInteractOption Create(IRemoveFlowInteractOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RemoveFlowInteractOption
		{
			Instance = instance.Value
		};
	}
}
