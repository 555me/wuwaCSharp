using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class NoRenderPortalComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.NoRenderPortalComponent? FbInstance;

	protected new NoRenderPortalComponent_SetValue? PocoInterface;

	private IStaticNoRenderPortal _ConfigCache;

	private bool _ConfigInited;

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

	public virtual IStaticNoRenderPortal Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			if (FbInstance != null)
			{
				_ConfigCache = IStaticNoRenderPortal.Create(FbInstance.Config);
			}
			else
			{
				_ConfigCache = PocoInterface?.Config;
			}
			return _ConfigCache;
		}
		set
		{
			GetOrCreatePoco().Config = value;
			_ConfigInited = false;
		}
	}

	private NoRenderPortalComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("NoRenderPortalComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new NoRenderPortalComponent_SetValue());
	}

	public static NoRenderPortalComponent Create(Aki.TDConfigMgr.Component.Fb.NoRenderPortalComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new NoRenderPortalComponent
		{
			FbInstance = instance
		};
	}

	public static NoRenderPortalComponent CreateFromSetValue(NoRenderPortalComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new NoRenderPortalComponent
		{
			PocoInterface = value
		};
	}

	public new NoRenderPortalComponent_SetValue ToSetValue()
	{
		return new NoRenderPortalComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Config = Config
		};
	}
}
