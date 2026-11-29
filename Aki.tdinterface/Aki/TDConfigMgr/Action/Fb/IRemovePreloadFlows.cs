using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemovePreloadFlows : IRemovePreloadResourceCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadFlows Instance;

	private PlayFlow? _FlowIdCache;

	private bool _FlowIdInited;

	public override ERemovePreloadResourceObjectType Type => (ERemovePreloadResourceObjectType)Instance.Type;

	public virtual PlayFlow FlowId
	{
		get
		{
			if (_FlowIdInited)
			{
				return _FlowIdCache;
			}
			_FlowIdInited = true;
			_FlowIdCache = PlayFlow.Create(Instance.FlowId);
			return _FlowIdCache;
		}
	}

	public static IRemovePreloadFlows Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadFlows? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemovePreloadFlows
		{
			Instance = instance.Value
		};
	}
}
