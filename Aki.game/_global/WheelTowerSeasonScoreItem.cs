using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerSeasonScoreItem : GridProxyAbstract<IWheelTowerSeasonScoreData>
{
	private IWheelTowerSeasonScoreData? DataInternal;

	private SmallItemGrid? RewardItemGrid;

	private TItem? RewardItem;

	public Action? OnClickToGet;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RewardItemGrid = new SmallItemGrid();
		RewardItemGrid.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		RewardItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		RewardItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			OnClickedGrid();
		});
	}

	public override void Refresh(IWheelTowerSeasonScoreData data, bool isSelected, int gridIndex)
	{
		DataInternal = data;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(data.Score.ToString(), true);
		}
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(data.DropId);
		if (dropPackagePreviewItemList.Count > 0)
		{
			RewardItem = dropPackagePreviewItemList[0];
			RefreshGrid();
			RefreshProgress();
		}
	}

	private void RefreshProgress()
	{
		if (DataInternal == null)
		{
			return;
		}
		int num = DataInternal.Score - DataInternal.PrevScore;
		if (num <= 0)
		{
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				sprite.SetFillAmount((DataInternal.CurScore >= DataInternal.Score) ? 1f : 0f);
			}
			return;
		}
		float fillAmount = MathF.Min(MathF.Max(DataInternal.CurScore - DataInternal.PrevScore, 0f) / (float)num, 1f);
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(fillAmount);
		}
	}

	private void RefreshGrid()
	{
		if (DataInternal != null && RewardItem.HasValue && RewardItemGrid != null)
		{
			bool lockBlackBigVisible = DataInternal.Score > DataInternal.CurScore;
			bool flag = DataInternal.Score <= DataInternal.CurScore;
			bool isReceived = DataInternal.IsReceived;
			RewardItemGrid.Apply(new PropSmallItemGrid
			{
				Data = DataInternal,
				ItemConfigId = RewardItem.Value.ItemData.ItemId,
				BottomText = RewardItem.Value.Count.ToString(),
				IsReceivableVisible = (flag && !isReceived),
				IsReceivedVisible = isReceived,
				IsRedDotVisible = (flag && !isReceived)
			});
			RewardItemGrid.SetLockBlackBigVisible(lockBlackBigVisible);
		}
	}

	private void OnClickedGrid()
	{
		if (DataInternal == null || !RewardItem.HasValue)
		{
			return;
		}
		bool flag = DataInternal.Score > DataInternal.CurScore;
		bool flag2 = DataInternal.Score <= DataInternal.CurScore;
		bool isReceived = DataInternal.IsReceived;
		int motorPreviewId = DataInternal.MotorPreviewId;
		if (isReceived | flag)
		{
			if (motorPreviewId > 0)
			{
				MotorcycleDiyController.Instance.OpenMotorGeneralPreviewView(motorPreviewId);
			}
			else
			{
				ItemController.Instance.OpenItemTipsByItemId(RewardItem.Value.ItemData.ItemId);
			}
		}
		else if (flag2)
		{
			OnClickToGet?.Invoke();
		}
	}
}
