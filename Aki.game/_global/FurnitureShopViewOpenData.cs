public class FurnitureShopViewOpenData : IFurnitureShopViewOpenData
{
	public int ShopId { get; set; }

	public int NpcEntityId { get; set; }

	public string NpcName { get; set; }

	public string NpcDesc { get; set; }

	public string NpcStartMontagePath { get; set; }

	public int GoodsId { get; set; }

	public bool UseSpareShopNpc { get; set; }
}
