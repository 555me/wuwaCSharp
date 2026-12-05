using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingQuestView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int TaskScrollView = 1;

		public const int TaskItem = 2;

		public const int TagText = 3;

		public const int NameText = 4;

		public const int GirdPanelItem = 5;

		public const int DestinationText = 6;

		public const int LockItem = 7;

		public const int LockText = 8;

		public const int LockBtn = 9;

		public const int RewardScrollView = 10;

		public const int RewardItem = 11;

		public const int RefreshBtn = 12;

		public const int RefreshBtnText = 13;

		public const int ConfirmBtn = 14;

		public const int ConfirmBtnText = 15;

		public const int NotEnoughItem = 16;

		public const int TargetText = 17;

		public const int AllInfoItem = 18;

		public const int EmptyItem = 19;

		public const int GirdPanelItem2 = 20;

		public const int TargetText2 = 21;

		public const int TargetText2Item = 22;

		public const int TechNormalItem = 23;

		public const int EmptyText = 24;

		public const int TechLockItem = 25;

		public const int NightItem = 26;

		public const int RightButtonRedDotItem = 27;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingQuestView CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals22.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals22.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_009a;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012b;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ea;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012b:
					val.GetResult();
					CS_0024_003C_003E8__locals22.TaskScrollVieW = new GenericScrollViewNew<FishingQuestItem, int>(CS_0024_003C_003E8__locals22.GetScrollViewWithScrollbar(1), CS_0024_003C_003E8__locals22.InitTaskItem);
					CS_0024_003C_003E8__locals22.RewardLayout = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(CS_0024_003C_003E8__locals22.GetScrollViewWithScrollbar(10), CS_0024_003C_003E8__locals22.InitRewardItem);
					CS_0024_003C_003E8__locals22.FishingQuestShapePanel = new FishingQuestShapePanel();
					val2 = CS_0024_003C_003E8__locals22.FishingQuestShapePanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_01ea;
					IL_009a:
					val.GetResult();
					CS_0024_003C_003E8__locals22.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals22.CloseMe();
					});
					CS_0024_003C_003E8__locals22.CaptionItem.SetHelpBtnActive(state: false);
					val2 = CS_0024_003C_003E8__locals22.CaptionItem.SetCurrencyItemList(new int[1] { 27 });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_012b;
					IL_01ea:
					val.GetResult();
					CS_0024_003C_003E8__locals22.FishingQuestShapePanel2 = new FishingQuestShapePanel();
					val2 = CS_0024_003C_003E8__locals22.FishingQuestShapePanel2.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(20)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				ItemInfo value = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(27).Value;
				CS_0024_003C_003E8__locals22.FishingCurrencyItemIcon = value.IconSmall;
				CS_0024_003C_003E8__locals22.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals22.RootItem);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int CurrentSelectEntrust = -1;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<FishingQuestItem, int>? TaskScrollVieW;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private FishingQuestShapePanel? FishingQuestShapePanel;

	private FishingQuestShapePanel? FishingQuestShapePanel2;

	private UUIExtendToggle? CurrentSelectTaskToggle;

	private EFishingQuestLeftBtn LeftBtnState;

	private EFishingQuestRightBtn RightBtnState;

	private string FishingCurrencyItemIcon = "";

	private bool IsInitBeforeShow;

	private Action? ChangeColorBackFunc;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 28;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIText));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickLockBtn));
		num++;
		span2[num] = (14, new Action(OnClickRightBtn));
		num++;
		span2[num] = (12, new Action(OnClickLeftBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool, int?>(EEventName.FishingRefreshQuestView, FishingRefreshQuestView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<bool, int?>(EEventName.FishingRefreshQuestView, FishingRefreshQuestView);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		int currentTraceEntrust = FishingQuestModel.Instance.CurrentTraceEntrust;
		RefreshScrollView(currentTraceEntrust);
	}

	protected override void OnBeforeShow()
	{
		if (!IsInitBeforeShow)
		{
			IsInitBeforeShow = true;
			return;
		}
		RefreshView(CurrentSelectEntrust);
		List<FishingQuestItem> list = TaskScrollVieW?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (FishingQuestItem item in list)
		{
			item.RefreshChildItemStateAbout();
		}
	}

	private void RefreshScrollView(int target = 0)
	{
		List<int> entrustPool = FishingQuestModel.Instance.EntrustPool;
		List<int> list = new List<int>();
		bool flag = false;
		foreach (int item3 in entrustPool)
		{
			if (item3 != 3)
			{
				if (FishingQuestModel.Instance.GetPoolHasAnyEntrust(item3))
				{
					list.Add(item3);
				}
				if (FishingQuestModel.Instance.GetPoolHasAnyAcceptedEntrust(item3))
				{
					flag = true;
				}
			}
		}
		bool flag2 = list.Count > 0;
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(19);
		if (item2 != null)
		{
			item2.SetUIActive(!flag2);
		}
		if (!flag2)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(24), flag ? "Fishing_EnrustEmptyState2" : "Fishing_EnrustEmptyState1");
		}
		TaskScrollVieW?.RefreshByData(list, () =>
		{
			if (target != 0)
			{
				foreach (FishingQuestItem item4 in TaskScrollVieW?.GetScrollItemList())
				{
					int num = item4.HaveTargetTask(target);
					if (num > -1)
					{
						item4.SelectFirstItem(num);
						return;
					}
				}
			}
			TaskScrollVieW?.GetScrollItemByIndex(0)?.SelectFirstItem();
		});
	}

	private void RefreshView(int selectEntrust)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		CurrentSelectEntrust = selectEntrust;
		bool flag = selectEntrust == -1;
		GetItem(23).SetUIActive(!flag);
		GetItem(25).SetUIActive(flag);
		if (flag)
		{
			return;
		}
		Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(CurrentSelectEntrust);
		if (!fishingEntrust.HasValue)
		{
			return;
		}
		List<TItem> list = new List<TItem>();
		FishingEntrust value = fishingEntrust.Value;
		foreach (var (itemId, count) in value.EntrustReward())
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(itemId, 0), count);
			list.Add(item);
		}
		RewardLayout?.RefreshByData(list);
		UUIItem? item2 = GetItem(26);
		value = fishingEntrust.Value;
		item2.SetUIActive(value.IsNight);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		value = fishingEntrust.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		Dictionary<int, string>? fishingEntrustTypeText = FishingDefine.fishingEntrustTypeText;
		value = fishingEntrust.Value;
		instance2.SetLocalTextNew(text2, fishingEntrustTypeText[value.EntrustType]);
		RefreshTargetAbout();
		RefreshBtn();
	}

	private void RefreshTargetAbout()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(CurrentSelectEntrust);
		if (!fishingEntrust.HasValue)
		{
			return;
		}
		FishingEntrust value = fishingEntrust.Value;
		Dictionary<int, int> dictionary = value.EntrustTarget();
		int num = 0;
		int key2;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			item.Deconstruct(out var key, out key2);
			int itemId = key;
			num++;
			switch (num)
			{
			case 1:
				FishingQuestShapePanel?.RefreshPanel(itemId);
				break;
			case 2:
				FishingQuestShapePanel2?.SetUiActive(visibility: true);
				FishingQuestShapePanel2?.RefreshPanel(itemId);
				break;
			}
		}
		if (num < 2)
		{
			FishingQuestShapePanel2?.SetUiActive(visibility: false);
		}
		value = fishingEntrust.Value;
		int entrustDestination = value.EntrustDestination;
		if (entrustDestination == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(6), "Fishing_AnyWharf");
		}
		else
		{
			FishingPort fishingPortConfig = FishingConfig.Instance.GetFishingPortConfig(entrustDestination);
			Nullable configMark = MapConfig.Instance.GetConfigMark(fishingPortConfig.MarkId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(6);
			object obj;
			if (!configMark.HasValue)
			{
				obj = null;
			}
			else
			{
				MapMark valueOrDefault = configMark.GetValueOrDefault();
				obj = valueOrDefault.MarkTitle;
			}
			if (obj == null)
			{
				obj = "Fishing_AnyWharf";
			}
			instance.SetLocalTextNew(text, (string?)obj);
		}
		value = fishingEntrust.Value;
		Dictionary<int, string> dictionary2 = value.TargetDesText();
		if (dictionary2 == null)
		{
			GetText(17).SetText("--", true);
			return;
		}
		num = 0;
		foreach (KeyValuePair<int, string> item2 in dictionary2)
		{
			item2.Deconstruct(out key2, out var value2);
			int num2 = key2;
			string key3 = value2;
			num++;
			int value3 = 0;
			value = fishingEntrust.Value;
			value.EntrustTarget().TryGetValue(num2, out value3);
			int itemCountByItemId = DockyardModel.Instance.GetItemCountByItemId(num2);
			switch (num)
			{
			case 1:
			{
				UUIText? text3 = GetText(17);
				string[] array2 = new string[6]
				{
					TextConfig.Instance.GetMultiText(key3, $"{value3}"),
					" (",
					null,
					null,
					null,
					null
				};
				key2 = Math.Min(itemCountByItemId, value3);
				array2[2] = key2.ToString();
				array2[3] = "/";
				array2[4] = value3.ToString();
				array2[5] = ")";
				text3.SetText(string.Concat(array2), true);
				((UUIItem)GetText(17)).useChangeColor = itemCountByItemId >= value3;
				break;
			}
			case 2:
			{
				GetItem(22).SetUIActive(true);
				UUIText? text2 = GetText(21);
				string[] array = new string[6]
				{
					TextConfig.Instance.GetMultiText(key3, $"{value3}"),
					" (",
					null,
					null,
					null,
					null
				};
				key2 = Math.Min(itemCountByItemId, value3);
				array[2] = key2.ToString();
				array[3] = "/";
				array[4] = value3.ToString();
				array[5] = ")";
				text2.SetText(string.Concat(array), true);
				((UUIItem)GetText(21)).useChangeColor = itemCountByItemId >= value3;
				break;
			}
			}
			if (num < 2)
			{
				GetItem(22).SetUIActive(false);
			}
		}
	}

	private void OnClickLockBtn()
	{
		HelpController.Instance.OpenHelpById(191);
	}

	private void OnClickRightBtn()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		FishingEntrust value;
		switch (RightBtnState)
		{
		case EFishingQuestRightBtn.Acceptable:
			FishingController.Instance.RequestFishingEntrustAccept(CurrentSelectEntrust, isAccept: true, () =>
			{
				FishingController.Instance.RequestFishingEntrustTrace(CurrentSelectEntrust);
			});
			break;
		case EFishingQuestRightBtn.Deliverable:
		{
			Dictionary<int, List<FishingHandInItem>> dictionary = new Dictionary<int, List<FishingHandInItem>>();
			Nullable fishingEntrust2 = FishingConfig.Instance.GetFishingEntrust(CurrentSelectEntrust);
			if (!fishingEntrust2.HasValue)
			{
				break;
			}
			value = fishingEntrust2.Value;
			int key2;
			foreach (KeyValuePair<int, int> item in value.EntrustTarget())
			{
				item.Deconstruct(out var key, out key2);
				int num = key;
				int num2 = key2;
				List<DockyardItemBlockOriginalData> itemListByItemId = DockyardModel.Instance.GetItemListByItemId(num);
				itemListByItemId.Sort((DockyardItemBlockOriginalData a, DockyardItemBlockOriginalData b) => a.Price - b.Price);
				foreach (DockyardItemBlockOriginalData item2 in itemListByItemId)
				{
					if (!dictionary.TryGetValue(num, out var value2))
					{
						value2 = (dictionary[num] = new List<FishingHandInItem>());
					}
					if (value2.Count >= num2)
					{
						break;
					}
					FishingHandInItem val = FishingHandInItem.Create();
					val.ItemId = num;
					val.IncrId = item2.IncId;
					val.Count = 1;
					value2.Add(val);
				}
			}
			List<FishingHandInItem> list2 = new List<FishingHandInItem>();
			foreach (KeyValuePair<int, List<FishingHandInItem>> item3 in dictionary)
			{
				item3.Deconstruct(out key2, out var value3);
				List<FishingHandInItem> collection = value3;
				list2.AddRange(collection);
			}
			FishingController.Instance.RequestFishingEntrustHandInRequest(CurrentSelectEntrust, list2);
			break;
		}
		case EFishingQuestRightBtn.JumpTo:
		{
			Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(CurrentSelectEntrust);
			if (fishingEntrust.HasValue)
			{
				value = fishingEntrust.Value;
				SkipTaskManager.RunByConfigId(value.AccessPath);
			}
			break;
		}
		case EFishingQuestRightBtn.Trace:
			FishingQuestModel.Instance.TraceFormClick = true;
			FishingController.Instance.RequestFishingEntrustTrace(CurrentSelectEntrust);
			break;
		case EFishingQuestRightBtn.CancelTrace:
			FishingController.Instance.RequestFishingEntrustTrace(0);
			break;
		case EFishingQuestRightBtn.UnDeliverable:
			break;
		}
	}

	private void OnClickLeftBtn()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		Nullable fishingEntrust;
		bool flag;
		FishingEntrust value;
		EFishingEntrustState value3;
		switch (LeftBtnState)
		{
		case EFishingQuestLeftBtn.Refresh:
		{
			if (!FishingQuestModel.Instance.CurrentEntrusts.TryGetValue(CurrentSelectEntrust, out var value2))
			{
				break;
			}
			if (value2 == EFishingEntrustState.Deliverable)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FishingDeliverEntrustRefresh);
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					FishingController.Instance.RequestFishingEntrustRefresh(CurrentSelectEntrust);
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				FishingController.Instance.RequestFishingEntrustRefresh(CurrentSelectEntrust);
			}
			break;
		}
		case EFishingQuestLeftBtn.GiveUp:
		{
			fishingEntrust = FishingConfig.Instance.GetFishingEntrust(CurrentSelectEntrust);
			if (!fishingEntrust.HasValue)
			{
				break;
			}
			flag = false;
			value = fishingEntrust.Value;
			if (value.EntrustType != 0)
			{
				value = fishingEntrust.Value;
				if (value.EntrustType != 1)
				{
					goto IL_0138;
				}
			}
			value = fishingEntrust.Value;
			Dictionary<int, int> dictionary = value.EntrustTarget();
			bool flag2 = true;
			foreach (var (num3, num4) in dictionary)
			{
				if (num3 == 0 || num4 == 0)
				{
					flag2 = false;
					break;
				}
				if (DockyardModel.Instance.GetItemCountByItemId(num3) < num4)
				{
					flag2 = false;
					break;
				}
			}
			flag = flag2;
			goto IL_0138;
		}
		case EFishingQuestLeftBtn.Hide:
			break;
			IL_0138:
			if (FishingQuestModel.Instance.CurrentEntrusts.TryGetValue(CurrentSelectEntrust, out value3))
			{
				value = fishingEntrust.Value;
				if ((value.EntrustType == 2 || value3 == EFishingEntrustState.Deliverable) | flag)
				{
					ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.FishingEntrustGiveUp);
					confirmBoxDataNew2.FunctionMap[2] = () =>
					{
						FishingController.Instance.RequestFishingEntrustTrace(0);
						FishingController.Instance.RequestFishingEntrustAccept(CurrentSelectEntrust, isAccept: false);
					};
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
					break;
				}
			}
			FishingController.Instance.RequestFishingEntrustTrace(0);
			FishingController.Instance.RequestFishingEntrustAccept(CurrentSelectEntrust, isAccept: false);
			break;
		}
	}

	private FishingQuestItem InitTaskItem()
	{
		return new FishingQuestItem
		{
			OnClickTaskCallBack = OnClickTaskToggle
		};
	}

	private CommonItemSmallItemGrid InitRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickTaskToggle(int entrustId, UUIExtendToggle toggle, Action changeColorBack)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ChangeColorBackFunc?.Invoke();
		ChangeColorBackFunc = changeColorBack;
		if (CurrentSelectTaskToggle != toggle)
		{
			UUIExtendToggle? currentSelectTaskToggle = CurrentSelectTaskToggle;
			if (currentSelectTaskToggle != null)
			{
				currentSelectTaskToggle.SetToggleState((EToggleState)0, false, false, false);
			}
		}
		CurrentSelectTaskToggle = toggle;
		RefreshView(entrustId);
		if (LevelSequencePlayer?.GetCurrentSequence() != "Switch")
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		}
		else
		{
			LevelSequencePlayer?.ReplaySequenceByKey("Switch");
		}
	}

	private void FishingRefreshQuestView(bool keepSelect, int? targetId = null)
	{
		if (keepSelect)
		{
			RefreshView(CurrentSelectEntrust);
		}
		else
		{
			RefreshScrollView(targetId.GetValueOrDefault());
		}
	}

	private void RefreshBtn()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(CurrentSelectEntrust);
		if (!fishingEntrust.HasValue)
		{
			return;
		}
		if (FishingQuestModel.Instance.CurrentEntrusts.TryGetValue(CurrentSelectEntrust, out var value))
		{
			GetItem(27).SetUIActive(false);
			if (value == EFishingEntrustState.UnAcceptable)
			{
				GetItem(7).SetUIActive(true);
				FishingEntrust value2 = fishingEntrust.Value;
				string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value2.UnlockCondition);
				LguiUtil.Instance.SetLocalTextNew(GetText(8), conditionGroupHintText ?? "");
				((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
				((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(15), "FishingTagJumpToTech");
				RightBtnState = EFishingQuestRightBtn.JumpTo;
				SkipInterfaceConfig instance = SkipInterfaceConfig.Instance;
				value2 = fishingEntrust.Value;
				Nullable accessPathConfig = instance.GetAccessPathConfig(value2.AccessPath);
				object obj;
				if (!accessPathConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					AccessPath valueOrDefault = accessPathConfig.GetValueOrDefault();
					obj = valueOrDefault.Val3;
				}
				if (obj == null)
				{
					obj = "0";
				}
				int num = int.Parse((string)obj);
				if (accessPathConfig.HasValue && num != 0)
				{
					bool techNodeCanLevelUp = FishingModel.Instance.GetTechNodeCanLevelUp(num);
					GetItem(27).SetUIActive(techNodeCanLevelUp);
				}
				return;
			}
		}
		GetItem(7).SetUIActive(false);
		if (FishingModel.Instance.DockId <= 0)
		{
			UUIButtonComponent? button = GetButton(12);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			LeftBtnState = EFishingQuestLeftBtn.Hide;
			bool flag = CurrentSelectEntrust == FishingQuestModel.Instance.CurrentTraceEntrust;
			LguiUtil.Instance.SetLocalTextNew(GetText(15), (!flag) ? "FishingBtnTrace" : "FishingBtnCancelTrace");
			RightBtnState = ((!flag) ? EFishingQuestRightBtn.Trace : EFishingQuestRightBtn.CancelTrace);
			return;
		}
		double entrustsRefreshCost = FishingQuestModel.Instance.GetEntrustsRefreshCost(CurrentSelectEntrust);
		UUIButtonComponent? button2 = GetButton(12);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(entrustsRefreshCost >= 0.0);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(13), "FishingRefreshEntrust", new _003C_003Ez__ReadOnlySingleElementList<object>($"<texture={FishingCurrencyItemIcon},0.5/>{entrustsRefreshCost}"));
		LeftBtnState = EFishingQuestLeftBtn.Refresh;
		if (!FishingQuestModel.Instance.CurrentEntrusts.TryGetValue(CurrentSelectEntrust, out var value3))
		{
			return;
		}
		if (value3 == EFishingEntrustState.Acceptable)
		{
			((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "FishingBtnReceiving");
			RightBtnState = EFishingQuestRightBtn.Acceptable;
			return;
		}
		GetItem(16).SetUIActive(false);
		if (value3 == EFishingEntrustState.Deliverable)
		{
			((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "FishingBtnFinishing");
			RightBtnState = EFishingQuestRightBtn.Deliverable;
		}
		else if (CurrentSelectEntrust == FishingQuestModel.Instance.CurrentTraceEntrust)
		{
			((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "FishingBtnCancelTrace");
			RightBtnState = EFishingQuestRightBtn.CancelTrace;
		}
		else if (value3 == EFishingEntrustState.UnDeliverable)
		{
			if (!FishingQuestModel.Instance.GetEntrustsTargetEnough(CurrentSelectEntrust) && CurrentSelectEntrust != FishingQuestModel.Instance.CurrentTraceEntrust)
			{
				((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(15), "FishingBtnTrace");
				RightBtnState = EFishingQuestRightBtn.Trace;
			}
			else
			{
				((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(false);
				GetItem(16).SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(15), "FishingBtnCanNotFinishing");
				RightBtnState = EFishingQuestRightBtn.UnDeliverable;
			}
		}
	}
}
