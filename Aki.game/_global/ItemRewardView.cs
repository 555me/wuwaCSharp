using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class ItemRewardView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		ItemHorizontal,
		SourceItemGrid,
		TxtTitle
	}

	private const int MAX_LENGTH = 3;

	private GenericLayoutNew<CommonItemDropGrid>? Layout;

	private ItemRewardData? ItemRewardData;

	private Nullable DropShowPlan;

	private float RestTime = -1f;

	private ItemRewardInfo[]? ItemRewardInfoList;

	private List<UniTask> PromiseList = new List<UniTask>();

	public float TickDelta;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIItem)),
			(0, typeof(UUILayoutBase)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		Initialize();
		RefreshRewardItem();
	}

	private ILayoutItem<CommonItemDropGrid> InitItem(object tempData, UUIItem uiItem, int index)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		ItemRewardInfo itemRewardInfo = tempData as ItemRewardInfo;
		CommonItemDropGrid commonItemDropGrid = new CommonItemDropGrid();
		commonItemDropGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		PromiseList.Add(commonItemDropGrid.AsyncRefreshByItemInfo(itemRewardInfo.ItemId.Value, itemRewardInfo.ItemCount.Value));
		return new LayoutItem<CommonItemDropGrid>
		{
			Key = index,
			Value = commonItemDropGrid
		};
	}

	private void Initialize()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		RestTime = 0f;
		Layout = new GenericLayoutNew<CommonItemDropGrid>(GetLayoutBase(0), InitItem, GetItem(1));
		OpenNormal(isOpen: true);
		if (!ItemHintModel.Instance.IsItemRewardListEmpty)
		{
			ItemRewardData = ItemHintModel.Instance.ShiftItemRewardListFirst();
			ItemRewardInfoList = ItemHintController.Instance.CombineAllShowItems(ItemRewardData.ItemReward, needSort: true);
			DropShowPlan = ItemHintController.Instance.GetFirstShowBgDropGroup(ItemRewardData.ItemReward);
			DropPackage value = RewardConfig.Instance.GetDropPackage(ItemRewardData.ItemReward.DropId).Value;
			string title = value.Title;
			LguiUtil.Instance.SetLocalText(GetText(2), StringUtils.IsEmpty(title) ? "MiddleRequirementDefault" : title);
		}
	}

	private void RefreshRewardItem()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		PromiseList.Clear();
		if (ItemRewardInfoList.Length == 0)
		{
			RestTime = 0f;
			CloseMe();
			return;
		}
		SetUiActive(visibility: false);
		int num = Math.Min(ItemRewardInfoList.Length, 3);
		ItemRewardInfo[] array = new ItemRewardInfo[num];
		Array.Copy(ItemRewardInfoList, 0, array, 0, num);
		int num2 = ItemRewardInfoList.Length - num;
		ItemRewardInfo[] array2 = new ItemRewardInfo[num2];
		Array.Copy(ItemRewardInfoList, num, array2, 0, num2);
		ItemRewardInfoList = array2;
		Layout.RebuildLayoutByDataNew(array);
		UniTaskExtensions.ContinueWith(UniTask.WhenAll((IEnumerable<UniTask>)PromiseList), (Action)(() =>
		{
			SetUiActive(visibility: true);
		}));
	}

	protected override void OnBeforeDestroy()
	{
		OpenNormal(isOpen: false);
		Layout.ClearChildren();
		ItemRewardData = null;
	}

	private void OpenNormal(bool isOpen)
	{
		if (!(ViewInfo.Name == EUiViewName.ItemRewardView))
		{
			UiLayer.Instance.SetShowNormalMaskLayer(isOpen);
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		SetResetTime();
	}

	protected void SetResetTime()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		DropShowPlan value = DropShowPlan.Value;
		int showTime = value.ShowTime;
		if (showTime < 20)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			value = DropShowPlan.Value;
			reference = ("DropGroupId", value.Id);
			buffer[1] = ("ShowTime", showTime);
			instance.Error((ELogModule)53, (ELogAuthor)8, "ItemRewardView ShowTime 小于100", (ReadOnlySpan<(string, object)>)buffer);
		}
		RestTime = showTime;
	}

	protected override void OnTick(float delta)
	{
		if (!(RestTime <= 0f))
		{
			TickDelta += delta;
			if (TickDelta >= RestTime)
			{
				TickDelta = 0f;
				RestTime = 0f;
				SetResetTime();
				RefreshRewardItem();
			}
		}
	}
}
