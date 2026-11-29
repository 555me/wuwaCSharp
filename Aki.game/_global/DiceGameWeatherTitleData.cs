internal sealed class DiceGameWeatherTitleData : MultiTemplateGridDataBase<DiceGameWeatherText, DiceGameWeatherTitlePanel>
{
	internal DiceGameWeatherTitleData(DiceGameWeatherText data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override DiceGameWeatherTitlePanel CreateProxy()
	{
		return new DiceGameWeatherTitlePanel();
	}
}
