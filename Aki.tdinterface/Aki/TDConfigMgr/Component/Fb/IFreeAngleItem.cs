using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFreeAngleItem
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFreeAngleItem Instance;

	public virtual int InitAngle => Instance.InitAngle;

	public virtual int TargetAngle => Instance.TargetAngle;

	public static IFreeAngleItem Create(Aki.UniverseEditor.Interface.Fbs.Component.IFreeAngleItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFreeAngleItem
		{
			Instance = instance.Value
		};
	}
}
