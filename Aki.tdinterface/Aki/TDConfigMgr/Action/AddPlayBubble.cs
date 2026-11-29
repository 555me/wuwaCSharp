using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AddPlayBubble : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AddPlayBubble? FbInstance;

	protected AddPlayBubble_SetValue? PocoInterface;

	private IBubbleIndex _FlowCache;

	private bool _FlowInited;

	private IBubbleRangeCylinderConfig _TriggerCylinderConfigCache;

	private bool _TriggerCylinderConfigInited;

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	public virtual float? EnterRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnterRadius;
			}
			return PocoInterface?.EnterRadius;
		}
		set
		{
			GetOrCreatePoco().EnterRadius = value;
		}
	}

	public virtual float? LeaveRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeaveRadius;
			}
			return PocoInterface?.LeaveRadius;
		}
		set
		{
			GetOrCreatePoco().LeaveRadius = value;
		}
	}

	public virtual bool? IsRangeFollowEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsRangeFollowEntity;
			}
			return PocoInterface?.IsRangeFollowEntity;
		}
		set
		{
			GetOrCreatePoco().IsRangeFollowEntity = value;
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
			if (FbInstance != null)
			{
				_FlowCache = IBubbleIndex.Create(FbInstance.Flow);
			}
			else
			{
				_FlowCache = PocoInterface?.Flow;
			}
			return _FlowCache;
		}
		set
		{
			GetOrCreatePoco().Flow = value;
			_FlowInited = false;
		}
	}

	public virtual int? WaitTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WaitTime;
			}
			return PocoInterface?.WaitTime;
		}
		set
		{
			GetOrCreatePoco().WaitTime = value;
		}
	}

	public virtual bool? RedDot
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RedDot;
			}
			return PocoInterface?.RedDot;
		}
		set
		{
			GetOrCreatePoco().RedDot = value;
		}
	}

	public virtual bool? IsAudioOccludedByScene
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAudioOccludedByScene;
			}
			return PocoInterface?.IsAudioOccludedByScene;
		}
		set
		{
			GetOrCreatePoco().IsAudioOccludedByScene = value;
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
			if (FbInstance != null)
			{
				_TriggerCylinderConfigCache = IBubbleRangeCylinderConfig.Create(FbInstance.TriggerCylinderConfig);
			}
			else
			{
				_TriggerCylinderConfigCache = PocoInterface?.TriggerCylinderConfig;
			}
			return _TriggerCylinderConfigCache;
		}
		set
		{
			GetOrCreatePoco().TriggerCylinderConfig = value;
			_TriggerCylinderConfigInited = false;
		}
	}

	public virtual bool? IsPlayMouthAnim
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsPlayMouthAnim;
			}
			return PocoInterface?.IsPlayMouthAnim;
		}
		set
		{
			GetOrCreatePoco().IsPlayMouthAnim = value;
		}
	}

	private AddPlayBubble_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AddPlayBubble 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AddPlayBubble_SetValue());
	}

	public static AddPlayBubble Create(Aki.TDConfigMgr.Action.Fb.AddPlayBubble? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AddPlayBubble
		{
			FbInstance = instance
		};
	}

	public static AddPlayBubble CreateFromSetValue(AddPlayBubble_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AddPlayBubble
		{
			PocoInterface = value
		};
	}

	public AddPlayBubble_SetValue ToSetValue()
	{
		return new AddPlayBubble_SetValue
		{
			EntityIds = EntityIds,
			EnterRadius = EnterRadius,
			LeaveRadius = LeaveRadius,
			IsRangeFollowEntity = IsRangeFollowEntity,
			Flow = Flow,
			WaitTime = WaitTime,
			RedDot = RedDot,
			IsAudioOccludedByScene = IsAudioOccludedByScene,
			TriggerCylinderConfig = TriggerCylinderConfig,
			IsPlayMouthAnim = IsPlayMouthAnim
		};
	}
}
