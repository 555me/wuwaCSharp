using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorSoarInWindFieldExitWindField : IMotorSoarInWindFieldControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorSoarInWindFieldExitWindField Instance;

	public override EMotorSoarInWindFieldControlType Type => (EMotorSoarInWindFieldControlType)Instance.Type;

	public static IMotorSoarInWindFieldExitWindField Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorSoarInWindFieldExitWindField? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorSoarInWindFieldExitWindField
		{
			Instance = instance.Value
		};
	}
}
