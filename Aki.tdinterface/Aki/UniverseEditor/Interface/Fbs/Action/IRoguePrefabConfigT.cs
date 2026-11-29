namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRoguePrefabConfigT
{
	public ECreatePrefabType Type { get; set; }

	public int Index { get; set; }

	public IRoguePrefabConfigT()
	{
		Type = ECreatePrefabType.PrefabId;
		Index = 0;
	}
}
