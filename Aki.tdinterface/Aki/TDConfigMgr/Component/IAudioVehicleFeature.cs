using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAudioVehicleFeature : IVehicleFeature
{
	protected new Aki.TDConfigMgr.Component.Fb.IAudioVehicleFeature? FbInstance;

	protected new IAudioVehicleFeature_SetValue? PocoInterface;

	private IVehicleAudioConfig _AudioConfigsCache;

	private bool _AudioConfigsInited;

	public override EVehicleFeatureFlag Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EVehicleFeatureFlag)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IVehicleAudioConfig AudioConfigs
	{
		get
		{
			if (_AudioConfigsInited)
			{
				return _AudioConfigsCache;
			}
			_AudioConfigsInited = true;
			if (FbInstance != null)
			{
				_AudioConfigsCache = IVehicleAudioConfig.Create(FbInstance.AudioConfigs);
			}
			else
			{
				_AudioConfigsCache = PocoInterface?.AudioConfigs;
			}
			return _AudioConfigsCache;
		}
		set
		{
			GetOrCreatePoco().AudioConfigs = value;
			_AudioConfigsInited = false;
		}
	}

	private IAudioVehicleFeature_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAudioVehicleFeature 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAudioVehicleFeature_SetValue());
	}

	public static IAudioVehicleFeature Create(Aki.TDConfigMgr.Component.Fb.IAudioVehicleFeature? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAudioVehicleFeature
		{
			FbInstance = instance
		};
	}

	public static IAudioVehicleFeature CreateFromSetValue(IAudioVehicleFeature_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAudioVehicleFeature
		{
			PocoInterface = value
		};
	}

	public new IAudioVehicleFeature_SetValue ToSetValue()
	{
		return new IAudioVehicleFeature_SetValue
		{
			Type = Type,
			AudioConfigs = AudioConfigs
		};
	}
}
