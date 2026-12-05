using Aki.Protocol;

public class SurvivorsRoleGainData : SurvivorsGainData
{
	public SurvivorsRole Data;

	public SurvivorsRoleGainData(int incId, int configId, SurvivorsRole data, ESurvivorsRogueItemType type = ESurvivorsRogueItemType.Character)
		: base(incId, configId)
	{
		Data = data;
		Type = type;
	}

	public int GetCurrentEvolveId()
	{
		if (Data.Evolves.Count == 0)
		{
			return 0;
		}
		return Data.Evolves[Data.Evolves.Count - 1];
	}
}
