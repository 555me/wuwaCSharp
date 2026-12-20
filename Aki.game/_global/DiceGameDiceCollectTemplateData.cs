internal sealed class DiceGameDiceCollectTemplateData : IMultiTemplateGridData<DiceGameDiceCollectData, DiceGameDiceCollectItem>, IMultiTemplateGridData
{
	public DiceGameDiceCollectData Data { get; set; }

	public int ScrollIndex { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 1;
	}

	public DiceGameDiceCollectItem CreateProxy()
	{
		return new DiceGameDiceCollectItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
