using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBatchBulletCaster
{
	protected Aki.TDConfigMgr.Component.Fb.IBatchBulletCaster? FbInstance;

	protected IBatchBulletCaster_SetValue? PocoInterface;

	public virtual int BulletIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BulletIndex;
		}
		set
		{
			GetOrCreatePoco().BulletIndex = value;
		}
	}

	public virtual long BulletType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletType;
			}
			if (PocoInterface == null)
			{
				return 0L;
			}
			return PocoInterface.BulletType;
		}
		set
		{
			GetOrCreatePoco().BulletType = value;
		}
	}

	public virtual int? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	public virtual int FlyTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlyTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FlyTime;
		}
		set
		{
			GetOrCreatePoco().FlyTime = value;
		}
	}

	public virtual int FlyDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlyDistance;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FlyDistance;
		}
		set
		{
			GetOrCreatePoco().FlyDistance = value;
		}
	}

	public virtual int WarningTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WarningTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WarningTime;
		}
		set
		{
			GetOrCreatePoco().WarningTime = value;
		}
	}

	public virtual int WarningWidth
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WarningWidth;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WarningWidth;
		}
		set
		{
			GetOrCreatePoco().WarningWidth = value;
		}
	}

	private IBatchBulletCaster_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBatchBulletCaster 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBatchBulletCaster_SetValue());
	}

	public static IBatchBulletCaster Create(Aki.TDConfigMgr.Component.Fb.IBatchBulletCaster? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBatchBulletCaster
		{
			FbInstance = instance
		};
	}

	public static IBatchBulletCaster CreateFromSetValue(IBatchBulletCaster_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBatchBulletCaster
		{
			PocoInterface = value
		};
	}

	public IBatchBulletCaster_SetValue ToSetValue()
	{
		return new IBatchBulletCaster_SetValue
		{
			BulletIndex = BulletIndex,
			BulletType = BulletType,
			DelayTime = DelayTime,
			FlyTime = FlyTime,
			FlyDistance = FlyDistance,
			WarningTime = WarningTime,
			WarningWidth = WarningWidth
		};
	}
}
