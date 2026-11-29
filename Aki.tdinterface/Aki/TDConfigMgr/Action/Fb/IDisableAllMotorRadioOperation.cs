using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableAllMotorRadioOperation : IMotorRadioOperationRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableAllMotorRadioOperation Instance;

	public override EMotorRadioOperationType Type => (EMotorRadioOperationType)Instance.Type;

	public static IDisableAllMotorRadioOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableAllMotorRadioOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableAllMotorRadioOperation
		{
			Instance = instance.Value
		};
	}
}
