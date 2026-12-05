using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMotorHookAcceleration
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMotorHookAcceleration Instance;

	public virtual int MaxSpeed => Instance.MaxSpeed;

	public virtual string SpeedSampleCurve => Instance.SpeedSampleCurve;

	public static IMotorHookAcceleration Create(Aki.UniverseEditor.Interface.Fbs.Component.IMotorHookAcceleration? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorHookAcceleration
		{
			Instance = instance.Value
		};
	}
}
