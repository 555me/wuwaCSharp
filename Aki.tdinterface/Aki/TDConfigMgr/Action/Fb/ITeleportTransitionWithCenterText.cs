using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionWithCenterText : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithCenterText Instance;

	private PlayFlow? _CenterTextFlowCache;

	private bool _CenterTextFlowInited;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual PlayFlow CenterTextFlow
	{
		get
		{
			if (_CenterTextFlowInited)
			{
				return _CenterTextFlowCache;
			}
			_CenterTextFlowInited = true;
			_CenterTextFlowCache = PlayFlow.Create(Instance.CenterTextFlow);
			return _CenterTextFlowCache;
		}
	}

	public static ITeleportTransitionWithCenterText Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithCenterText? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionWithCenterText
		{
			Instance = instance.Value
		};
	}
}
