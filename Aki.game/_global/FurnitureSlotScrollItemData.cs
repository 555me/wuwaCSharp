public class FurnitureSlotScrollItemData : IFurnitureSlotScrollItemData
{
	public int SceneSlotEntityId { get; set; }

	public int PlacedFurnitureId { get; set; }

	public int SubSlotIndex { get; set; }

	public EFurnitureSlotType SlotType { get; set; }

	public int TagId { get; set; }

	public int TagIndex { get; set; }

	public bool ShowTagIndex { get; set; }

	public bool IsSelected { get; set; }

	public bool LineShowState { get; set; }

	public bool RedDotShowState { get; set; }
}
