using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IItemInspectFinishEffect
{
	protected Aki.TDConfigMgr.Action.Fb.IItemInspectFinishEffect? FbInstance;

	protected IItemInspectFinishEffect_SetValue? PocoInterface;

	public virtual List<IInteractEffect> EffectList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectList;
			}
			return PocoInterface?.EffectList;
		}
		set
		{
			GetOrCreatePoco().EffectList = value;
		}
	}

	public virtual float? ProtectTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProtectTime;
			}
			return PocoInterface?.ProtectTime;
		}
		set
		{
			GetOrCreatePoco().ProtectTime = value;
		}
	}

	private IItemInspectFinishEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IItemInspectFinishEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IItemInspectFinishEffect_SetValue());
	}

	public static IItemInspectFinishEffect Create(Aki.TDConfigMgr.Action.Fb.IItemInspectFinishEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IItemInspectFinishEffect
		{
			FbInstance = instance
		};
	}

	public static IItemInspectFinishEffect CreateFromSetValue(IItemInspectFinishEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IItemInspectFinishEffect
		{
			PocoInterface = value
		};
	}

	public IItemInspectFinishEffect_SetValue ToSetValue()
	{
		return new IItemInspectFinishEffect_SetValue
		{
			EffectList = EffectList,
			ProtectTime = ProtectTime
		};
	}
}
