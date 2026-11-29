internal sealed class DiceGameRuleTitleData : MultiTemplateGridDataBase<DiceGameRuleTitle, DiceGameRuleTitlePanel>
{
	internal DiceGameRuleTitleData(DiceGameRuleTitle data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override DiceGameRuleTitlePanel CreateProxy()
	{
		return new DiceGameRuleTitlePanel();
	}
}
