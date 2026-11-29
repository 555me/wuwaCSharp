using CSharpScript.Game.Module.FloroRanch;

public class FloroRanchCurrencyData
{
	private long Amount;

	private long TotalAmount;

	public FloroRanchCurrencyConfigData ConfigData;

	public FloroRanchCurrencyData(ECurrencyType currencyType)
	{
		ConfigData = FloroRanchModel.Instance.GetFloroRanchCurrencyConfig(currencyType);
	}

	public void ChangeAmount(long amount)
	{
		Amount += amount;
	}

	public void SetAmount(long amount)
	{
		Amount = amount;
	}

	public void SetTotal(long amount)
	{
		TotalAmount = amount;
	}

	public long GetAmount()
	{
		return Amount;
	}

	public long GetTotalAmount()
	{
		return TotalAmount;
	}

	public string GetIconPath()
	{
		return ConfigData.GetSmallIcon();
	}
}
