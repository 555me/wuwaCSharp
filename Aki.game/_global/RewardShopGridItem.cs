using CSharpScript.Game.Module.PayShop;

public class RewardShopGridItem : PayShopItem
{
	protected override void OnStart()
	{
		base.OnStart();
		SetExtraFunction(ClearNewFlagState);
	}

	public override void Refresh(IPayShopUnionData data, bool isSelected, int gridIndex)
	{
		if (data is PayShopGoods payShopGoods)
		{
			base.Refresh(payShopGoods, isSelected, gridIndex);
			bool newFlagState = MoonChasingRewardModel.Instance.CheckShopItemRedDotState(payShopGoods);
			SetNewFlagState(newFlagState);
		}
	}

	private void ClearNewFlagState(PayShopItem item, PayShopGoods data)
	{
		if (MoonChasingRewardModel.Instance.ReadShopItemUnlockFlag(data))
		{
			SetNewFlagState(state: false);
		}
	}
}
