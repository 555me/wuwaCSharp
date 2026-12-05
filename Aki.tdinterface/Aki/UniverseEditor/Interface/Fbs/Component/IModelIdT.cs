namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IModelIdT
{
	public EModelType Type { get; set; }

	public int ModelId { get; set; }

	public IModelIdT()
	{
		Type = EModelType.LevelPrefab;
		ModelId = 0;
	}
}
