namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDangoBrawlItemT
{
	public int Id { get; set; }

	public ETwoDimensionLevelType Type { get; set; }

	public ITwoDimensionTransformT Transform { get; set; }

	public int DataId { get; set; }

	public EDangoBrawlDirection Direction { get; set; }

	public int TemplateId { get; set; }

	public EDangoBrawlObjectType SubType { get; set; }

	public IDangoBrawlItemT()
	{
		Id = 0;
		Type = ETwoDimensionLevelType.Marble;
		Transform = null;
		DataId = 0;
		Direction = EDangoBrawlDirection.Up;
		TemplateId = 0;
		SubType = EDangoBrawlObjectType.Bag;
	}
}
