public interface IFurnitureSceneItemPlaceContext
{
	IFurnitureAreaSlotContext AreaSlotContext { get; }

	int FurnitureId { get; }

	bool KeepSubFurniture { get; }
}
