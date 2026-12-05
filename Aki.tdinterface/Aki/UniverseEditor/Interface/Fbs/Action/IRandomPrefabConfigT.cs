namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRandomPrefabConfigT
{
	public ECreatePrefabType Type { get; set; }

	public int RandomPrefabId { get; set; }

	public IRandomPrefabConfigT()
	{
		Type = ECreatePrefabType.PrefabId;
		RandomPrefabId = 0;
	}
}
