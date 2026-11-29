using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorRadioOperationRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorRadioOperationRestriction Instance;

	public virtual EMotorRadioOperationType Type => (EMotorRadioOperationType)Instance.Type;

	public static IMotorRadioOperationRestriction Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorRadioOperationRestriction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorRadioOperationRestriction
		{
			Instance = instance.Value
		};
	}
}
