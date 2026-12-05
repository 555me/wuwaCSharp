using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorRadioDisableRange
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorRadioDisableRange Instance;

	public virtual EMotorRadioDisableRangeType Type => (EMotorRadioDisableRangeType)Instance.Type;

	public static IMotorRadioDisableRange Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorRadioDisableRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorRadioDisableRange
		{
			Instance = instance.Value
		};
	}
}
