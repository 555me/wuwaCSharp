public class PhantomInteractItemData : IPhantomInteractItemData
{
	public int ItemIndex { get; set; }

	public int MonsterId { get; set; }

	public void LoadData(int index, int monsterId)
	{
		ItemIndex = index;
		MonsterId = monsterId;
	}

	public void LoadEmpty(int index)
	{
		ItemIndex = index;
		MonsterId = 0;
	}
}
