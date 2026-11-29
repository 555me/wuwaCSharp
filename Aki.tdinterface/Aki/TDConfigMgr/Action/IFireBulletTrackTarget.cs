using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFireBulletTrackTarget : IFireBulletType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFireBulletTrackTarget? FbInstance;

	protected new IFireBulletTrackTarget_SetValue? PocoInterface;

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

	public virtual ITargetEntityType Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public virtual bool? WaitDestroy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WaitDestroy;
			}
			return PocoInterface?.WaitDestroy;
		}
		set
		{
			GetOrCreatePoco().WaitDestroy = value;
		}
	}

	private IFireBulletTrackTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFireBulletTrackTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFireBulletTrackTarget_SetValue());
	}

	public static IFireBulletTrackTarget Create(Aki.TDConfigMgr.Action.Fb.IFireBulletTrackTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFireBulletTrackTarget
		{
			FbInstance = instance
		};
	}

	public static IFireBulletTrackTarget CreateFromSetValue(IFireBulletTrackTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFireBulletTrackTarget
		{
			PocoInterface = value
		};
	}

	public new IFireBulletTrackTarget_SetValue ToSetValue()
	{
		return new IFireBulletTrackTarget_SetValue
		{
			Type = Type,
			BulletId = BulletId,
			Launcher = Launcher,
			Target = Target,
			WaitDestroy = WaitDestroy
		};
	}
}
