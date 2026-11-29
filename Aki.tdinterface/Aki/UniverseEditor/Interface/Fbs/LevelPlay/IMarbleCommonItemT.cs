namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IMarbleCommonItemT
{
	public int Id { get; set; }

	public ETwoDimensionLevelType Type { get; set; }

	public ITwoDimensionTransformT Transform { get; set; }

	public EMarbleItemType SubType { get; set; }

	public int DataId { get; set; }

	public int AwakenWave { get; set; }

	public int DestroyWave { get; set; }

	public IMarbleCommonItemT()
	{
		Id = 0;
		Type = ETwoDimensionLevelType.Marble;
		Transform = null;
		SubType = EMarbleItemType.CommonItem;
		DataId = 0;
		AwakenWave = 0;
		DestroyWave = 0;
	}
}
