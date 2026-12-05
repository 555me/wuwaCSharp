namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDangoBrawlObjectBaseT
{
	public int Id { get; set; }

	public ETwoDimensionLevelType Type { get; set; }

	public ITwoDimensionTransformT Transform { get; set; }

	public EDangoBrawlObjectType SubType { get; set; }

	public int DataId { get; set; }

	public EDangoBrawlDirection Direction { get; set; }

	public int TemplateId { get; set; }

	public IDangoBrawlObjectBaseT()
	{
		Id = 0;
		Type = ETwoDimensionLevelType.Marble;
		Transform = null;
		SubType = EDangoBrawlObjectType.Bag;
		DataId = 0;
		Direction = EDangoBrawlDirection.Up;
		TemplateId = 0;
	}
}
