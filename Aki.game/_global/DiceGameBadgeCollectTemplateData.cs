internal sealed class DiceGameBadgeCollectTemplateData : IMultiTemplateGridData<DiceGameBadgeCollectData, DiceGameBadgeCollectItem>, IMultiTemplateGridData
{
	public DiceGameBadgeCollectData Data { get; set; }

	public int ScrollIndex { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 1;
	}

	public DiceGameBadgeCollectItem CreateProxy()
	{
		return new DiceGameBadgeCollectItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
