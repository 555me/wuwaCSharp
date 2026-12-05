using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorSpeedDownConfig : IMotorParamsChangeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorSpeedDownConfig Instance;

	public override EMotorParamsChangeType Type => (EMotorParamsChangeType)Instance.Type;

	public virtual EMotorSpeedDownConfig SpeedDownTagId => (EMotorSpeedDownConfig)Instance.SpeedDownTagId;

	public static IMotorSpeedDownConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorSpeedDownConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorSpeedDownConfig
		{
			Instance = instance.Value
		};
	}
}
