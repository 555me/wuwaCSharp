using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ActivityRegressQuestionnaireLayoutItem : GridProxyAbstract<ActivityRegressQuestionnaireItemData>
{
	private class EComponents
	{
		public const int ItemRoot = 7;
	}

	private SmallItemGrid? ItemGrid;

	private ActivityRegressQuestionnaireItemData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (7, typeof(UUIItem)) };
	}

	protected override void OnStart()
	{
		ItemGrid = new SmallItemGrid();
		ItemGrid.Initialize(((UActorComponent)GetItem(7)).GetOwner());
		ItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		ItemGrid.BindOnExtendToggleClicked(OnItemClick);
	}

	public override void Refresh(ActivityRegressQuestionnaireItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		ActivityRegressHelper.RefreshItemGridByData(ItemGrid, data.ItemData.Value);
	}

	private void OnItemClick(MediumItemGridExtendCallback _)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (Data.ItemData.Value.RewardState == ERegressRewardState.Reached)
		{
			ActivityRegressController.Instance.RequestClaimQuestionnaireReward(Data.Type);
			return;
		}
		ItemInfo value = Data.ItemData.Value.ItemInfo.Value;
		int id = value.Id;
		ItemController.Instance.OpenItemTipsByItemId(id);
	}
}
