internal sealed class DiceGameWeatherDescriptionData : MultiTemplateGridDataBase<string, DiceGameWeatherDescriptionPanel>
{
	internal DiceGameWeatherDescriptionData(string data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override DiceGameWeatherDescriptionPanel CreateProxy()
	{
		return new DiceGameWeatherDescriptionPanel();
	}
}
