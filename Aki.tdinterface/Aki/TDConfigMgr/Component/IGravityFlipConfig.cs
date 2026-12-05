using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGravityFlipConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IGravityFlipConfig? FbInstance;

	protected IGravityFlipConfig_SetValue? PocoInterface;

	public virtual EGravityFlipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EGravityFlipType)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int LocationEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LocationEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LocationEntityId;
		}
		set
		{
			GetOrCreatePoco().LocationEntityId = value;
		}
	}

	private IGravityFlipConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGravityFlipConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGravityFlipConfig_SetValue());
	}

	public static IGravityFlipConfig Create(Aki.TDConfigMgr.Component.Fb.IGravityFlipConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGravityFlipConfig
		{
			FbInstance = instance
		};
	}

	public static IGravityFlipConfig CreateFromSetValue(IGravityFlipConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGravityFlipConfig
		{
			PocoInterface = value
		};
	}

	public IGravityFlipConfig_SetValue ToSetValue()
	{
		return new IGravityFlipConfig_SetValue
		{
			Type = Type,
			LocationEntityId = LocationEntityId
		};
	}
}
