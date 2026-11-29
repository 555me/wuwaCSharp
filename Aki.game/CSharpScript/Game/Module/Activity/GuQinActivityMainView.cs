using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity;

public class GuQinActivityMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int Toggle1 = 1;

		public const int Toggle2 = 2;

		public const int Toggle3 = 3;

		public const int Toggle4 = 4;

		public const int PnlBottom = 5;

		public const int TextNumLeft = 6;

		public const int TextNumRight = 7;

		public const int SubToggle1 = 8;

		public const int SubToggle2 = 9;

		public const int TextTitle = 10;

		public const int TextDesc = 11;

		public const int RewardLayout = 12;

		public const int RewardLayoutItem = 13;

		public const int PnlDone = 14;

		public const int PnlUnDone = 15;

		public const int BtnReceived = 16;

		public const int FunctionTypeItem = 17;

		public const int TexBg = 18;

		public const int RewardRedDot = 19;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuQinActivityMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuQinActivityMainView guQinActivityMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					guQinActivityMainView.Data = guQinActivityMainView.OpenParam as GuQinActivityData;
					guQinActivityMainView.CaptionItem = new PopupCaptionItem(guQinActivityMainView.GetItem(0));
					guQinActivityMainView.CaptionItem.SetCloseCallBack(guQinActivityMainView.OnCloseBtnClick);
					guQinActivityMainView.CaptionItem.SetHelpBtnActive(state: true);
					guQinActivityMainView.CaptionItem.SetHelpCallBack(guQinActivityMainView.OnHelpBtnClick);
					guQinActivityMainView.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)guQinActivityMainView.GetHorizontalLayout(12), guQinActivityMainView.InitGridItem);
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 4; i++)
					{
						GuQinActivityMainViewToggleItem guQinActivityMainViewToggleItem = new GuQinActivityMainViewToggleItem();
						if (guQinActivityMainView.Data.GetTabDataMap().TryGetValue(i, out GuQinActivityTabData value))
						{
							guQinActivityMainViewToggleItem.Refresh(value);
							guQinActivityMainViewToggleItem.SelectCallback = guQinActivityMainView.OnToggleSelect;
							guQinActivityMainViewToggleItem.FocusBackCallback = guQinActivityMainView.FocusBackToSelectedToggle;
							guQinActivityMainView.ToggleItems.Add(guQinActivityMainViewToggleItem);
							list.Add(guQinActivityMainViewToggleItem.CreateThenShowByActorAsync(((UActorComponent)guQinActivityMainView.GetItem(1 + i)).GetOwner()));
						}
					}
					for (int j = 0; j < 2; j++)
					{
						GuQinActivityMainViewSubToggleItem guQinActivityMainViewSubToggleItem = new GuQinActivityMainViewSubToggleItem
						{
							SelectCallback = guQinActivityMainView.OnSubToggleSelect
						};
						guQinActivityMainView.SubToggleItems.Add(guQinActivityMainViewSubToggleItem);
						list.Add(guQinActivityMainViewSubToggleItem.CreateThenShowByActorAsync(((UActorComponent)guQinActivityMainView.GetItem(8 + j)).GetOwner()));
					}
					guQinActivityMainView.FunctionalComponent = new ActivityFunctionalTypeA(null);
					list.Add(guQinActivityMainView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)guQinActivityMainView.GetItem(17)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				guQinActivityMainView.FunctionalComponent.FunctionButton?.SetFunction(guQinActivityMainView.OnGotoBtnClick);
				guQinActivityMainView.FunctionalComponent.PanelActivate?.SetTextByTextId("DirectTrainActivity_Finish");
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

	private const int ToggleCount = 4;

	private const int SubToggleCount = 2;

	private GuQinActivityData Data;

	private GuQinActivityMainViewToggleItem? CurrentSelectToggleItem;

	private GuQinActivityMainViewSubToggleItem? CurrentSelectSubToggleItem;

	private GuQinActivityTaskData CurrentTaskData;

	private PopupCaptionItem? CaptionItem;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private readonly List<GuQinActivityMainViewToggleItem> ToggleItems = new List<GuQinActivityMainViewToggleItem>();

	private readonly List<GuQinActivityMainViewSubToggleItem> SubToggleItems = new List<GuQinActivityMainViewSubToggleItem>();

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (16, new Action(OnReceivedBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		int index = 0;
		int num = -1;
		foreach (var (num3, guQinActivityTabData2) in Data.GetTabDataMap())
		{
			if (guQinActivityTabData2.GetStatus() != EGuQinActivityTabStatus.Lock)
			{
				index = num3;
			}
			foreach (GuQinActivityTaskData task in guQinActivityTabData2.TaskList)
			{
				if (task.GetStatus() == EGuQinActivityTaskStatus.Progressing)
				{
					num = num3;
				}
			}
		}
		if (num >= 0)
		{
			index = num;
		}
		ToggleItems[index].SetToggleState((EToggleState)1, fireEvent: true);
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => CurrentTaskData.Rewarded
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.ActivityViewRefreshCurrent, OnActivityRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.ActivityViewRefreshCurrent, OnActivityRefresh);
	}

	private void OnActivityRefresh(int activityId)
	{
		if (activityId != Data.Id)
		{
			return;
		}
		foreach (GuQinActivityMainViewToggleItem toggleItem in ToggleItems)
		{
			toggleItem.RefreshDisplay(toggleItem == CurrentSelectToggleItem);
		}
		GuQinActivityTabData guQinActivityTabData = CurrentSelectToggleItem?.Data;
		if (guQinActivityTabData != null)
		{
			RefreshSubToggles(guQinActivityTabData);
		}
		if (CurrentTaskData != null)
		{
			RefreshUi();
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnHelpBtnClick()
	{
		HelpController.Instance.OpenHelpById(655);
	}

	private void FocusBackToSelectedToggle()
	{
		if (Info.Instance.IsInGamepad())
		{
			GuQinActivityMainViewToggleItem currentSelectToggleItem = CurrentSelectToggleItem;
			if (currentSelectToggleItem != null)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(currentSelectToggleItem.GetRootItem(), checkDirty: true, waitListenerActive: true);
			}
		}
	}

	private void OnToggleSelect(GuQinActivityMainViewToggleItem item, GuQinActivityTabData data)
	{
		CurrentSelectToggleItem?.SetToggleState((EToggleState)0, fireEvent: true);
		CurrentSelectToggleItem = item;
		CurrentSelectSubToggleItem = null;
		int index = 0;
		for (int i = 0; i < data.TaskList.Count; i++)
		{
			SubToggleItems[i].SetToggleState((EToggleState)0, fireEvent: true);
			if (data.TaskList[i].GetStatus() > EGuQinActivityTaskStatus.Lock)
			{
				index = i;
			}
		}
		RefreshSubToggles(data);
		SubToggleItems[index].SetToggleState((EToggleState)1, fireEvent: true);
		UiViewSequence?.PlayOrReplaySequenceByName("Switch");
	}

	private void RefreshSubToggles(GuQinActivityTabData data)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < data.TaskList.Count; i++)
		{
			SubToggleItems[i].Refresh(data.TaskList[i]);
		}
		if (data.TaskList.Count < 2)
		{
			GetItem(5).SetUIActive(false);
			return;
		}
		GetItem(5).SetUIActive(true);
		GuQinActivityTask config = data.TaskList[0].GetConfig();
		int openDay = config.OpenDay;
		GetText(6).SetText(openDay.ToString(), true);
		GetText(7).SetText((openDay + 3).ToString(), true);
	}

	private void OnSubToggleSelect(GuQinActivityMainViewSubToggleItem item, GuQinActivityTaskData data)
	{
		CurrentSelectSubToggleItem?.SetToggleState((EToggleState)0, fireEvent: true);
		CurrentSelectSubToggleItem = item;
		CurrentTaskData = data;
		RefreshUi();
		UiViewSequence?.PlayOrReplaySequenceByName("Switch2");
	}

	private void RefreshUi()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		GuQinActivityTask config = CurrentTaskData.GetConfig();
		DropPackage value = RewardConfig.Instance.GetDropPackage(config.RewardId).Value;
		Dictionary<int, int> dictionary = value.DropPreview();
		List<TItem> list = new List<TItem>();
		foreach (var (itemId, count) in dictionary)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(itemId, 0), count);
			list.Add(item);
		}
		RewardLayout?.RefreshByData(list);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(10), config.Title);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(11), config.Desc);
		TrySetTextureByPath(config.BgPath, GetTexture(18));
		EGuQinActivityTaskStatus status = CurrentTaskData.GetStatus();
		GetItem(14).SetUIActive(CurrentTaskData.Rewarded);
		GetItem(15).SetUIActive(status == EGuQinActivityTaskStatus.Progressing);
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(status == EGuQinActivityTaskStatus.Completed && !CurrentTaskData.Rewarded);
		FunctionalComponent?.PanelActivate?.SetUiActive(status == EGuQinActivityTaskStatus.Completed);
		FunctionalComponent?.FunctionButton?.SetUiActive(status != EGuQinActivityTaskStatus.Completed);
		FunctionalComponent?.FunctionButton?.SetRedDotVisible(CurrentTaskData.GetIsUnlockRedDot());
	}

	private void OnReceivedBtnClick()
	{
		GuQinActivityController.Instance.RequestReward(CurrentTaskData, OnRewardSuccess);
	}

	private void OnRewardSuccess()
	{
		RefreshUi();
		RefreshRedDot();
	}

	private void OnGotoBtnClick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuQinActivityTask config = CurrentTaskData.GetConfig();
		int questId = config.QuestId;
		Data.RemoveNewQuestRedDot(CurrentTaskData.Id);
		RefreshRedDot();
		UiManager.Instance.OpenView(EUiViewName.QuestView, questId);
	}

	private void RefreshRedDot()
	{
		foreach (GuQinActivityMainViewToggleItem toggleItem in ToggleItems)
		{
			toggleItem.RefreshRedDot();
		}
		foreach (GuQinActivityMainViewSubToggleItem subToggleItem in SubToggleItems)
		{
			subToggleItem.RefreshRedDot();
		}
		FunctionalComponent?.FunctionButton?.SetRedDotVisible(CurrentTaskData.GetIsUnlockRedDot());
	}
}
