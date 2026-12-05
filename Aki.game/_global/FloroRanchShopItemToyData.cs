using Aki.Protocol;

public class FloroRanchShopItemToyData : FloroRanchShopItemDataBase
{
	public FloroRanchToyData ConfigData;

	public override string Desc => ConfigData.Desc;

	public FloroRanchShopItemToyData(FloroRanchShopItem data)
		: base(data)
	{
		ConfigData = FloroRanchModel.Instance.GetFloroRanchToyData(Id);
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
		return ConfigData.GetToyQualityData();
	}

	public override int GetRace()
	{
		return 0;
	}

	public override int GetEarnCount()
	{
		return 0;
	}

	public override FloroRanchRaceData? GetToyRaceData()
	{
		return ConfigData.GetToyRaceData();
	}
}
