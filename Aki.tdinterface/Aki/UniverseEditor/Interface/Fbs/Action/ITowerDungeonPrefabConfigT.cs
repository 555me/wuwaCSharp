namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITowerDungeonPrefabConfigT
{
	public ECreatePrefabType Type { get; set; }

	public int Index { get; set; }

	public ITowerDungeonPrefabConfigT()
	{
		Type = ECreatePrefabType.PrefabId;
		Index = 0;
	}
}
