using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveInteractDanmakuListenerGroup
{
	protected Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuListenerGroup? FbInstance;

	protected ILiveInteractDanmakuListenerGroup_SetValue? PocoInterface;

	public virtual ILiveInteractDanmakuTrigger Trigger
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Trigger;
			}
			return PocoInterface?.Trigger;
		}
		set
		{
			GetOrCreatePoco().Trigger = value;
		}
	}

	public virtual int DanmakuPoolId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DanmakuPoolId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DanmakuPoolId;
		}
		set
		{
			GetOrCreatePoco().DanmakuPoolId = value;
		}
	}

	public virtual int TriggerCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TriggerCount;
		}
		set
		{
			GetOrCreatePoco().TriggerCount = value;
		}
	}

	public virtual int MaxTriggerCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxTriggerCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxTriggerCount;
		}
		set
		{
			GetOrCreatePoco().MaxTriggerCount = value;
		}
	}

	private ILiveInteractDanmakuListenerGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveInteractDanmakuListenerGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveInteractDanmakuListenerGroup_SetValue());
	}

	public static ILiveInteractDanmakuListenerGroup Create(Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuListenerGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveInteractDanmakuListenerGroup
		{
			FbInstance = instance
		};
	}

	public static ILiveInteractDanmakuListenerGroup CreateFromSetValue(ILiveInteractDanmakuListenerGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveInteractDanmakuListenerGroup
		{
			PocoInterface = value
		};
	}

	public ILiveInteractDanmakuListenerGroup_SetValue ToSetValue()
	{
		return new ILiveInteractDanmakuListenerGroup_SetValue
		{
			Trigger = Trigger,
			DanmakuPoolId = DanmakuPoolId,
			TriggerCount = TriggerCount,
			MaxTriggerCount = MaxTriggerCount
		};
	}
}
