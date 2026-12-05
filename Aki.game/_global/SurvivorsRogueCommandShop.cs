using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Ui;

public class SurvivorsRogueCommandShop : SurvivorsRogueCommandBase
{
	public SurvivorsRogueCommandShop(ESurvivorsRogueCommandType type)
		: base(type)
	{
	}

	public override string ToString()
	{
		SurvivorsOption shopData = GetShopData();
		return $"[Shop] Count: {shopData.GoodsDetails.Count} RefreshCost: {shopData.RefreshCost}";
	}

	private SurvivorsOption GetShopData()
	{
		return Data.ShopView.SurvivorsOption;
	}

	protected override void Back2Fore()
	{
		if (ViewProxy == null)
		{
			OpenView(EUiViewName.SurvivorsRogueShopView, isMultipleView: false);
		}
	}

	protected override void Fore2Back()
	{
	}

	protected override void OnStartExecute()
	{
		OpenView(EUiViewName.SurvivorsRogueShopView, isMultipleView: false);
	}

	protected override void OnExecute()
	{
	}

	protected override void OnFinish()
	{
		RequestCommand(new int[1] { -2 });
	}

	protected override void OnDelete()
	{
	}

	public void RequestLock(int dataIncId, bool isLock, Action<bool>? callback = null)
	{
		if (!InForeground || IsFinished)
		{
			return;
		}
		SurvivorsRogueController.Instance.RequestDataLock(IncId, dataIncId, isLock, (bool success) =>
		{
			callback?.Invoke(success);
			if (success)
			{
				if (isLock)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsCard_LockTips");
				}
				else
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsCard_UnLockTips");
				}
			}
		});
	}

	public ISurvivorsShopViewInfo? GetViewInfo()
	{
		SurvivorsOption shopData = GetShopData();
		return new SurvivorsShopViewInfo
		{
			DataList = new List<GoodsDetail>((IEnumerable<GoodsDetail>)shopData.GoodsDetails),
			RefreshItemId = shopData.RefreshItem,
			RefreshCost = shopData.RefreshCost
		};
	}

	public bool IsShopPurchaseAvailable()
	{
		int currencyCount = SurvivorsRogueModel.Instance.BattleData.GetCurrencyCount();
		foreach (GoodsDetail goodsDetail in GetShopData().GoodsDetails)
		{
			if (!goodsDetail.IsSell && goodsDetail.CurPrice <= currencyCount)
			{
				return true;
			}
		}
		return false;
	}
}
