using Aki.Protocol;

public abstract class FloroRanchShopItemDataBase
{
	public int IncId;

	public int Id;

	public int Price;

	public FloroRanchShopItemType Type;

	public bool IsSold;

	public abstract string Desc { get; }

	public FloroRanchShopItemDataBase(FloroRanchShopItem data)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		IncId = data.IncId;
		Id = data.Id;
		Price = data.Price;
		Type = data.Type;
		IsSold = data.Sold;
	}

	public abstract string GetName();

	public abstract string GetIcon();

	public abstract FloroRanchRarityData GetQualityData();

	public abstract int GetRace();

	public abstract int GetEarnCount();

	public virtual bool GetIsSpecialPhantom()
	{
		return false;
	}

	public virtual FloroRanchRaceData? GetToyRaceData()
	{
		return null;
	}
}
