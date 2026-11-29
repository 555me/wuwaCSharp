namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IWoodenBoxProliferateSpawnConfigT
{
	public EWoodenBoxProliferateSpawnType Type { get; set; }

	public IWoodenBoxProliferateSpawnConfigT()
	{
		Type = EWoodenBoxProliferateSpawnType.RandomInRange;
	}
}
