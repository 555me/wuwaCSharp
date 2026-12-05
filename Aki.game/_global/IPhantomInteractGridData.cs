using System.Collections.Generic;

public interface IPhantomInteractGridData
{
	int MonsterId { get; }

	int MonsterInfoId { get; }

	List<int> SkinIds { get; }

	int EquippedSkin { get; }

	bool IsSpecial { get; }

	bool HasSkin { get; }

	int Cost { get; }

	List<int> InteractAreaList { get; }

	bool IsUnlocked { get; }

	string? Name { get; }

	int InSlotIndex { get; }

	string? IconPath { get; }

	int GetWayConfigId { get; }

	int SortId { get; }
}
