using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.SceneGameplayPanel;

public class SceneGameplayTipGrid : UiPanelBase
{
	public static class EChildCom
	{
		public const int RewardTitle = 0;

		public const int UiItemContainer = 1;

		public const int UiItemItem = 2;

		public const int BtnPreview = 3;

		public const int DoubleTip = 4;
	}

	public Action? OnClickPreviewCall;

	private Dictionary<int, int>? Reward;

	private bool IsShowReward;

	private readonly List<CommonItemSmallItemGrid> ItemGridList = new List<CommonItemSmallItemGrid>();

	public void Initialize(AActor actor)
	{
		CreateThenShowByActor(actor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickPreview));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ItemGridList.Clear();
		OnClickPreviewCall = null;
	}

	public void Refresh(Dictionary<int, int> reward, string title, bool useNew = false, bool showGet = false, bool showDouble = false)
	{
		Reward = reward;
		if (useNew)
		{
			UpdateTitleNew(title);
		}
		else
		{
			UpdateTitle(title);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(showDouble);
		}
		UpdateRewardPreview(showGet);
	}

	public void SetBtnPreviewVisible(bool visible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(visible);
	}

	private void UpdateRewardPreview(bool showGet = false)
	{
		Dictionary<int, int>? reward = Reward;
		IsShowReward = reward != null && reward.Count > 0;
		int num = 0;
		if (IsShowReward)
		{
			UUIItem? item = GetItem(2);
			AActor actor = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
			UUIItem item2 = GetItem(1);
			int num2 = 0;
			foreach (KeyValuePair<int, int> item3 in Reward)
			{
				CommonItemSmallItemGrid commonItemSmallItemGrid;
				if (num2 < ItemGridList.Count)
				{
					commonItemSmallItemGrid = ItemGridList[num2];
				}
				else
				{
					commonItemSmallItemGrid = new CommonItemSmallItemGrid();
					commonItemSmallItemGrid.Initialize(LguiUtil.Instance.DuplicateActor(actor, (USceneComponent?)(object)item2));
					ItemGridList.Add(commonItemSmallItemGrid);
				}
				OnRefreshItemGrid(commonItemSmallItemGrid, item3.Key, item3.Value, showGet);
				commonItemSmallItemGrid.SetActive(visibility: true);
				num2++;
			}
			num = Reward.Count;
		}
		for (int i = num; i < ItemGridList.Count; i++)
		{
			ItemGridList[i].SetActive(visibility: false);
		}
	}

	protected virtual void OnRefreshItemGrid(CommonItemSmallItemGrid grid, int itemId, int itemCount, bool showGet = false)
	{
		grid.RefreshByConfigId(itemId, itemCount, null, showGet);
	}

	private void UpdateTitle(string title)
	{
		LguiUtil.Instance.SetLocalText(GetText(0), title);
	}

	private void UpdateTitleNew(string title)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), title);
	}

	private void OnClickPreview()
	{
		OnClickPreviewCall?.Invoke();
	}
}
