using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal.View;

public class RegionalTerminalOverviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public static class EComponents
	{
		public const int CaptionItem = 0;

		public const int GroupScrollView = 1;

		public const int GroupItem = 2;

		public const int RightGameplayItem = 3;

		public const int TxtDesc = 4;

		public const int PinPanel = 5;

		public const int TxtPin = 6;

		public const int TogglePin = 7;

		public const int PanelLock = 8;

		public const int BtnConfirm = 9;

		public const int RewardPanel = 10;

		public const int RewardScroll = 11;

		public const int RewardItem = 12;
	}

	public static class ESequenceName
	{
		public const string Start = "Start";

		public const string Switch = "Switch";
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitGroupList_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RegionalTerminalOverviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RegionalTerminalOverviewView regionalTerminalOverviewView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<RegionalTerminalGroupData> list = new List<RegionalTerminalGroupData>();
					Dictionary<int, RegionalTerminalGroupData>.ValueCollection.Enumerator enumerator = RegionalTerminalModel.Instance.GroupDataMap.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RegionalTerminalGroupData current = enumerator.Current;
							if (current.IsAvailableShow())
							{
								list.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					list.Sort(regionalTerminalOverviewView.SortGroupData);
					int num2 = ((regionalTerminalOverviewView.OpenParam is RegionalTerminalViewParams regionalTerminalViewParams) ? regionalTerminalViewParams.GameplayId : 0);
					if (num2 == 0)
					{
						List<RegionalTerminalGameplayData> list2 = new List<RegionalTerminalGameplayData>();
						List<RegionalTerminalGameplayData>.Enumerator enumerator2 = list[0].GameplayDataList.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								RegionalTerminalGameplayData current2 = enumerator2.Current;
								if (current2.GetShowState())
								{
									list2.Add(current2);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						list2.Sort(RegionalTerminalModel.Instance.SortGameplayData);
						num2 = list2[0].Id;
					}
					regionalTerminalOverviewView.CurrentSelectGameplayData = RegionalTerminalModel.Instance.GameplayDataMap.GetValueOrDefault(num2);
					UniTask val = regionalTerminalOverviewView.AreaScrollView.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitGroupList_003Ed__19>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RegionalTerminalOverviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RegionalTerminalOverviewView CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_023a;
					}
					CS_0024_003C_003E8__locals26.AreaScrollView = new GenericScrollViewNew<RegionalTerminalGroupItem, RegionalTerminalGroupData>(CS_0024_003C_003E8__locals26.GetScrollViewWithScrollbar(1), CS_0024_003C_003E8__locals26.CreateGroupItem, null, isRefreshAsync: true);
					CS_0024_003C_003E8__locals26.InitPinToggle();
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals26.CaptionItem = new PopupCaptionItem();
					list.Add(CS_0024_003C_003E8__locals26.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals26.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals26.CloseMe();
					});
					CS_0024_003C_003E8__locals26.GameplayItem = new RegionalTerminalGameplayItem();
					CS_0024_003C_003E8__locals26.GameplayItem.EnableRedDot = false;
					CS_0024_003C_003E8__locals26.GameplayItem.IsToggleSelectOn = (RegionalTerminalGameplayData _) => true;
					list.Add(CS_0024_003C_003E8__locals26.GameplayItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(3)).GetOwner()));
					CS_0024_003C_003E8__locals26.PanelLock = new FunctionalPanelConditionLock();
					list.Add(CS_0024_003C_003E8__locals26.PanelLock.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(8)).GetOwner()));
					CS_0024_003C_003E8__locals26.ButtonItem = new ButtonItem();
					CS_0024_003C_003E8__locals26.ButtonItem.SetFunction(CS_0024_003C_003E8__locals26.OnClickButton);
					list.Add(CS_0024_003C_003E8__locals26.ButtonItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(9)).GetOwner()));
					CS_0024_003C_003E8__locals26.RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(CS_0024_003C_003E8__locals26.GetScrollViewWithScrollbar(11), () => new CommonItemSmallItemGrid());
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = CS_0024_003C_003E8__locals26.InitGroupList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_023a;
				IL_023a:
				val.GetResult();
				CS_0024_003C_003E8__locals26.InitScroll();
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

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<RegionalTerminalGroupItem, RegionalTerminalGroupData>? AreaScrollView;

	private RegionalTerminalGameplayItem? GameplayItem;

	private FunctionalPanelConditionLock? PanelLock;

	private ButtonItem? ButtonItem;

	private ERedDotName? RedDotName;

	private int RedDotId;

	private RegionalTerminalGameplayData? CurrentSelectGameplayData;

	private readonly int PinMaxCount = ConfigCommonParamById.GetIntConfig("AreaTerminalPinMaxCount").GetValueOrDefault();

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 13;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeShow()
	{
		foreach (RegionalTerminalGroupItem scrollItem in AreaScrollView.GetScrollItemList())
		{
			scrollItem.RefreshFunctional();
		}
		RefreshSelectGameplayData();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, bool>(EEventName.RegionalTerminalGameplayPinUpdate, OnGameplayPinUpdate);
		EventSystem.Instance.Add(EEventName.PlaySequenceEventByStringParam, (Delegate)new Action<string>(OnPlaySequenceEventByStringParam));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RegionalTerminalGameplayPinUpdate, (Delegate)new Action<int, bool>(OnGameplayPinUpdate));
		EventSystem.Instance.Remove(EEventName.PlaySequenceEventByStringParam, (Delegate)new Action<string>(OnPlaySequenceEventByStringParam));
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	[AsyncStateMachine(typeof(_003CInitGroupList_003Ed__19))]
	private UniTask InitGroupList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitGroupList_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitGroupList_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitScroll()
	{
		UUIItem val = AreaScrollView.GetScrollItemByKey(CurrentSelectGameplayData.GroupId)?.GetGameplayItem(CurrentSelectGameplayData.Id)?.GetRootItem();
		if (val != null)
		{
			AreaScrollView.LateScrollTo(val);
		}
	}

	private int SortGroupData(RegionalTerminalGroupData a, RegionalTerminalGroupData b)
	{
		return b.SortId - a.SortId;
	}

	private RegionalTerminalGroupItem CreateGroupItem()
	{
		return new RegionalTerminalGroupItem
		{
			OnClickToggleCallBack = OnClickGameplayItemToggle,
			IsToggleSelectOnCallBack = IsGameplayItemToggleSelectOn
		};
	}

	private void OnClickGameplayItemToggle(bool state, RegionalTerminalGameplayData data, int groupId)
	{
		if (!state)
		{
			return;
		}
		if (CurrentSelectGameplayData != null)
		{
			RegionalTerminalGroupItem scrollItemByKey = AreaScrollView.GetScrollItemByKey(CurrentSelectGameplayData.GroupId);
			if (groupId != CurrentSelectGameplayData.GroupId)
			{
				scrollItemByKey?.SetSelectOn(state: false);
			}
			scrollItemByKey?.GetGameplayItem(CurrentSelectGameplayData.Id)?.OnDeselected(fireEvent: false);
		}
		SelectGameplayItem(data, groupId);
	}

	private void SelectGameplayItem(RegionalTerminalGameplayData data, int groupId)
	{
		CurrentSelectGameplayData = data;
		RefreshSelectGameplayData();
		UiViewSequence?.PlayOrReplaySequenceByName("Switch");
	}

	private bool IsGameplayItemToggleSelectOn(RegionalTerminalGameplayData data)
	{
		return CurrentSelectGameplayData == data;
	}

	private RegionalTerminalGameplayItem? GetGameplayItem(int gameplayId)
	{
		RegionalTerminalGameplayData valueOrDefault = RegionalTerminalModel.Instance.GameplayDataMap.GetValueOrDefault(gameplayId);
		if (valueOrDefault == null)
		{
			return null;
		}
		return AreaScrollView.GetScrollItemByKey(valueOrDefault.GroupId)?.GetGameplayItem(gameplayId);
	}

	private void OnPlaySequenceEventByStringParam(string eventName)
	{
		UUIInturnAnimController val = AreaScrollView.GetGenericLayout()?.GetUiAnimController();
		if (val != null)
		{
			val.AnimName = eventName;
			val.Play("", -1, false);
		}
	}

	private void OnGameplayPinUpdate(int gameplayId, bool isPin)
	{
		RegionalTerminalGameplayData? currentSelectGameplayData = CurrentSelectGameplayData;
		if (currentSelectGameplayData != null && currentSelectGameplayData.Id == gameplayId)
		{
			RefreshGameplayItem(CurrentSelectGameplayData);
		}
		GetGameplayItem(gameplayId)?.SetPin(isPin);
	}

	private void InitPinToggle()
	{
		GetExtendToggle(7).CanExecuteChange.Bind((Func<bool>)CanExecutePinToggle);
	}

	private void OnClickTogglePin(bool isPin)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("GameplayId", CurrentSelectGameplayData.Id);
		buffer[1] = ("IsPin", isPin);
		instance.Info((ELogModule)57, (ELogAuthor)38, "[RegionalTerminal] PinGameplay", (ReadOnlySpan<(string, object)>)buffer);
		int id = CurrentSelectGameplayData.Id;
		RegionalTerminalController.Instance.RequestTerminalPinOperation(id, isPin, (bool success) =>
		{
			RegionalTerminalModel.Instance.StartPinCdTimer();
			if (success)
			{
				RefreshPin(bIngnoreAnim: false);
				string textId = (isPin ? "Terminal_Area_PinTipSuccess" : "Terminal_Area_PinTipCancel");
				ScrollingTipsController.Instance.ShowTipsByTextId(textId);
			}
		});
	}

	private bool CanExecutePinToggle()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (CurrentSelectGameplayData == null)
		{
			return false;
		}
		EToggleState toggleState = GetExtendToggle(7).GetToggleState();
		if ((int)toggleState == 0 && RegionalTerminalModel.Instance.GetPinnedGameplayIds().Count >= PinMaxCount)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Terminal_Area_PinTipMax");
			return false;
		}
		if (!RegionalTerminalModel.Instance.IsInPinCd)
		{
			OnClickTogglePin((int)toggleState == 0);
		}
		return false;
	}

	private void RefreshSelectGameplayData()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectGameplayData == null)
		{
			return;
		}
		CurrentSelectGameplayData.OnSelected();
		RefreshGameplayItem(CurrentSelectGameplayData);
		AreaScrollView.GetScrollItemByKey(CurrentSelectGameplayData.GroupId)?.SetSelectOn(state: true);
		bool lockState = CurrentSelectGameplayData.GetLockState();
		Nullable areaTerminalByGameplayId = RegionalTerminalConfig.Instance.GetAreaTerminalByGameplayId(CurrentSelectGameplayData.Id);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		AreaTerminal value = areaTerminalByGameplayId.Value;
		instance.SetLocalTextNew(text, value.Desc);
		RefreshRewardPreview();
		RefreshPin(bIngnoreAnim: true);
		GetItem(5).SetUIActive(!lockState);
		IRegionalTerminalViewParams viewParams = CurrentSelectGameplayData.GetViewParams();
		PanelLock.SetUiActive(viewParams.ShowLockPanel);
		if (viewParams.ShowLockPanel)
		{
			if (viewParams.LockClickFunc != null)
			{
				PanelLock.ButtonCallBack = viewParams.LockClickFunc;
				PanelLock.SetButtonVisible(bVisible: true);
			}
			else
			{
				PanelLock.SetButtonVisible(bVisible: false);
			}
			if (!string.IsNullOrEmpty(viewParams.LockTxtId))
			{
				PanelLock.SetTextByTextId(viewParams.LockTxtId);
			}
		}
		if (!string.IsNullOrEmpty(viewParams.ButtonTxtId))
		{
			ButtonItem.SetLocalTextNew(viewParams.ButtonTxtId);
		}
		ButtonItem.SetUiActive(viewParams.ShowButton);
		BindRedDot();
	}

	private void RefreshRewardPreview()
	{
		if (CurrentSelectGameplayData == null)
		{
			return;
		}
		List<TItem> rewardPreviewList = CurrentSelectGameplayData.GetRewardPreviewList();
		bool flag = rewardPreviewList != null && rewardPreviewList.Count > 0;
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		RewardScrollView?.RefreshByData(rewardPreviewList, () =>
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(11);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(1f);
			}
		});
	}

	private void RefreshPin(bool bIngnoreAnim)
	{
		bool flag = RegionalTerminalModel.Instance.IsGameplayPin(CurrentSelectGameplayData.Id);
		GetExtendToggle(7).SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, bIngnoreAnim);
		if (!bIngnoreAnim)
		{
			AudioSystem.Instance.PostEvent("play_ui_ia_com_tab_click");
		}
		int count = RegionalTerminalModel.Instance.GetPinnedGameplayIds().Count;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "Terminal_Area_PinText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { count, PinMaxCount }));
	}

	private void RefreshGameplayItem(RegionalTerminalGameplayData data)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		GameplayItem.RefreshAsync(data, isSelected: false, 0);
	}

	private void OnClickButton(int index)
	{
		if (CurrentSelectGameplayData != null)
		{
			CurrentSelectGameplayData?.TerminalFunction();
			if (CurrentSelectGameplayData.CloseTerminalWhenForwarding)
			{
				CloseMe();
			}
			AreaTerminalOpenActivityLogEvent areaTerminalOpenActivityLogEvent = new AreaTerminalOpenActivityLogEvent();
			areaTerminalOpenActivityLogEvent.i_id = CurrentSelectGameplayData.Id;
			areaTerminalOpenActivityLogEvent.i_type = 2;
			LogReportController.Instance.LogReport(areaTerminalOpenActivityLogEvent);
		}
	}

	private void BindRedDot()
	{
		UnBindRedDot();
		RedDotName = CurrentSelectGameplayData.GetRedDotName();
		RedDotId = CurrentSelectGameplayData.GetRedDotId();
		if (RedDotName.HasValue)
		{
			ButtonItem.BindRedDot(RedDotName.Value, RedDotId);
		}
		else
		{
			ButtonItem.SetRedDotVisible(CurrentSelectGameplayData.GetRedDotState());
		}
	}

	private void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			ButtonItem.UnBindGivenUid(RedDotId);
			RedDotId = 0;
			RedDotName = null;
		}
	}
}
