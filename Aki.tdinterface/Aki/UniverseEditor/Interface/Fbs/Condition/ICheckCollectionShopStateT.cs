namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckCollectionShopStateT
{
	public ECheckSystemStateType Type { get; set; }

	public EShopType ShopType { get; set; }

	public ICheckCollectionShopStateT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		ShopType = EShopType.ChengXiaoShan;
	}
}
