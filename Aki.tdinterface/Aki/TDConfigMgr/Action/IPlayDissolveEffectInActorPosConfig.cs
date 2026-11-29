using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayDissolveEffectInActorPosConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPlayDissolveEffectInActorPosConfig? FbInstance;

	protected IPlayDissolveEffectInActorPosConfig_SetValue? PocoInterface;

	public virtual EAspectRatio AspectRatio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AspectRatio;
			}
			if (PocoInterface == null)
			{
				return EAspectRatio.Ratio16x9;
			}
			return PocoInterface.AspectRatio;
		}
		set
		{
			GetOrCreatePoco().AspectRatio = value;
		}
	}

	private IPlayDissolveEffectInActorPosConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayDissolveEffectInActorPosConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayDissolveEffectInActorPosConfig_SetValue());
	}

	public static IPlayDissolveEffectInActorPosConfig Create(Aki.TDConfigMgr.Action.Fb.IPlayDissolveEffectInActorPosConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayDissolveEffectInActorPosConfig
		{
			FbInstance = instance
		};
	}

	public static IPlayDissolveEffectInActorPosConfig CreateFromSetValue(IPlayDissolveEffectInActorPosConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayDissolveEffectInActorPosConfig
		{
			PocoInterface = value
		};
	}

	public IPlayDissolveEffectInActorPosConfig_SetValue ToSetValue()
	{
		return new IPlayDissolveEffectInActorPosConfig_SetValue
		{
			AspectRatio = AspectRatio
		};
	}
}
