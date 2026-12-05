using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShopGoodsItem : LoopScrollMediumItemGrid<ITrapDefenseShopGoods>
{
	private ITrapDefenseShopGoods GoodsData;

	protected override void OnStart()
	{
		BindOnExtendToggleClicked(OnClickedGrid);
		TrapDefenseModel.Instance.ViewModelShop.AddOnSelectGoodsDelegate(OnSelectGoods);
	}

	protected override void OnBeforeDestroy()
	{
		TrapDefenseModel.Instance.ViewModelShop.RemoveOnSelectGoodsDelegate(OnSelectGoods);
	}

	protected override void OnRefresh(ITrapDefenseShopGoods data, bool isSelected, int gridIndex)
	{
		GoodsData = data;
		Apply(data.GetItemGridParam());
	}

	private void OnClickedGrid(MediumItemGridExtendCallback _)
	{
		if (GoodsData != null && !IsSelected)
		{
			TrapDefenseModel.Instance.ViewModelShop.SelectGoods(GoodsData);
		}
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		UUIExtendToggle itemGridExtendToggle = GetItemGridExtendToggle();
		if ((int)state == 0 && IsSelected)
		{
			itemGridExtendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		if ((int)state == 1 && !IsSelected)
		{
			TrapDefenseModel.Instance.ViewModelShop.SelectGoods(GoodsData);
		}
	}

	private void OnSelectGoods(ITrapDefenseShopGoods goods)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle itemGridExtendToggle = GetItemGridExtendToggle();
		if (goods == GoodsData && (int)itemGridExtendToggle.GetToggleState() != 1)
		{
			IsSelected = true;
			itemGridExtendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		if (goods != GoodsData && (int)itemGridExtendToggle.GetToggleState() != 0)
		{
			IsSelected = false;
			itemGridExtendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}
}
