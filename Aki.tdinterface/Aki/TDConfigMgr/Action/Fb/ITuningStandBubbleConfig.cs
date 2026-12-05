using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITuningStandBubbleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITuningStandBubbleConfig Instance;

	private PlayFlow? _FlowCache;

	private bool _FlowInited;

	public virtual ETuningStandBubbleTriggerType TriggerType => (ETuningStandBubbleTriggerType)Instance.TriggerType;

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = PlayFlow.Create(Instance.Flow);
			return _FlowCache;
		}
	}

	public static ITuningStandBubbleConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ITuningStandBubbleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITuningStandBubbleConfig
		{
			Instance = instance.Value
		};
	}
}
