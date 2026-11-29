namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAnimalModelT
{
	public EModelType Type { get; set; }

	public string BlueprintPath { get; set; }

	public IMeshAnimalModelT AnimalModel { get; set; }

	public string Abp { get; set; }

	public IAnimalModelT()
	{
		Type = EModelType.LevelPrefab;
		BlueprintPath = null;
		AnimalModel = null;
		Abp = null;
	}
}
