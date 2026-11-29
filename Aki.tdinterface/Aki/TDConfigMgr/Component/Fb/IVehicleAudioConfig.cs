using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IVehicleAudioConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IVehicleAudioConfig Instance;

	public virtual float MinVehicleSpeed => Instance.MinVehicleSpeed;

	public virtual float MaxVehicleSpeed => Instance.MaxVehicleSpeed;

	public virtual string AudioEvent => Instance.AudioEvent;

	public static IVehicleAudioConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IVehicleAudioConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleAudioConfig
		{
			Instance = instance.Value
		};
	}
}
