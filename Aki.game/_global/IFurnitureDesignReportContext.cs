public interface IFurnitureDesignReportContext
{
	int AreaId { get; }

	EFurnitureDesignReportOperationType OperationType { get; }

	IFurnitureSlotContext SlotContext { get; }

	int? OldFurnitureId { get; }

	int? NewFurnitureId { get; }
}
