using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TraceSpline : ActionParams
{
	private ITraceSpline Instance;

	public virtual string EffectPath => Instance.EffectPath;

	public virtual int Duration => Instance.Duration;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public static TraceSpline Create(ITraceSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TraceSpline
		{
			Instance = instance.Value
		};
	}
}
