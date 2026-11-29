using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQteHourglassConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQteHourglassConfig Instance;

	public virtual int QteId => Instance.QteId;

	public virtual float TrailTime => Instance.TrailTime;

	public virtual string TrailCurveX => Instance.TrailCurveX;

	public virtual string TrailCurveY => Instance.TrailCurveY;

	public static IQteHourglassConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IQteHourglassConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQteHourglassConfig
		{
			Instance = instance.Value
		};
	}
}
