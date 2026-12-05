using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFollowTrackToSplineDestination : IFollowTrackEndType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFollowTrackToSplineDestination Instance;

	public override EFollowTrackEndType Type => (EFollowTrackEndType)Instance.Type;

	public virtual string ChangeSelfState => Instance.ChangeSelfState;

	public static IFollowTrackToSplineDestination Create(Aki.UniverseEditor.Interface.Fbs.Component.IFollowTrackToSplineDestination? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFollowTrackToSplineDestination
		{
			Instance = instance.Value
		};
	}
}
