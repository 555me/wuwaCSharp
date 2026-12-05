using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityStateAudioConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityStateAudioConfig? FbInstance;

	protected IEntityStateAudioConfig_SetValue? PocoInterface;

	private IAudioFade _AudioFadeCache;

	private bool _AudioFadeInited;

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual string AkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AkEvent;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AkEvent;
		}
		set
		{
			GetOrCreatePoco().AkEvent = value;
		}
	}

	public virtual string? LeaveAkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeaveAkEvent;
			}
			return PocoInterface?.LeaveAkEvent;
		}
		set
		{
			GetOrCreatePoco().LeaveAkEvent = value;
		}
	}

	public virtual IAudioFade? AudioFade
	{
		get
		{
			if (_AudioFadeInited)
			{
				return _AudioFadeCache;
			}
			_AudioFadeInited = true;
			if (FbInstance != null)
			{
				_AudioFadeCache = IAudioFade.Create(FbInstance.AudioFade);
			}
			else
			{
				_AudioFadeCache = PocoInterface?.AudioFade;
			}
			return _AudioFadeCache;
		}
		set
		{
			GetOrCreatePoco().AudioFade = value;
			_AudioFadeInited = false;
		}
	}

	public virtual bool? IsBanVehicleRadio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsBanVehicleRadio;
			}
			return PocoInterface?.IsBanVehicleRadio;
		}
		set
		{
			GetOrCreatePoco().IsBanVehicleRadio = value;
		}
	}

	private IEntityStateAudioConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityStateAudioConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityStateAudioConfig_SetValue());
	}

	public static IEntityStateAudioConfig Create(Aki.TDConfigMgr.Component.Fb.IEntityStateAudioConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityStateAudioConfig
		{
			FbInstance = instance
		};
	}

	public static IEntityStateAudioConfig CreateFromSetValue(IEntityStateAudioConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityStateAudioConfig
		{
			PocoInterface = value
		};
	}

	public IEntityStateAudioConfig_SetValue ToSetValue()
	{
		return new IEntityStateAudioConfig_SetValue
		{
			State = State,
			AkEvent = AkEvent,
			LeaveAkEvent = LeaveAkEvent,
			AudioFade = AudioFade,
			IsBanVehicleRadio = IsBanVehicleRadio
		};
	}
}
