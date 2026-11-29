internal sealed class DiceGameRuleComboData : MultiTemplateGridDataBase<DiceGameRuleDisplay, DiceGameRuleComboPanel>
{
	internal DiceGameRuleComboData(DiceGameRuleDisplay data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override DiceGameRuleComboPanel CreateProxy()
	{
		return new DiceGameRuleComboPanel();
	}
}
