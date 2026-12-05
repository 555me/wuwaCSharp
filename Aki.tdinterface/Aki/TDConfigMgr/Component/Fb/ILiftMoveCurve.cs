using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILiftMoveCurve
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILiftMoveCurve Instance;

	public virtual string Curve => Instance.Curve;

	public virtual float Time => Instance.Time;

	public static ILiftMoveCurve Create(Aki.UniverseEditor.Interface.Fbs.Component.ILiftMoveCurve? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiftMoveCurve
		{
			Instance = instance.Value
		};
	}
}
