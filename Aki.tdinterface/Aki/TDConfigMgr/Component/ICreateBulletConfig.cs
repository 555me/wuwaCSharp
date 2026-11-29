using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICreateBulletConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ICreateBulletConfig? FbInstance;

	protected ICreateBulletConfig_SetValue? PocoInterface;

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

	public virtual float Delay
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Delay;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Delay;
		}
		set
		{
			GetOrCreatePoco().Delay = value;
		}
	}

	private ICreateBulletConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICreateBulletConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICreateBulletConfig_SetValue());
	}

	public static ICreateBulletConfig Create(Aki.TDConfigMgr.Component.Fb.ICreateBulletConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICreateBulletConfig
		{
			FbInstance = instance
		};
	}

	public static ICreateBulletConfig CreateFromSetValue(ICreateBulletConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICreateBulletConfig
		{
			PocoInterface = value
		};
	}

	public ICreateBulletConfig_SetValue ToSetValue()
	{
		return new ICreateBulletConfig_SetValue
		{
			BulletId = BulletId,
			Delay = Delay
		};
	}
}
