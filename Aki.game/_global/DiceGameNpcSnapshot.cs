using System.Collections.Generic;
using Aki.Protocol;

public class DiceGameNpcSnapshot
{
	public int NpcId { get; }

	public IReadOnlyList<DiceGameNpcDungeonSnapshot> DungeonInfo { get; }

	public DiceGameNpcSnapshot(DiceGameNpcEntry npcEntry)
	{
		NpcId = npcEntry.NpcId;
		List<DiceGameNpcDungeonSnapshot> list = new List<DiceGameNpcDungeonSnapshot>();
		foreach (DiceGameNpcDungeonInfo item in npcEntry.DungeonInfo)
		{
			list.Add(new DiceGameNpcDungeonSnapshot(item));
		}
		DungeonInfo = list;
	}

	private DiceGameNpcSnapshot(int npcId, IReadOnlyList<DiceGameNpcDungeonSnapshot> dungeonInfo)
	{
		NpcId = npcId;
		DungeonInfo = dungeonInfo;
	}

	internal DiceGameNpcSnapshot WithDungeonUpdates(IEnumerable<DiceGameNpcDungeonInfo> updates)
	{
		List<DiceGameNpcDungeonSnapshot> list = new List<DiceGameNpcDungeonSnapshot>(DungeonInfo);
		foreach (DiceGameNpcDungeonInfo update in updates)
		{
			int num = list.FindIndex((DiceGameNpcDungeonSnapshot dungeon) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				return dungeon.ChallengeType == update.ChallengeType && ((update.Id <= 0) ? (dungeon.RankLevel == update.RankLevel) : (dungeon.Id == update.Id));
			});
			DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot = new DiceGameNpcDungeonSnapshot(update);
			if (num >= 0)
			{
				list[num] = diceGameNpcDungeonSnapshot;
			}
			else
			{
				list.Add(diceGameNpcDungeonSnapshot);
			}
		}
		return new DiceGameNpcSnapshot(NpcId, list);
	}
}
