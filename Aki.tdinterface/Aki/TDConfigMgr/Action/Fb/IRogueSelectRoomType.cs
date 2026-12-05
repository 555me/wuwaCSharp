using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRogueSelectRoomType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRogueSelectRoomType Instance;

	public virtual ERogueSelectRoomType Type => (ERogueSelectRoomType)Instance.Type;

	public static IRogueSelectRoomType Create(Aki.UniverseEditor.Interface.Fbs.Action.IRogueSelectRoomType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRogueSelectRoomType
		{
			Instance = instance.Value
		};
	}
}
