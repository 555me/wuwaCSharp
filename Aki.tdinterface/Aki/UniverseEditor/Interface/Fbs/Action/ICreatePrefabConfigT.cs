namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICreatePrefabConfigT
{
	public ECreatePrefabType Type { get; set; }

	public ICreatePrefabConfigT()
	{
		Type = ECreatePrefabType.PrefabId;
	}
}
