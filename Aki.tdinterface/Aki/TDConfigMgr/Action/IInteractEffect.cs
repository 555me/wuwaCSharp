using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractEffect
{
	protected Aki.TDConfigMgr.Action.Fb.IInteractEffect? FbInstance;

	protected IInteractEffect_SetValue? PocoInterface;

	public virtual EInteractEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractEffectType.ModifyTipText;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	private IInteractEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractEffect_SetValue());
	}

	public static IInteractEffect Create(Aki.TDConfigMgr.Action.Fb.IInteractEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractEffect
		{
			FbInstance = instance
		};
	}

	public static IInteractEffect CreateFromSetValue(IInteractEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractEffect
		{
			PocoInterface = value
		};
	}

	public IInteractEffect_SetValue ToSetValue()
	{
		return new IInteractEffect_SetValue
		{
			Type = Type,
			DelayTime = DelayTime
		};
	}
}
