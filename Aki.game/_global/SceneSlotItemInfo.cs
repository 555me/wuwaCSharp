using System.Collections.Generic;

public class SceneSlotItemInfo : ISceneSlotItemInfo
{
	public int SlotEntityId { get; set; }

	public FurnitureSceneItemBase? RootFurnitureSceneItem { get; set; }

	public Dictionary<int, FurnitureSceneItemBase> SubFurnitureSceneItemMap { get; set; } = new Dictionary<int, FurnitureSceneItemBase>();
}
