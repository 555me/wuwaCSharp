using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITuningStandBubbleConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ITuningStandBubbleConfig? FbInstance;

	protected ITuningStandBubbleConfig_SetValue? PocoInterface;

	private PlayFlow _FlowCache;

	private bool _FlowInited;

	public virtual ETuningStandBubbleTriggerType TriggerType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerType;
			}
			if (PocoInterface == null)
			{
				return ETuningStandBubbleTriggerType.Enter;
			}
			return PocoInterface.TriggerType;
		}
		set
		{
			GetOrCreatePoco().TriggerType = value;
		}
	}

	public virtual PlayFlow Flow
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
				_FlowCache = PlayFlow.Create(FbInstance.Flow);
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

	private ITuningStandBubbleConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITuningStandBubbleConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITuningStandBubbleConfig_SetValue());
	}

	public static ITuningStandBubbleConfig Create(Aki.TDConfigMgr.Action.Fb.ITuningStandBubbleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITuningStandBubbleConfig
		{
			FbInstance = instance
		};
	}

	public static ITuningStandBubbleConfig CreateFromSetValue(ITuningStandBubbleConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITuningStandBubbleConfig
		{
			PocoInterface = value
		};
	}

	public ITuningStandBubbleConfig_SetValue ToSetValue()
	{
		return new ITuningStandBubbleConfig_SetValue
		{
			TriggerType = TriggerType,
			Flow = Flow
		};
	}
}
