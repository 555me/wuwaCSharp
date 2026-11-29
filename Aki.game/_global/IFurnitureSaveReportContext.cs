public interface IFurnitureSaveReportContext
{
	int AreaId { get; }

	FurnitureAreaData OldAreaData { get; }

	FurnitureAreaData NewAreaData { get; }

	bool IsSave { get; }
}
