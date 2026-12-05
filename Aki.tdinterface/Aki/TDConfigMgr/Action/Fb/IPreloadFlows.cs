using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPreloadFlows : IPreloadCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPreloadFlows Instance;

	private PlayFlow? _FlowDataCache;

	private bool _FlowDataInited;

	public override EPreloadObjectType Type => (EPreloadObjectType)Instance.Type;

	public virtual PlayFlow FlowData
	{
		get
		{
			if (_FlowDataInited)
			{
				return _FlowDataCache;
			}
			_FlowDataInited = true;
			_FlowDataCache = PlayFlow.Create(Instance.FlowData);
			return _FlowDataCache;
		}
	}

	public static IPreloadFlows Create(Aki.UniverseEditor.Interface.Fbs.Action.IPreloadFlows? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPreloadFlows
		{
			Instance = instance.Value
		};
	}
}
