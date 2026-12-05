using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SpringComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SpringComponent? FbInstance;

	protected new SpringComponent_SetValue? PocoInterface;

	private ISettingSpringDir _SettingDirCache;

	private bool _SettingDirInited;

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

	public virtual bool IsNormalSpring
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsNormalSpring;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsNormalSpring;
		}
		set
		{
			GetOrCreatePoco().IsNormalSpring = value;
		}
	}

	public virtual bool IsHitNormalSpring
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsHitNormalSpring;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsHitNormalSpring;
		}
		set
		{
			GetOrCreatePoco().IsHitNormalSpring = value;
		}
	}

	public virtual ISettingSpringDir SettingDir
	{
		get
		{
			if (_SettingDirInited)
			{
				return _SettingDirCache;
			}
			_SettingDirInited = true;
			if (FbInstance != null)
			{
				_SettingDirCache = ISettingSpringDir.Create(FbInstance.SettingDir);
			}
			else
			{
				_SettingDirCache = PocoInterface?.SettingDir;
			}
			return _SettingDirCache;
		}
		set
		{
			GetOrCreatePoco().SettingDir = value;
			_SettingDirInited = false;
		}
	}

	public virtual int SpringPow
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpringPow;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SpringPow;
		}
		set
		{
			GetOrCreatePoco().SpringPow = value;
		}
	}

	private SpringComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SpringComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SpringComponent_SetValue());
	}

	public static SpringComponent Create(Aki.TDConfigMgr.Component.Fb.SpringComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SpringComponent
		{
			FbInstance = instance
		};
	}

	public static SpringComponent CreateFromSetValue(SpringComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SpringComponent
		{
			PocoInterface = value
		};
	}

	public new SpringComponent_SetValue ToSetValue()
	{
		return new SpringComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			IsNormalSpring = IsNormalSpring,
			IsHitNormalSpring = IsHitNormalSpring,
			SettingDir = SettingDir,
			SpringPow = SpringPow
		};
	}
}
