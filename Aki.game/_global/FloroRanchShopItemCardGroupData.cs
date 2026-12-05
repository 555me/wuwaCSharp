using Aki.Protocol;

public class FloroRanchShopItemCardGroupData : FloroRanchShopItemDataBase
{
	public FloroRanchCardGroupData ConfigData;

	public override string Desc => ConfigData.Desc;

	public FloroRanchShopItemCardGroupData(FloroRanchShopItem data)
		: base(data)
	{
		ConfigData = FloroRanchModel.Instance.GetFloroRanchCardGroup(Id);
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
		return ConfigData.GetQualityData();
	}

	public override int GetRace()
	{
		return ConfigData.GetRaceId();
	}

	public override int GetEarnCount()
	{
		return 0;
	}
}
