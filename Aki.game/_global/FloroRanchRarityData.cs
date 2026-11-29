using Aki.Config;

public class FloroRanchRarityData
{
	private const int GOLD_RARITY_ID = 4;

	private const int SPECIAL_RARITY_ID = 5;

	private readonly FloroRanchRarity Config;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchRarity config = Config;
			return config.Id;
		}
	}

	public FloroRanchRarityData(FloroRanchRarity config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public string GetRarityName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRarity config = Config;
		return config.Name;
	}

	public string GetRarityColor()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRarity config = Config;
		return config.Color;
	}

	public string GetRarityDetailCardBigBg()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRarity config = Config;
		return config.DetailCardBigBg;
	}

	public string GetRarityDetailCardSmallBg()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRarity config = Config;
		return config.DetailCardSmallBg;
	}

	public string GetRaritySmallBg()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRarity config = Config;
		return config.SmallCardBg;
	}

	public string GetRarityShopItemBg()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRarity config = Config;
		return config.ShopCardBg;
	}

	public string GetSelectTexture()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRarity config = Config;
		return config.SelectTexture;
	}

	public bool IsGoldRarity()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRarity config = Config;
		return config.Id == 4;
	}

	public bool IsSpecialRarity()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRarity config = Config;
		return config.Id == 5;
	}
}
