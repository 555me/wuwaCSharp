using CSharpScript.Game.Module.PayShop;

public class ActivityShopGridItem : ActivityGrid
{
	protected override void OnStart()
	{
		base.OnStart();
		SetExtraFunction(ClearNewFlagState);
		SetRedDotState(state: false);
	}

	public override void Refresh(IPayShopUnionData data, bool isSelected, int gridIndex)
	{
		if (data is PayShopGoods payShopGoods)
		{
			base.Refresh(payShopGoods, isSelected, gridIndex);
			SetNewFlagState(payShopGoods.GetIfNeedRemind());
		}
	}

	private void ClearNewFlagState(PayShopItem item, PayShopGoods data)
	{
		SetNewFlagState(data.GetIfNeedRemind());
	}
}
