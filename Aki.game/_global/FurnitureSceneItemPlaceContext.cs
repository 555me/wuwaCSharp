public class FurnitureSceneItemPlaceContext : IFurnitureSceneItemPlaceContext
{
	public IFurnitureAreaSlotContext AreaSlotContext { get; set; }

	public int FurnitureId { get; set; }

	public bool KeepSubFurniture { get; set; }
}
