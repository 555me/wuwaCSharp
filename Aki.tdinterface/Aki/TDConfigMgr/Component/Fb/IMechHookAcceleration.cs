using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechHookAcceleration
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechHookAcceleration Instance;

	public virtual int MaxSpeed => Instance.MaxSpeed;

	public virtual string SpeedSampleCurve => Instance.SpeedSampleCurve;

	public static IMechHookAcceleration Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechHookAcceleration? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechHookAcceleration
		{
			Instance = instance.Value
		};
	}
}
