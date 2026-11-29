public interface IFurnitureShopViewOpenData
{
	int ShopId { get; }

	int NpcEntityId { get; }

	string NpcName { get; }

	string NpcDesc { get; }

	string NpcStartMontagePath { get; }

	int GoodsId { get; }

	bool UseSpareShopNpc { get; }
}
