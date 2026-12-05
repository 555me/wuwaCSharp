namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IModelConfigT
{
	public EModelType Type { get; set; }

	public IModelConfigT()
	{
		Type = EModelType.LevelPrefab;
	}
}
