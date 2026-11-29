using System;

public interface IFurnitureGetWayButtonItemData
{
	string? NameTextId { get; set; }

	string[]? NameTextParams { get; set; }

	Action? JumpFunction { get; set; }
}
