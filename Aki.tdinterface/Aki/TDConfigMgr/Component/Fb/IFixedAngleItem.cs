using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFixedAngleItem
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFixedAngleItem Instance;

	public virtual int InitAngle => Instance.InitAngle;

	public virtual int TargetAngle => Instance.TargetAngle;

	public virtual int RotateAngle => Instance.RotateAngle;

	public static IFixedAngleItem Create(Aki.UniverseEditor.Interface.Fbs.Component.IFixedAngleItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFixedAngleItem
		{
			Instance = instance.Value
		};
	}
}
