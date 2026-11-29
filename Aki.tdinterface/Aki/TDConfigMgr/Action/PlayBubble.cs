using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayBubble : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayBubble? FbInstance;

	protected PlayBubble_SetValue? PocoInterface;

	private IBubbleIndex _FlowCache;

	private bool _FlowInited;

	private IBubbleRangeCylinderConfig _TriggerCylinderConfigCache;

	private bool _TriggerCylinderConfigInited;

	public virtual int? EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			return PocoInterface?.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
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

	private PlayBubble_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayBubble 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayBubble_SetValue());
	}

	public static PlayBubble Create(Aki.TDConfigMgr.Action.Fb.PlayBubble? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayBubble
		{
			FbInstance = instance
		};
	}

	public static PlayBubble CreateFromSetValue(PlayBubble_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayBubble
		{
			PocoInterface = value
		};
	}

	public PlayBubble_SetValue ToSetValue()
	{
		return new PlayBubble_SetValue
		{
			EntityId = EntityId,
			Flow = Flow,
			IsRangeFollowEntity = IsRangeFollowEntity,
			IsAudioOccludedByScene = IsAudioOccludedByScene,
			TriggerCylinderConfig = TriggerCylinderConfig,
			IsPlayMouthAnim = IsPlayMouthAnim
		};
	}
}
