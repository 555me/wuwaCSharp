using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFireBulletForwardFront : IFireBulletType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFireBulletForwardFront? FbInstance;

	protected new IFireBulletForwardFront_SetValue? PocoInterface;

	public override EFireBulletType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFireBulletType.TrackTarget;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual long BulletId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletId;
			}
			if (PocoInterface == null)
			{
				return 0L;
			}
			return PocoInterface.BulletId;
		}
		set
		{
			GetOrCreatePoco().BulletId = value;
		}
	}

	public virtual ITargetEntityType Launcher
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Launcher;
			}
			return PocoInterface?.Launcher;
		}
		set
		{
			GetOrCreatePoco().Launcher = value;
		}
	}

	private IFireBulletForwardFront_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFireBulletForwardFront 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFireBulletForwardFront_SetValue());
	}

	public static IFireBulletForwardFront Create(Aki.TDConfigMgr.Action.Fb.IFireBulletForwardFront? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFireBulletForwardFront
		{
			FbInstance = instance
		};
	}

	public static IFireBulletForwardFront CreateFromSetValue(IFireBulletForwardFront_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFireBulletForwardFront
		{
			PocoInterface = value
		};
	}

	public new IFireBulletForwardFront_SetValue ToSetValue()
	{
		return new IFireBulletForwardFront_SetValue
		{
			Type = Type,
			BulletId = BulletId,
			Launcher = Launcher
		};
	}
}
