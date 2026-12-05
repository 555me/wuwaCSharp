using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITrafficBulletLogic : ICustomBulletLogic
{
	protected new Aki.TDConfigMgr.Component.Fb.ITrafficBulletLogic? FbInstance;

	protected new ITrafficBulletLogic_SetValue? PocoInterface;

	public override ECustomBulletLogic Type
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

	public virtual float MinSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinSpeed;
		}
		set
		{
			GetOrCreatePoco().MinSpeed = value;
		}
	}

	private ITrafficBulletLogic_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrafficBulletLogic 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrafficBulletLogic_SetValue());
	}

	public static ITrafficBulletLogic Create(Aki.TDConfigMgr.Component.Fb.ITrafficBulletLogic? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrafficBulletLogic
		{
			FbInstance = instance
		};
	}

	public static ITrafficBulletLogic CreateFromSetValue(ITrafficBulletLogic_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrafficBulletLogic
		{
			PocoInterface = value
		};
	}

	public new ITrafficBulletLogic_SetValue ToSetValue()
	{
		return new ITrafficBulletLogic_SetValue
		{
			Type = Type,
			MinSpeed = MinSpeed
		};
	}
}
