namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITwoDimensionItemBaseT
{
	public int Id { get; set; }

	public ETwoDimensionLevelType Type { get; set; }

	public ITwoDimensionTransformT Transform { get; set; }

	public ITwoDimensionItemBaseT()
	{
		Id = 0;
		Type = ETwoDimensionLevelType.Marble;
		Transform = null;
	}
}
