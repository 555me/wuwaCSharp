using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenTraceSpline : ToggleScanSplineEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenTraceSpline Instance;

	public override ETraceSplineOptionType Type => (ETraceSplineOptionType)Instance.Type;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual float Duration => Instance.Duration;

	public static IOpenTraceSpline Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenTraceSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenTraceSpline
		{
			Instance = instance.Value
		};
	}
}
