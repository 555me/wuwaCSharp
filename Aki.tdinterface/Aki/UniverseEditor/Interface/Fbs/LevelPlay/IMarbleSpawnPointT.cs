namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IMarbleSpawnPointT
{
	public int Id { get; set; }

	public ETwoDimensionLevelType Type { get; set; }

	public ITwoDimensionTransformT Transform { get; set; }

	public EMarbleItemType SubType { get; set; }

	public IMarbleSpawnPointT()
	{
		Id = 0;
		Type = ETwoDimensionLevelType.Marble;
		Transform = null;
		SubType = EMarbleItemType.CommonItem;
	}
}
