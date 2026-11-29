using System;

public class FurnitureGetWayButtonItemData : IFurnitureGetWayButtonItemData
{
	public string? NameTextId { get; set; }

	public string[]? NameTextParams { get; set; }

	public Action? JumpFunction { get; set; }
}
