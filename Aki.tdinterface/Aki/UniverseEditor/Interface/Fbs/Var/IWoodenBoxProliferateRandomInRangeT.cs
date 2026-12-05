namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IWoodenBoxProliferateRandomInRangeT
{
	public EWoodenBoxProliferateSpawnType Type { get; set; }

	public float RangeRadius { get; set; }

	public int Count { get; set; }

	public IWoodenBoxProliferateRandomInRangeT()
	{
		Type = EWoodenBoxProliferateSpawnType.RandomInRange;
		RangeRadius = 0f;
		Count = 0;
	}
}
