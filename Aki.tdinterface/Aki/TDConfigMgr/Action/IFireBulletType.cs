using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFireBulletType
{
	protected Aki.TDConfigMgr.Action.Fb.IFireBulletType? FbInstance;

	protected IFireBulletType_SetValue? PocoInterface;

	public virtual EFireBulletType Type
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

	private IFireBulletType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFireBulletType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFireBulletType_SetValue());
	}

	public static IFireBulletType Create(Aki.TDConfigMgr.Action.Fb.IFireBulletType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFireBulletType
		{
			FbInstance = instance
		};
	}

	public static IFireBulletType CreateFromSetValue(IFireBulletType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFireBulletType
		{
			PocoInterface = value
		};
	}

	public IFireBulletType_SetValue ToSetValue()
	{
		return new IFireBulletType_SetValue
		{
			Type = Type
		};
	}
}
