using Aki.Config;

public class FloroRanchCurrencyConfigData
{
	private readonly FloroRanchCurrency Config;

	public FloroRanchCurrencyConfigData(FloroRanchCurrency config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public string GetName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCurrency config = Config;
		return config.Name;
	}

	public string GetDesc()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCurrency config = Config;
		return config.Desc;
	}

	public string GetIcon()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCurrency config = Config;
		return config.Icon;
	}

	public string GetSmallIcon()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCurrency config = Config;
		return config.SmallIcon;
	}

	public FloroRanchRarityData GetQualityData()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCurrency config = Config;
		int rarityId = config.RarityId;
		return FloroRanchModel.Instance.GetFloroRanchRarity(rarityId);
	}
}
