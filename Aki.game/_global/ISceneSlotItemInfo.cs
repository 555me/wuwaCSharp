using System.Collections.Generic;

public interface ISceneSlotItemInfo
{
	int SlotEntityId { get; set; }

	FurnitureSceneItemBase? RootFurnitureSceneItem { get; set; }

	Dictionary<int, FurnitureSceneItemBase> SubFurnitureSceneItemMap { get; set; }
}
