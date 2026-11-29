internal sealed class DiceGameWeatherCollectTemplateData : IMultiTemplateGridData<DiceGameWeatherCollectData, DiceGameWeatherCollectItem>, IMultiTemplateGridData
{
	public DiceGameWeatherCollectData Data { get; set; }

	public int ScrollIndex { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 1;
	}

	public DiceGameWeatherCollectItem CreateProxy()
	{
		return new DiceGameWeatherCollectItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
