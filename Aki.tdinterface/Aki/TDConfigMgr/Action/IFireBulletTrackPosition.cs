using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFireBulletTrackPosition : IFireBulletType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFireBulletTrackPosition? FbInstance;

	protected new IFireBulletTrackPosition_SetValue? PocoInterface;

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

	public virtual int PositionEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PositionEntityId;
		}
		set
		{
			GetOrCreatePoco().PositionEntityId = value;
		}
	}

	private IFireBulletTrackPosition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFireBulletTrackPosition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFireBulletTrackPosition_SetValue());
	}

	public static IFireBulletTrackPosition Create(Aki.TDConfigMgr.Action.Fb.IFireBulletTrackPosition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFireBulletTrackPosition
		{
			FbInstance = instance
		};
	}

	public static IFireBulletTrackPosition CreateFromSetValue(IFireBulletTrackPosition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFireBulletTrackPosition
		{
			PocoInterface = value
		};
	}

	public new IFireBulletTrackPosition_SetValue ToSetValue()
	{
		return new IFireBulletTrackPosition_SetValue
		{
			Type = Type,
			BulletId = BulletId,
			Launcher = Launcher,
			PositionEntityId = PositionEntityId
		};
	}
}
