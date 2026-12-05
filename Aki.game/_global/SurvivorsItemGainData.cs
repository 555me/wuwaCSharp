using Aki.Protocol;

public class SurvivorsItemGainData : SurvivorsGainData
{
	public SurvivorsToken Data;

	public SurvivorsItemGainData(int incId, int configId, SurvivorsToken data, ESurvivorsRogueItemType type = ESurvivorsRogueItemType.Normal)
		: base(incId, configId)
	{
		Data = data;
		Type = type;
	}
}
