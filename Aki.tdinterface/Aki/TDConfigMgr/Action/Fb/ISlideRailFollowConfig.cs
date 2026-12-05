using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISlideRailFollowConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISlideRailFollowConfig Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual string? FollowDaPath => Instance.FollowDaPath;

	public static ISlideRailFollowConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISlideRailFollowConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISlideRailFollowConfig
		{
			Instance = instance.Value
		};
	}
}
