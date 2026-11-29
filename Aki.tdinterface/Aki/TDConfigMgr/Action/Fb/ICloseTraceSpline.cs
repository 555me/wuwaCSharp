using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICloseTraceSpline : ToggleScanSplineEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICloseTraceSpline Instance;

	public override ETraceSplineOptionType Type => (ETraceSplineOptionType)Instance.Type;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public static ICloseTraceSpline Create(Aki.UniverseEditor.Interface.Fbs.Action.ICloseTraceSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICloseTraceSpline
		{
			Instance = instance.Value
		};
	}
}
