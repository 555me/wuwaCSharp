using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetMotorSpeedType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetMotorSpeedType Instance;

	public virtual EMotorSpeedType Type => (EMotorSpeedType)Instance.Type;

	public static ISetMotorSpeedType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetMotorSpeedType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetMotorSpeedType
		{
			Instance = instance.Value
		};
	}
}
