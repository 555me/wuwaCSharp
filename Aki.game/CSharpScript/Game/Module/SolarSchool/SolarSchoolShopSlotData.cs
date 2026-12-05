namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolShopSlotData
{
	public static readonly SolarSchoolShopSlotData Empty = new SolarSchoolShopSlotData(null);

	public SolarSchoolShopGoodsData? Goods { get; }

	public bool IsEmpty => Goods == null;

	public SolarSchoolShopSlotData(SolarSchoolShopGoodsData? goods)
	{
		Goods = goods;
	}
}
