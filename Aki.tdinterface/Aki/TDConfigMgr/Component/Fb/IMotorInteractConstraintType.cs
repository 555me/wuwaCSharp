using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMotorInteractConstraintType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMotorInteractConstraintType Instance;

	public virtual EMotorInteractConstraintType Type => (EMotorInteractConstraintType)Instance.Type;

	public static IMotorInteractConstraintType Create(Aki.UniverseEditor.Interface.Fbs.Component.IMotorInteractConstraintType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorInteractConstraintType
		{
			Instance = instance.Value
		};
	}
}
