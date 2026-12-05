using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableInRangeMotorRadioOperation : IMotorRadioOperationRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableInRangeMotorRadioOperation Instance;

	public override EMotorRadioOperationType Type => (EMotorRadioOperationType)Instance.Type;

	public virtual string RangeKey => Instance.RangeKey;

	public static IEnableInRangeMotorRadioOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableInRangeMotorRadioOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableInRangeMotorRadioOperation
		{
			Instance = instance.Value
		};
	}
}
