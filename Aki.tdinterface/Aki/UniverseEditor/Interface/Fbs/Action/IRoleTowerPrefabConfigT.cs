namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRoleTowerPrefabConfigT
{
	public ECreatePrefabType Type { get; set; }

	public IRoleTowerPrefabConfigT()
	{
		Type = ECreatePrefabType.PrefabId;
	}
}
