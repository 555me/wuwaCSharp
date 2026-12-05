using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFrontAxleTrackingSplineMove : INewSplineMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFrontAxleTrackingSplineMove Instance;

	public override ENewSplineMoveType Type => (ENewSplineMoveType)Instance.Type;

	public virtual float EntityAxisLength => Instance.EntityAxisLength;

	public static IFrontAxleTrackingSplineMove Create(Aki.UniverseEditor.Interface.Fbs.Action.IFrontAxleTrackingSplineMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrontAxleTrackingSplineMove
		{
			Instance = instance.Value
		};
	}
}
