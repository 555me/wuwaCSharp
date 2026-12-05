using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLootGainEntry : RoverlikeGainEntry
{
	public int LootRoomPassedCounter;

	public int LootLv;

	public bool Unlock;

	public int Progress;

	public int Target;

	public bool IsEquipped;

	public RoverlikeLootGainEntry(RoverRogueGainEntry proto)
		: base(proto)
	{
		RoverRogueLootInfo lootInfo = proto.LootInfo;
		if (lootInfo != null)
		{
			LootRoomPassedCounter = lootInfo.LootRoomPassedCounter;
			LootLv = lootInfo.LootLv;
			Unlock = lootInfo.Unlock;
			Progress = lootInfo.Progress;
			Target = lootInfo.Target;
		}
	}
}
