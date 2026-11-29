public interface IFurnitureSlotScrollItemData
{
	int SceneSlotEntityId { get; }

	int PlacedFurnitureId { get; }

	int SubSlotIndex { get; }

	EFurnitureSlotType SlotType { get; }

	int TagId { get; }

	int TagIndex { get; }

	bool ShowTagIndex { get; }

	bool IsSelected { get; }

	bool LineShowState { get; }

	bool RedDotShowState { get; }
}
