using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityStateAudioConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityStateAudioConfig Instance;

	private IAudioFade? _AudioFadeCache;

	private bool _AudioFadeInited;

	public virtual string State => Instance.State;

	public virtual string AkEvent => Instance.AkEvent;

	public virtual string? LeaveAkEvent => Instance.LeaveAkEvent;

	public virtual IAudioFade? AudioFade
	{
		get
		{
			if (_AudioFadeInited)
			{
				return _AudioFadeCache;
			}
			_AudioFadeInited = true;
			_AudioFadeCache = IAudioFade.Create(Instance.AudioFade);
			return _AudioFadeCache;
		}
	}

	public virtual bool? IsBanVehicleRadio
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsBanVehicleRadio;
		}
	}

	public static IEntityStateAudioConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityStateAudioConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityStateAudioConfig
		{
			Instance = instance.Value
		};
	}
}
