namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPrefabConfigT
{
	public ECreatePrefabType Type { get; set; }

	public int PrefabId { get; set; }

	public IPrefabConfigT()
	{
		Type = ECreatePrefabType.PrefabId;
		PrefabId = 0;
	}
}
