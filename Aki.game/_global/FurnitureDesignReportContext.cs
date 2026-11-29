public class FurnitureDesignReportContext : IFurnitureDesignReportContext
{
	public int AreaId { get; set; }

	public EFurnitureDesignReportOperationType OperationType { get; set; }

	public IFurnitureSlotContext SlotContext { get; set; }

	public int? OldFurnitureId { get; set; }

	public int? NewFurnitureId { get; set; }
}
