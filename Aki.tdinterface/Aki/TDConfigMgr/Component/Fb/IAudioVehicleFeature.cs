using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAudioVehicleFeature : IVehicleFeature
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAudioVehicleFeature Instance;

	private IVehicleAudioConfig? _AudioConfigsCache;

	private bool _AudioConfigsInited;

	public override EVehicleFeatureFlag Type => (EVehicleFeatureFlag)Instance.Type;

	public virtual IVehicleAudioConfig AudioConfigs
	{
		get
		{
			if (_AudioConfigsInited)
			{
				return _AudioConfigsCache;
			}
			_AudioConfigsInited = true;
			_AudioConfigsCache = IVehicleAudioConfig.Create(Instance.AudioConfigs);
			return _AudioConfigsCache;
		}
	}

	public static IAudioVehicleFeature Create(Aki.UniverseEditor.Interface.Fbs.Component.IAudioVehicleFeature? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAudioVehicleFeature
		{
			Instance = instance.Value
		};
	}
}
