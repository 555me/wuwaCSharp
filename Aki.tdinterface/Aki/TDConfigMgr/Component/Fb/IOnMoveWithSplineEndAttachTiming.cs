using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IOnMoveWithSplineEndAttachTiming : IAttachTiming
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IOnMoveWithSplineEndAttachTiming Instance;

	public override EAttachTimingType Type => (EAttachTimingType)Instance.Type;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public static IOnMoveWithSplineEndAttachTiming Create(Aki.UniverseEditor.Interface.Fbs.Component.IOnMoveWithSplineEndAttachTiming? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOnMoveWithSplineEndAttachTiming
		{
			Instance = instance.Value
		};
	}
}
