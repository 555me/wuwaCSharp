using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class BubbleComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.BubbleComponent? FbInstance;

	protected new BubbleComponent_SetValue? PocoInterface;

	private List<IConditionBubbleData> _FlowsCache;

	private bool _FlowsInited;

	private IBubbleRangeCylinderConfig _TriggerCylinderConfigCache;

	private bool _TriggerCylinderConfigInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual List<int> NpcIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NpcIds;
			}
			return PocoInterface?.NpcIds;
		}
		set
		{
			GetOrCreatePoco().NpcIds = value;
		}
	}

	public virtual float EnterRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnterRange;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.EnterRange;
		}
		set
		{
			GetOrCreatePoco().EnterRange = value;
		}
	}

	public virtual float LeaveRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeaveRange;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.LeaveRange;
		}
		set
		{
			GetOrCreatePoco().LeaveRange = value;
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

	public virtual List<IConditionBubbleData> Flows
	{
		get
		{
			if (_FlowsInited)
			{
				return _FlowsCache;
			}
			_FlowsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IConditionBubbleData> flows = FbInstance.Flows;
				if (flows != null)
				{
					_FlowsCache = new List<IConditionBubbleData>(flows.Count);
					for (int i = 0; i < flows.Count; i++)
					{
						_FlowsCache.Add(IConditionBubbleData.Create(flows[i]));
					}
				}
			}
			else
			{
				_FlowsCache = PocoInterface?.Flows;
			}
			return _FlowsCache;
		}
		set
		{
			GetOrCreatePoco().Flows = value;
			_FlowsInited = false;
		}
	}

	public virtual int? TimberId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimberId;
			}
			return PocoInterface?.TimberId;
		}
		set
		{
			GetOrCreatePoco().TimberId = value;
		}
	}

	public virtual float? Scale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Scale;
			}
			return PocoInterface?.Scale;
		}
		set
		{
			GetOrCreatePoco().Scale = value;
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

	private BubbleComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("BubbleComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new BubbleComponent_SetValue());
	}

	public static BubbleComponent Create(Aki.TDConfigMgr.Component.Fb.BubbleComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BubbleComponent
		{
			FbInstance = instance
		};
	}

	public static BubbleComponent CreateFromSetValue(BubbleComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new BubbleComponent
		{
			PocoInterface = value
		};
	}

	public new BubbleComponent_SetValue ToSetValue()
	{
		return new BubbleComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			NpcIds = NpcIds,
			EnterRange = EnterRange,
			LeaveRange = LeaveRange,
			IsRangeFollowEntity = IsRangeFollowEntity,
			Flows = Flows,
			TimberId = TimberId,
			Scale = Scale,
			IsAudioOccludedByScene = IsAudioOccludedByScene,
			TriggerCylinderConfig = TriggerCylinderConfig,
			IsPlayMouthAnim = IsPlayMouthAnim
		};
	}
}
