using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorSpeedUpConfig : IMotorParamsChangeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorSpeedUpConfig Instance;

	public override EMotorParamsChangeType Type => (EMotorParamsChangeType)Instance.Type;

	public virtual EMotorSpeedUpConfigTag SpeedUpTagId => (EMotorSpeedUpConfigTag)Instance.SpeedUpTagId;

	public static IMotorSpeedUpConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorSpeedUpConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorSpeedUpConfig
		{
			Instance = instance.Value
		};
	}
}
