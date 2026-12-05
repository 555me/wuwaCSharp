using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RoverRogueRoomFinish : ActionParams
{
	private IRoverRogueRoomFinish Instance;

	public static RoverRogueRoomFinish Create(IRoverRogueRoomFinish? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RoverRogueRoomFinish
		{
			Instance = instance.Value
		};
	}
}
