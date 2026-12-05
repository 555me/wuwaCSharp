using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRewardEnergyItem : GridProxyAbstract<DreamLinkRewardData>
{
	private class EComponents
	{
		public const int Button = 0;

		public const int RewardButton = 1;

		public const int PanelDone = 2;

		public const int Text = 3;

		public const int PanelLock = 4;

		public const int TextLock = 5;

		public const int RewardLayout = 6;

		public const int TextGoing = 7;
	}

	protected DreamLinkRewardData? Data;

	protected GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	private Action? BtnClickCb;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickGetButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(GetScrollViewWithScrollbar(6), InitGridItem);
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
		GetItem(4).SetUIActive(false);
	}

	private ActivitySmallItemGrid InitGridItem()
	{
		return new ActivitySmallItemGrid();
	}

	public override void Refresh(DreamLinkRewardData data, bool isSelected, int gridIndex)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable energyRewardConfig = DreamLinkConfig.Instance.GetEnergyRewardConfig(data.Id);
		if (energyRewardConfig.HasValue)
		{
			bool uIActive = data.Status == EActivityTaskState.Active;
			bool flag = data.Status == EActivityTaskState.FinishedAndClaimed;
			bool uIActive2 = data.Status == EActivityTaskState.FinishedAndUnclaimed;
			RogueWhiteCatReward value = energyRewardConfig.Value;
			RefreshReward(value.DropId, flag);
			UUIText? text = GetText(3);
			value = energyRewardConfig.Value;
			text.SetText(value.NeedEnergy.ToString(), true);
			((UUIItem)GetText(7)).SetUIActive(uIActive);
			GetItem(2).SetUIActive(flag);
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(uIActive2);
		}
	}

	public void SetBtnClickCallback(Action callback)
	{
		BtnClickCb = callback;
	}

	private void RefreshReward(int dropId, bool hasClaimed)
	{
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem item2 in dropPackagePreviewItemList)
		{
			IItemGridData item = new ItemGridData
			{
				Item = item2,
				HasClaimed = hasClaimed
			};
			list.Add(item);
		}
		RewardScrollView.RefreshByData(list);
	}

	private void OnClickGetButton()
	{
		BtnClickCb?.Invoke();
	}
}
