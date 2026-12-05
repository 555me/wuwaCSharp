using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFollowTrackEndType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFollowTrackEndType Instance;

	public virtual EFollowTrackEndType Type => (EFollowTrackEndType)Instance.Type;

	public static IFollowTrackEndType Create(Aki.UniverseEditor.Interface.Fbs.Component.IFollowTrackEndType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFollowTrackEndType
		{
			Instance = instance.Value
		};
	}
}
