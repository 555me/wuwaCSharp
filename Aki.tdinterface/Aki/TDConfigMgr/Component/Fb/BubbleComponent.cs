using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class BubbleComponent : IComponentBase
{
	private IBubbleComponent Instance;

	private List<int> _NpcIdsCache;

	private bool _NpcIdsInited;

	private List<IConditionBubbleData> _FlowsCache;

	private bool _FlowsInited;

	private IBubbleRangeCylinderConfig? _TriggerCylinderConfigCache;

	private bool _TriggerCylinderConfigInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<int> NpcIds
	{
		get
		{
			if (_NpcIdsInited)
			{
				return _NpcIdsCache;
			}
			_NpcIdsInited = true;
			int npcIdsLength = Instance.NpcIdsLength;
			_NpcIdsCache = new List<int>(npcIdsLength);
			for (int i = 0; i < npcIdsLength; i++)
			{
				_NpcIdsCache.Add(Instance.NpcIds(i));
			}
			return _NpcIdsCache;
		}
	}

	public virtual float EnterRange => Instance.EnterRange;

	public virtual float LeaveRange => Instance.LeaveRange;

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

	public virtual List<IConditionBubbleData> Flows
	{
		get
		{
			if (_FlowsInited)
			{
				return _FlowsCache;
			}
			_FlowsInited = true;
			int flowsLength = Instance.FlowsLength;
			_FlowsCache = new List<IConditionBubbleData>(flowsLength);
			for (int i = 0; i < flowsLength; i++)
			{
				_FlowsCache.Add(IConditionBubbleData.Create(Instance.Flows(i)));
			}
			return _FlowsCache;
		}
	}

	public virtual int? TimberId
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.TimberId;
		}
	}

	public virtual float? Scale
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.Scale;
		}
	}

	public virtual bool? IsAudioOccludedByScene
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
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
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.IsPlayMouthAnim;
		}
	}

	public static BubbleComponent Create(IBubbleComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BubbleComponent
		{
			Instance = instance.Value
		};
	}
}
