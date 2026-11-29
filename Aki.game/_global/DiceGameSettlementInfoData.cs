internal sealed class DiceGameSettlementInfoData
{
	internal string NameTextKey { get; }

	internal string Value { get; }

	internal DiceGameSettlementInfoData(string nameTextKey, string value)
	{
		NameTextKey = nameTextKey;
		Value = value;
	}
}
