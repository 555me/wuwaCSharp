public class AdviceSelectItemData
{
	private readonly EAdviceSelectItemEnum Index;

	public AdviceSelectItemData(EAdviceSelectItemEnum index)
	{
		Index = index;
	}

	public EAdviceSelectItemEnum GetIndex()
	{
		return Index;
	}
}
