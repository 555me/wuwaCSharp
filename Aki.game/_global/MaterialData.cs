public class MaterialData
{
	public ItemDataBase ItemData;

	public int UseCount;

	public MaterialData(ItemDataBase itemData, int useCount = 1)
	{
		ItemData = itemData;
		UseCount = useCount;
	}

	public void AddCount()
	{
		UseCount++;
	}

	public void ReduceCount()
	{
		UseCount--;
	}

	public bool CheckEmpty()
	{
		return UseCount == 0;
	}
}
