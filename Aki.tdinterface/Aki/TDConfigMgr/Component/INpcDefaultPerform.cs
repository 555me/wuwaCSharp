using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcDefaultPerform
{
	protected Aki.TDConfigMgr.Component.Fb.INpcDefaultPerform? FbInstance;

	protected INpcDefaultPerform_SetValue? PocoInterface;

	public virtual List<int>? BuffEffectIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BuffEffectIds;
			}
			return PocoInterface?.BuffEffectIds;
		}
		set
		{
			GetOrCreatePoco().BuffEffectIds = value;
		}
	}

	private INpcDefaultPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcDefaultPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcDefaultPerform_SetValue());
	}

	public static INpcDefaultPerform Create(Aki.TDConfigMgr.Component.Fb.INpcDefaultPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcDefaultPerform
		{
			FbInstance = instance
		};
	}

	public static INpcDefaultPerform CreateFromSetValue(INpcDefaultPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcDefaultPerform
		{
			PocoInterface = value
		};
	}

	public INpcDefaultPerform_SetValue ToSetValue()
	{
		return new INpcDefaultPerform_SetValue
		{
			BuffEffectIds = BuffEffectIds
		};
	}
}
