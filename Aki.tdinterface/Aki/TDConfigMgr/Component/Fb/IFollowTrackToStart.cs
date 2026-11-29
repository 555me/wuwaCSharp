using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFollowTrackToStart : IFollowTrackEndType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFollowTrackToStart Instance;

	public override EFollowTrackEndType Type => (EFollowTrackEndType)Instance.Type;

	public static IFollowTrackToStart Create(Aki.UniverseEditor.Interface.Fbs.Component.IFollowTrackToStart? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFollowTrackToStart
		{
			Instance = instance.Value
		};
	}
}
