using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICustomBulletLogic
{
	protected Aki.TDConfigMgr.Component.Fb.ICustomBulletLogic? FbInstance;

	protected ICustomBulletLogic_SetValue? PocoInterface;

	public virtual ECustomBulletLogic Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECustomBulletLogic.TrafficBullet;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICustomBulletLogic_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomBulletLogic 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomBulletLogic_SetValue());
	}

	public static ICustomBulletLogic Create(Aki.TDConfigMgr.Component.Fb.ICustomBulletLogic? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomBulletLogic
		{
			FbInstance = instance
		};
	}

	public static ICustomBulletLogic CreateFromSetValue(ICustomBulletLogic_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomBulletLogic
		{
			PocoInterface = value
		};
	}

	public ICustomBulletLogic_SetValue ToSetValue()
	{
		return new ICustomBulletLogic_SetValue
		{
			Type = Type
		};
	}
}
