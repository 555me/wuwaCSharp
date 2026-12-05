using System;

public interface IFurnitureAreaSelectItemData
{
	int AreaId { get; set; }

	int FloorId { get; set; }

	string AreaName { get; set; }

	string LockAreaIcon { get; set; }

	string UnlockAreaIcon { get; set; }

	bool IsSelected { get; set; }

	bool IsUnlock { get; set; }

	int PlacedSlotCount { get; set; }

	int MaxSlotCount { get; set; }

	bool RedDotShowState { get; set; }

	Action<int> OnSelected { get; set; }
}
