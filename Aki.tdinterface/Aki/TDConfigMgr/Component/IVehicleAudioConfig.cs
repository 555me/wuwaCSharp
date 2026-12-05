using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IVehicleAudioConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IVehicleAudioConfig? FbInstance;

	protected IVehicleAudioConfig_SetValue? PocoInterface;

	public virtual float MinVehicleSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinVehicleSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinVehicleSpeed;
		}
		set
		{
			GetOrCreatePoco().MinVehicleSpeed = value;
		}
	}

	public virtual float MaxVehicleSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxVehicleSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxVehicleSpeed;
		}
		set
		{
			GetOrCreatePoco().MaxVehicleSpeed = value;
		}
	}

	public virtual string AudioEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AudioEvent;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AudioEvent;
		}
		set
		{
			GetOrCreatePoco().AudioEvent = value;
		}
	}

	private IVehicleAudioConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleAudioConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleAudioConfig_SetValue());
	}

	public static IVehicleAudioConfig Create(Aki.TDConfigMgr.Component.Fb.IVehicleAudioConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleAudioConfig
		{
			FbInstance = instance
		};
	}

	public static IVehicleAudioConfig CreateFromSetValue(IVehicleAudioConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleAudioConfig
		{
			PocoInterface = value
		};
	}

	public IVehicleAudioConfig_SetValue ToSetValue()
	{
		return new IVehicleAudioConfig_SetValue
		{
			MinVehicleSpeed = MinVehicleSpeed,
			MaxVehicleSpeed = MaxVehicleSpeed,
			AudioEvent = AudioEvent
		};
	}
}
