using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class PortalComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.PortalComponent? FbInstance;

	protected new PortalComponent_SetValue? PocoInterface;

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

	public virtual IPortalMode Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private PortalComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PortalComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PortalComponent_SetValue());
	}

	public static PortalComponent Create(Aki.TDConfigMgr.Component.Fb.PortalComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PortalComponent
		{
			FbInstance = instance
		};
	}

	public static PortalComponent CreateFromSetValue(PortalComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PortalComponent
		{
			PocoInterface = value
		};
	}

	public new PortalComponent_SetValue ToSetValue()
	{
		return new PortalComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Config = Config
		};
	}
}
