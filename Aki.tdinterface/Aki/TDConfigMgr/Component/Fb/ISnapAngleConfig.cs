using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISnapAngleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISnapAngleConfig Instance;

	public virtual float Angle => Instance.Angle;

	public virtual float Range => Instance.Range;

	public static ISnapAngleConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ISnapAngleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISnapAngleConfig
		{
			Instance = instance.Value
		};
	}
}
