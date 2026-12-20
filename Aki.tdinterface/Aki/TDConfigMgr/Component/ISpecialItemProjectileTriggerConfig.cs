using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpecialItemProjectileTriggerConfig : ITeleCtrlTriggerConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.ISpecialItemProjectileTriggerConfig? FbInstance;

	protected new ISpecialItemProjectileTriggerConfig_SetValue? PocoInterface;

	private INotMatchedDestroyConfig _NotMatchedDestroyConfigCache;

	private bool _NotMatchedDestroyConfigInited;

	public override ETeleCtrlTriggerType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleCtrlTriggerType.MechascoutJavelin;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ESpecialItemProjectileType ProjectileType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProjectileType;
			}
			if (PocoInterface == null)
			{
				return ESpecialItemProjectileType.Mascot;
			}
			return PocoInterface.ProjectileType;
		}
		set
		{
			GetOrCreatePoco().ProjectileType = value;
		}
	}

	public virtual INotMatchedDestroyConfig? NotMatchedDestroyConfig
	{
		get
		{
			if (_NotMatchedDestroyConfigInited)
			{
				return _NotMatchedDestroyConfigCache;
			}
			_NotMatchedDestroyConfigInited = true;
			if (FbInstance != null)
			{
				_NotMatchedDestroyConfigCache = INotMatchedDestroyConfig.Create(FbInstance.NotMatchedDestroyConfig);
			}
			else
			{
				_NotMatchedDestroyConfigCache = PocoInterface?.NotMatchedDestroyConfig;
			}
			return _NotMatchedDestroyConfigCache;
		}
		set
		{
			GetOrCreatePoco().NotMatchedDestroyConfig = value;
			_NotMatchedDestroyConfigInited = false;
		}
	}

	private ISpecialItemProjectileTriggerConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISpecialItemProjectileTriggerConfig_SetValue());
	}

	public static ISpecialItemProjectileTriggerConfig Create(Aki.TDConfigMgr.Component.Fb.ISpecialItemProjectileTriggerConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpecialItemProjectileTriggerConfig
		{
			FbInstance = instance
		};
	}

	public static ISpecialItemProjectileTriggerConfig CreateFromSetValue(ISpecialItemProjectileTriggerConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpecialItemProjectileTriggerConfig
		{
			PocoInterface = value
		};
	}

	public new ISpecialItemProjectileTriggerConfig_SetValue ToSetValue()
	{
		return new ISpecialItemProjectileTriggerConfig_SetValue
		{
			Type = Type,
			ProjectileType = ProjectileType,
			NotMatchedDestroyConfig = NotMatchedDestroyConfig
		};
	}
}
