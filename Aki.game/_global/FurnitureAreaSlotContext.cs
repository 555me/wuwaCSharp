public class FurnitureAreaSlotContext : IFurnitureAreaSlotContext
{
	public FurnitureAreaData AreaData { get; set; }

	public IFurnitureSlotContext SlotContext { get; set; }
}
