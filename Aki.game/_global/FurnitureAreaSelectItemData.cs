using System;

public class FurnitureAreaSelectItemData : IFurnitureAreaSelectItemData
{
	public int AreaId { get; set; }

	public int FloorId { get; set; }

	public string AreaName { get; set; }

	public string LockAreaIcon { get; set; }

	public string UnlockAreaIcon { get; set; }

	public bool IsSelected { get; set; }

	public bool IsUnlock { get; set; }

	public int PlacedSlotCount { get; set; }

	public int MaxSlotCount { get; set; }

	public bool RedDotShowState { get; set; }

	public Action<int> OnSelected { get; set; }
}
