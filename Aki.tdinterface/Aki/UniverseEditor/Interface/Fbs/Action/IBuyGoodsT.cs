namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBuyGoodsT
{
	public ESystemFunction Type { get; set; }

	public int GoodsId { get; set; }

	public IBuyGoodsT()
	{
		Type = ESystemFunction.BuyGoods;
		GoodsId = 0;
	}
}
