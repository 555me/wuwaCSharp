using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RoverRogueRoomFinish : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RoverRogueRoomFinish? FbInstance;

	public static RoverRogueRoomFinish Create(Aki.TDConfigMgr.Action.Fb.RoverRogueRoomFinish? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RoverRogueRoomFinish
		{
			FbInstance = instance
		};
	}
}
