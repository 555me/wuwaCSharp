using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class WuWaGoComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.WuWaGoComponent? FbInstance;

	protected new WuWaGoComponent_SetValue? PocoInterface;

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

	public virtual IWuWaGoEntityBase WuWaGoEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WuWaGoEntity;
			}
			return PocoInterface?.WuWaGoEntity;
		}
		set
		{
			GetOrCreatePoco().WuWaGoEntity = value;
		}
	}

	public virtual List<int>? OpenAddClientTags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OpenAddClientTags;
			}
			return PocoInterface?.OpenAddClientTags;
		}
		set
		{
			GetOrCreatePoco().OpenAddClientTags = value;
		}
	}

	private WuWaGoComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("WuWaGoComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new WuWaGoComponent_SetValue());
	}

	public static WuWaGoComponent Create(Aki.TDConfigMgr.Component.Fb.WuWaGoComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new WuWaGoComponent
		{
			FbInstance = instance
		};
	}

	public static WuWaGoComponent CreateFromSetValue(WuWaGoComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new WuWaGoComponent
		{
			PocoInterface = value
		};
	}

	public new WuWaGoComponent_SetValue ToSetValue()
	{
		return new WuWaGoComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			WuWaGoEntity = WuWaGoEntity,
			OpenAddClientTags = OpenAddClientTags
		};
	}
}
