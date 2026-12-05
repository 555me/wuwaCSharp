using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableAllMotorRadioOperation : IMotorRadioOperationRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableAllMotorRadioOperation Instance;

	public override EMotorRadioOperationType Type => (EMotorRadioOperationType)Instance.Type;

	public static IEnableAllMotorRadioOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableAllMotorRadioOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableAllMotorRadioOperation
		{
			Instance = instance.Value
		};
	}
}
