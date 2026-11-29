using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveInteractDanmakuTrigger
{
	protected Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuTrigger? FbInstance;

	protected ILiveInteractDanmakuTrigger_SetValue? PocoInterface;

	public virtual ELiveInteractDanmakuTriggerType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveInteractDanmakuTriggerType.SkillGenre;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILiveInteractDanmakuTrigger_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveInteractDanmakuTrigger 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveInteractDanmakuTrigger_SetValue());
	}

	public static ILiveInteractDanmakuTrigger Create(Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuTrigger? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveInteractDanmakuTrigger
		{
			FbInstance = instance
		};
	}

	public static ILiveInteractDanmakuTrigger CreateFromSetValue(ILiveInteractDanmakuTrigger_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveInteractDanmakuTrigger
		{
			PocoInterface = value
		};
	}

	public ILiveInteractDanmakuTrigger_SetValue ToSetValue()
	{
		return new ILiveInteractDanmakuTrigger_SetValue
		{
			Type = Type
		};
	}
}
