using Aki.Protocol;

public class FloroRanchShopItemCardData : FloroRanchShopItemDataBase
{
	public FloroRanchCardData ConfigData;

	public override string Desc => ConfigData.Desc;

	public FloroRanchShopItemCardData(FloroRanchShopItem data)
		: base(data)
	{
		ConfigData = FloroRanchModel.Instance.GetFloroRanchCardData(Id);
	}

	public override string GetName()
	{
		return ConfigData.GetName();
	}

	public override string GetIcon()
	{
		return ConfigData.GetIcon();
	}

	public override FloroRanchRarityData GetQualityData()
	{
		return ConfigData.GetCardQualityData();
	}

	public override int GetRace()
	{
		return ConfigData.GetRace();
	}

	public override int GetEarnCount()
	{
		return ConfigData.GetCardSalary();
	}

	public override bool GetIsSpecialPhantom()
	{
		return ConfigData.IsSpecialPhantom;
	}
}
