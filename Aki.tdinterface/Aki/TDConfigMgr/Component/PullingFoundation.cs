using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class PullingFoundation : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.PullingFoundation? FbInstance;

	protected new PullingFoundation_SetValue? PocoInterface;

	private IPullingCategoryMatchingFoundation _ConfigCache;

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

	public virtual IPullingCategoryMatchingFoundation Config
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
				_ConfigCache = IPullingCategoryMatchingFoundation.Create(FbInstance.Config);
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

	private PullingFoundation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PullingFoundation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PullingFoundation_SetValue());
	}

	public static PullingFoundation Create(Aki.TDConfigMgr.Component.Fb.PullingFoundation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PullingFoundation
		{
			FbInstance = instance
		};
	}

	public static PullingFoundation CreateFromSetValue(PullingFoundation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PullingFoundation
		{
			PocoInterface = value
		};
	}

	public new PullingFoundation_SetValue ToSetValue()
	{
		return new PullingFoundation_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Config = Config
		};
	}
}
