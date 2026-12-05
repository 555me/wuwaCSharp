namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlashTowerPrefabConfigT
{
	public ECreatePrefabType Type { get; set; }

	public int Index { get; set; }

	public ISlashTowerPrefabConfigT()
	{
		Type = ECreatePrefabType.PrefabId;
		Index = 0;
	}
}
