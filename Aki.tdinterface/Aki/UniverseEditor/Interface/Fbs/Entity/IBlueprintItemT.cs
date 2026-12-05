namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IBlueprintItemT
{
	public EEntity EntityType { get; set; }

	public string Name { get; set; }

	public EEntityLogic EntityLogic { get; set; }

	public int ModelId { get; set; }

	public int HalfHeight { get; set; }

	public string MainType { get; set; }

	public string SubType { get; set; }

	public string Tags { get; set; }

	public int TrackHeight { get; set; }

	public IBlueprintItemT()
	{
		EntityType = EEntity.CharacterEntity;
		Name = null;
		EntityLogic = EEntityLogic.Item;
		ModelId = 0;
		HalfHeight = 0;
		MainType = null;
		SubType = null;
		Tags = null;
		TrackHeight = 0;
	}
}
