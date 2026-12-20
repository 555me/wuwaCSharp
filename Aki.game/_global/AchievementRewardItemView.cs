using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class AchievementRewardItemView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		ItemHorizontal,
		SourceItemGrid,
		TxtTitle
	}

	private GenericLayoutNew<CommonItemDropGrid>? Layout;

	private ItemRewardData? ItemRewardData;

	private Nullable DropShowPlan;

	private float RestTime = -1f;

	private List<ItemRewardInfo>? ItemRewardInfoList;

	private List<UniTask> PromiseList = new List<UniTask>();

	private const int MAX_LENGTH = 3;

	public float TickDelta;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Initialize();
		RefreshRewardItem();
	}

	private ILayoutItem<CommonItemDropGrid> InitItem(object tempData, UUIItem uiItem, int index)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		ItemRewardInfo itemRewardInfo = (ItemRewardInfo)tempData;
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
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		RestTime = 0f;
		Layout = new GenericLayoutNew<CommonItemDropGrid>(GetLayoutBase(0), InitItem, GetItem(1));
		if (!ItemHintModel.Instance.IsAchievementItemRewardListEmpty)
		{
			ItemRewardData = ItemHintModel.Instance.ShiftAchievementItemRewardListFirst();
			ItemRewardInfoList = new List<ItemRewardInfo>(ItemHintController.Instance.CombineAllShowItems(ItemRewardData.ItemReward, needSort: true));
			DropShowPlan = ItemHintController.Instance.GetFirstShowBgDropGroup(ItemRewardData.ItemReward);
			DropPackage value = RewardConfig.Instance.GetDropPackage(ItemRewardData.ItemReward.DropId).Value;
			string title = value.Title;
			LguiUtil.Instance.SetLocalText(GetText(2), StringUtils.IsEmpty(title) ? "MiddleRequirementDefault" : title);
		}
	}

	private void RefreshRewardItem()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		PromiseList = new List<UniTask>();
		if (ItemRewardInfoList.Count <= 0)
		{
			RestTime = 0f;
			CloseMe();
			return;
		}
		SetUiActive(visibility: false);
		int count = Math.Min(ItemRewardInfoList.Count, 3);
		List<ItemRewardInfo> range = ItemRewardInfoList.GetRange(0, count);
		ItemRewardInfoList.RemoveRange(0, count);
		Layout.RebuildLayoutByDataNew(range.ToArray());
		UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)PromiseList);
		Awaiter awaiter = val.GetAwaiter();
		awaiter.OnCompleted((Action)(() =>
		{
			SetUiActive(visibility: true);
		}));
	}

	protected override void OnBeforeDestroy()
	{
		Layout.ClearChildren();
		ItemRewardData = null;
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
			instance.Error((ELogModule)55, (ELogAuthor)5, "AchievementRewardItemView ShowTime 小于100", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			RestTime = showTime;
		}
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
