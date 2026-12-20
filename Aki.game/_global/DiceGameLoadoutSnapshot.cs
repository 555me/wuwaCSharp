using System.Collections.Generic;
using Aki.Protocol;

public class DiceGameLoadoutSnapshot
{
	public string Name { get; }

	public int CoreBadgeId { get; }

	public IReadOnlyList<int> BadgeIds { get; }

	public IReadOnlyList<int> DiceConfIds { get; }

	public DiceGameLoadoutSnapshot(DiceGameLoadout loadout)
	{
		Name = loadout.Name;
		CoreBadgeId = loadout.CoreBadgeId;
		BadgeIds = new List<int>((IEnumerable<int>)loadout.BadgeIds);
		DiceConfIds = new List<int>((IEnumerable<int>)loadout.DiceConfIds);
	}
}
