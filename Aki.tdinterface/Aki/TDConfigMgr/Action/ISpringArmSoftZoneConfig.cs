using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISpringArmSoftZoneConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISpringArmSoftZoneConfig? FbInstance;

	protected ISpringArmSoftZoneConfig_SetValue? PocoInterface;

	private ISingleAxisSpringArmSoftZoneConfig _LeftRightConfigCache;

	private bool _LeftRightConfigInited;

	private ISingleAxisSpringArmSoftZoneConfig _ForwardBackConfigCache;

	private bool _ForwardBackConfigInited;

	private ISingleAxisSpringArmSoftZoneConfig _UpDownConfigCache;

	private bool _UpDownConfigInited;

	public virtual ISingleAxisSpringArmSoftZoneConfig? LeftRightConfig
	{
		get
		{
			if (_LeftRightConfigInited)
			{
				return _LeftRightConfigCache;
			}
			_LeftRightConfigInited = true;
			if (FbInstance != null)
			{
				_LeftRightConfigCache = ISingleAxisSpringArmSoftZoneConfig.Create(FbInstance.LeftRightConfig);
			}
			else
			{
				_LeftRightConfigCache = PocoInterface?.LeftRightConfig;
			}
			return _LeftRightConfigCache;
		}
		set
		{
			GetOrCreatePoco().LeftRightConfig = value;
			_LeftRightConfigInited = false;
		}
	}

	public virtual ISingleAxisSpringArmSoftZoneConfig? ForwardBackConfig
	{
		get
		{
			if (_ForwardBackConfigInited)
			{
				return _ForwardBackConfigCache;
			}
			_ForwardBackConfigInited = true;
			if (FbInstance != null)
			{
				_ForwardBackConfigCache = ISingleAxisSpringArmSoftZoneConfig.Create(FbInstance.ForwardBackConfig);
			}
			else
			{
				_ForwardBackConfigCache = PocoInterface?.ForwardBackConfig;
			}
			return _ForwardBackConfigCache;
		}
		set
		{
			GetOrCreatePoco().ForwardBackConfig = value;
			_ForwardBackConfigInited = false;
		}
	}

	public virtual ISingleAxisSpringArmSoftZoneConfig? UpDownConfig
	{
		get
		{
			if (_UpDownConfigInited)
			{
				return _UpDownConfigCache;
			}
			_UpDownConfigInited = true;
			if (FbInstance != null)
			{
				_UpDownConfigCache = ISingleAxisSpringArmSoftZoneConfig.Create(FbInstance.UpDownConfig);
			}
			else
			{
				_UpDownConfigCache = PocoInterface?.UpDownConfig;
			}
			return _UpDownConfigCache;
		}
		set
		{
			GetOrCreatePoco().UpDownConfig = value;
			_UpDownConfigInited = false;
		}
	}

	private ISpringArmSoftZoneConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpringArmSoftZoneConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpringArmSoftZoneConfig_SetValue());
	}

	public static ISpringArmSoftZoneConfig Create(Aki.TDConfigMgr.Action.Fb.ISpringArmSoftZoneConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpringArmSoftZoneConfig
		{
			FbInstance = instance
		};
	}

	public static ISpringArmSoftZoneConfig CreateFromSetValue(ISpringArmSoftZoneConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpringArmSoftZoneConfig
		{
			PocoInterface = value
		};
	}

	public ISpringArmSoftZoneConfig_SetValue ToSetValue()
	{
		return new ISpringArmSoftZoneConfig_SetValue
		{
			LeftRightConfig = LeftRightConfig,
			ForwardBackConfig = ForwardBackConfig,
			UpDownConfig = UpDownConfig
		};
	}
}
