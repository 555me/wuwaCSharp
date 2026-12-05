using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorInitialEffect
{
	protected Aki.TDConfigMgr.Action.Fb.IActorInitialEffect? FbInstance;

	protected IActorInitialEffect_SetValue? PocoInterface;

	public virtual List<int> EffectIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectIds;
			}
			return PocoInterface?.EffectIds;
		}
		set
		{
			GetOrCreatePoco().EffectIds = value;
		}
	}

	public virtual List<int>? EffectIdsMaleVariant
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectIdsMaleVariant;
			}
			return PocoInterface?.EffectIdsMaleVariant;
		}
		set
		{
			GetOrCreatePoco().EffectIdsMaleVariant = value;
		}
	}

	private IActorInitialEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorInitialEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorInitialEffect_SetValue());
	}

	public static IActorInitialEffect Create(Aki.TDConfigMgr.Action.Fb.IActorInitialEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorInitialEffect
		{
			FbInstance = instance
		};
	}

	public static IActorInitialEffect CreateFromSetValue(IActorInitialEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorInitialEffect
		{
			PocoInterface = value
		};
	}

	public IActorInitialEffect_SetValue ToSetValue()
	{
		return new IActorInitialEffect_SetValue
		{
			EffectIds = EffectIds,
			EffectIdsMaleVariant = EffectIdsMaleVariant
		};
	}
}
