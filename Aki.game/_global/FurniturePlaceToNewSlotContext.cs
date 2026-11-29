public class FurniturePlaceToNewSlotContext : IFurniturePlaceToNewSlotContext
{
	public IFurnitureAreaSlotContext SourceContext { get; set; }

	public IFurnitureAreaSlotContext TargetContext { get; set; }
}
