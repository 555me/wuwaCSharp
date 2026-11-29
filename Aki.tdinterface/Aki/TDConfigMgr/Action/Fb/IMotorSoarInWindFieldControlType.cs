using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorSoarInWindFieldControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorSoarInWindFieldControlType Instance;

	public virtual EMotorSoarInWindFieldControlType Type => (EMotorSoarInWindFieldControlType)Instance.Type;

	public static IMotorSoarInWindFieldControlType Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorSoarInWindFieldControlType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorSoarInWindFieldControlType
		{
			Instance = instance.Value
		};
	}
}
