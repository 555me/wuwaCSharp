using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RoverRogueCreateRoomReward : ActionParams
{
	private IRoverRogueCreateRoomReward Instance;

	public virtual int RewardType => Instance.RewardType;

	public static RoverRogueCreateRoomReward Create(IRoverRogueCreateRoomReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RoverRogueCreateRoomReward
		{
			Instance = instance.Value
		};
	}
}
