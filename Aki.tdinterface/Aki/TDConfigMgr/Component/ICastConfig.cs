using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICastConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ICastConfig? FbInstance;

	protected ICastConfig_SetValue? PocoInterface;

	public virtual int CastAngularVelocity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CastAngularVelocity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CastAngularVelocity;
		}
		set
		{
			GetOrCreatePoco().CastAngularVelocity = value;
		}
	}

	public virtual string CastCameraShake
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CastCameraShake;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CastCameraShake;
		}
		set
		{
			GetOrCreatePoco().CastCameraShake = value;
		}
	}

	public virtual int CastVelocity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CastVelocity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CastVelocity;
		}
		set
		{
			GetOrCreatePoco().CastVelocity = value;
		}
	}

	private ICastConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICastConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICastConfig_SetValue());
	}

	public static ICastConfig Create(Aki.TDConfigMgr.Component.Fb.ICastConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICastConfig
		{
			FbInstance = instance
		};
	}

	public static ICastConfig CreateFromSetValue(ICastConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICastConfig
		{
			PocoInterface = value
		};
	}

	public ICastConfig_SetValue ToSetValue()
	{
		return new ICastConfig_SetValue
		{
			CastAngularVelocity = CastAngularVelocity,
			CastCameraShake = CastCameraShake,
			CastVelocity = CastVelocity
		};
	}
}
