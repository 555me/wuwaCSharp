internal sealed class DiceGameCollectHeaderTemplateData : IMultiTemplateGridData<DiceGameCollectHeaderData, DiceGameCollectHeaderItem>, IMultiTemplateGridData
{
	public DiceGameCollectHeaderData Data { get; set; } = new DiceGameCollectHeaderData(string.Empty, 0, 0);

	object IMultiTemplateGridData.Data => Data;

	public bool IsNavigable()
	{
		return false;
	}

	public int GetTemplateIndex()
	{
		return 0;
	}

	public DiceGameCollectHeaderItem CreateProxy()
	{
		return new DiceGameCollectHeaderItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
