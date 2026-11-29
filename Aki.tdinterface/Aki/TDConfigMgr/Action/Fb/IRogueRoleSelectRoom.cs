using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRogueRoleSelectRoom : IRogueSelectRoomType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRogueRoleSelectRoom Instance;

	public override ERogueSelectRoomType Type => (ERogueSelectRoomType)Instance.Type;

	public static IRogueRoleSelectRoom Create(Aki.UniverseEditor.Interface.Fbs.Action.IRogueRoleSelectRoom? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRogueRoleSelectRoom
		{
			Instance = instance.Value
		};
	}
}
