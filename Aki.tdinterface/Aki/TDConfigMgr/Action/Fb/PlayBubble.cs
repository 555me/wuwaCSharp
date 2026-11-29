using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayBubble : ActionParams
{
	private IPlayBubble Instance;

	private IBubbleIndex? _FlowCache;

	private bool _FlowInited;

	private IBubbleRangeCylinderConfig? _TriggerCylinderConfigCache;

	private bool _TriggerCylinderConfigInited;

	public virtual int? EntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EntityId;
		}
	}

	public virtual IBubbleIndex Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = IBubbleIndex.Create(Instance.Flow);
			return _FlowCache;
		}
	}

	public virtual bool? IsRangeFollowEntity
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsRangeFollowEntity;
		}
	}

	public virtual bool? IsAudioOccludedByScene
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsAudioOccludedByScene;
		}
	}

	public virtual IBubbleRangeCylinderConfig? TriggerCylinderConfig
	{
		get
		{
			if (_TriggerCylinderConfigInited)
			{
				return _TriggerCylinderConfigCache;
			}
			_TriggerCylinderConfigInited = true;
			_TriggerCylinderConfigCache = IBubbleRangeCylinderConfig.Create(Instance.TriggerCylinderConfig);
			return _TriggerCylinderConfigCache;
		}
	}

	public virtual bool? IsPlayMouthAnim
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.IsPlayMouthAnim;
		}
	}

	public static PlayBubble Create(IPlayBubble? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayBubble
		{
			Instance = instance.Value
		};
	}
}
