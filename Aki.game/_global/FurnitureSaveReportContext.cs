public class FurnitureSaveReportContext : IFurnitureSaveReportContext
{
	public int AreaId { get; set; }

	public FurnitureAreaData OldAreaData { get; set; }

	public FurnitureAreaData NewAreaData { get; set; }

	public bool IsSave { get; set; }
}
