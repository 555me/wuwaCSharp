using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AddPlayBubble : ActionParams
{
	private IAddPlayBubble Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	private IBubbleIndex? _FlowCache;

	private bool _FlowInited;

	private IBubbleRangeCylinderConfig? _TriggerCylinderConfigCache;

	private bool _TriggerCylinderConfigInited;

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public virtual float? EnterRadius
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EnterRadius;
		}
	}

	public virtual float? LeaveRadius
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.LeaveRadius;
		}
	}

	public virtual bool? IsRangeFollowEntity
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsRangeFollowEntity;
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

	public virtual int? WaitTime
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.WaitTime;
		}
	}

	public virtual bool? RedDot
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.RedDot;
		}
	}

	public virtual bool? IsAudioOccludedByScene
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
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
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.IsPlayMouthAnim;
		}
	}

	public static AddPlayBubble Create(IAddPlayBubble? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AddPlayBubble
		{
			Instance = instance.Value
		};
	}
}
