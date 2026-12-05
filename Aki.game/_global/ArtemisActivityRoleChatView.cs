using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ArtemisActivityRoleChatView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int ArtisticText1 = 1;

		public const int ArtisticText2 = 2;

		public const int DaysScroll = 3;

		public const int DaysItem = 4;

		public const int DialogBoxParent = 5;

		public const int PlaneTexture = 6;

		public const int TitleText = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisActivityRoleChatView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisActivityRoleChatView artemisActivityRoleChatView = _003C_003E4__this;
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
						goto IL_0165;
					}
					AUIBaseActor? rootActor = artemisActivityRoleChatView.RootActor;
					if (rootActor != null)
					{
						rootActor.OnSequencePlayEvent.Bind((Action<string, string>)artemisActivityRoleChatView.OnPlaySequenceEvent);
					}
					if (artemisActivityRoleChatView.OpenParam is ArtemisActivityRoleChatViewParams artemisActivityRoleChatViewParams)
					{
						artemisActivityRoleChatView.ArtemisData = artemisActivityRoleChatViewParams.Data;
						ArtemisActivityController.Instance.CurrentDayIndex = artemisActivityRoleChatViewParams.DefaultIndex;
					}
					artemisActivityRoleChatView.InitCaption();
					artemisActivityRoleChatView.InitDaysScrollView();
					UUIText? text = artemisActivityRoleChatView.GetText(7);
					if (text != null)
					{
						text.ShowTextNew("Activity_ArtemisChatRewardTips");
					}
					val2 = ((UiPanelBase)artemisActivityRoleChatView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				artemisActivityRoleChatView.DialoguePanel = new ArtemisDialogueBoxPanel();
				AActor owner = ((UActorComponent)artemisActivityRoleChatView.GetItem(5)).GetOwner();
				val2 = artemisActivityRoleChatView.DialoguePanel.CreateThenShowByActorAsync(owner);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0165;
				IL_0165:
				val.GetResult();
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

	protected ArtemisActivityData ArtemisData;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<ArtemisDaysItem, IArtemisDayItemData>? DaysScroll;

	private ArtemisDialogueBoxPanel? DialoguePanel;

	private bool WaitFixedFinish;

	public ArtemisActivityRoleChatView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIArtText)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIText))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnArtemisStateRefresh, (Action)OnStateRefresh);
		EventSystem.Instance.Add(EEventName.OnCloseRewardView, (Action)OnCloseRewardView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnArtemisStateRefresh, (Action)OnStateRefresh);
		EventSystem.Instance.Remove(EEventName.OnCloseRewardView, (Action)OnCloseRewardView);
	}

	private void OnStateRefresh()
	{
		UpdateShowDayContent(ArtemisActivityController.Instance.CurrentDayIndex);
		RefreshDayTabsState();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshDays();
		UpdateShowDayContent(ArtemisActivityController.Instance.CurrentDayIndex);
		SetCurrentContentBg(ArtemisActivityController.Instance.CurrentDayIndex + 1);
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Dele_M")
		{
			UiLayer.Instance.SetShowMaskLayer(EUiViewName.ArtemisActivityRoleChatView, show: false);
		}
	}

	private void InitCaption()
	{
		UUIItem item = GetItem(0);
		if (item != null)
		{
			CaptionItem = new PopupCaptionItem(item);
			CaptionItem.SetCloseCallBack(() =>
			{
				CloseMe();
			});
			CaptionItem.SetTitle(ArtemisData.GetTitle());
		}
	}

	private void InitDaysScrollView()
	{
		if (DaysScroll == null)
		{
			UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
			if (scrollViewWithScrollbar != null)
			{
				DaysScroll = new GenericScrollViewNew<ArtemisDaysItem, IArtemisDayItemData>(scrollViewWithScrollbar, CreateDaysItem);
			}
		}
	}

	private ArtemisDaysItem CreateDaysItem()
	{
		ArtemisDaysItem artemisDaysItem = new ArtemisDaysItem();
		artemisDaysItem.SetClickCallback(OnDayItemClick);
		return artemisDaysItem;
	}

	private void RefreshDays()
	{
		RefreshDayTabsState();
	}

	private void RefreshDayTabsState()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Artemis> readOnlyList = ArtemisActivityConfig.Instance?.GetArtemisGroupByActivityId(ArtemisData.GetCacheActivityId);
		if (readOnlyList == null || readOnlyList.Count == 0 || DaysScroll == null)
		{
			return;
		}
		List<IArtemisDayItemData> list = new List<IArtemisDayItemData>();
		foreach (Artemis item2 in readOnlyList)
		{
			Artemis current = item2;
			ArtemisDayItemData item = new ArtemisDayItemData
			{
				Index = current.OpenDay,
				State = ArtemisData?.GetArtemisStatus(current.OpenDay)
			};
			list.Add(item);
		}
		DaysScroll?.RefreshByData(list, () =>
		{
			UUIItem val = DaysScroll?.GetItemByIndex(ArtemisActivityController.Instance.CurrentDayIndex);
			if (val != null)
			{
				DaysScroll?.LateScrollTo(val);
			}
		});
	}

	private void OnDayItemClick(int index)
	{
		if (CheckUnlockDayItem(index))
		{
			if (ArtemisActivityController.Instance.CurrentDayIndex != index)
			{
				ArtemisActivityController.Instance.CurrentDayIndex = index;
				UpdateShowDayContent(index);
				SetCurrentContentBg(index + 1);
			}
			RefreshDayTabsState();
		}
	}

	private void SetCurrentContentBg(int index)
	{
		string path = UiResourceConfig.Instance?.GetResourcePath($"T_ChatBallBg_{index}");
		TrySetTextureByPath(path, GetTexture(6));
	}

	private bool CheckUnlockDayItem(int index)
	{
		if (ArtemisData?.GetArtemisStatus(index) != EArtemisState.Lock)
		{
			return true;
		}
		int num = ArtemisData?.GetUnlockIndex ?? 0;
		int num2 = ArtemisData?.GetRewardedIndex ?? 0;
		if (index > num2 && index < num)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Activity_ArtemisChatLockedTips_1", (string)null);
			ScrollingTipsController.Instance.ShowTipsByText(localTextNew);
			return false;
		}
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew("Activity_ArtemisChatLockedTips_2", (string)null);
		ScrollingTipsController.Instance.ShowTipsByText(localTextNew2);
		return false;
	}

	private void UpdateShowDayContent(int index)
	{
		DaysScroll?.SelectGridProxy(index);
		SwitchChatContent(index);
		SetUnlockDayLogEvent();
	}

	private void SwitchChatContent(int index)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		if (index < 0)
		{
			return;
		}
		SetTitleCurrentDayIndex();
		EArtemisState? eArtemisState = ArtemisData?.GetArtemisStatus(index);
		if (!eArtemisState.HasValue)
		{
			return;
		}
		switch (eArtemisState.GetValueOrDefault())
		{
		case EArtemisState.Unlock:
		{
			DialoguePanel?.SetShowRewardItems(isShow: false);
			DialoguePanel?.ScrollToTop(isTop: true);
			ShowDialogue(isLockStatus: true, isShowEffect: true, ArtemisData?.GetCacheActivityId ?? 0, index);
			if (WaitFixedFinish)
			{
				break;
			}
			WaitFixedFinish = true;
			int value2 = ConfigCommonParamById.GetIntConfig("ArtemisWaitFixedTime").Value;
			if (!UiManager.Instance.IsViewOpen(EUiViewName.ArtemisActivityCertificationView))
			{
				UiLayer.Instance.SetShowMaskLayer(EUiViewName.ArtemisActivityRoleChatView, show: true);
				TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
				{
					UiLayer.Instance.SetShowMaskLayer(EUiViewName.ArtemisActivityRoleChatView, show: false);
					ArtemisActivityCertificationViewParams param = new ArtemisActivityCertificationViewParams
					{
						IsPlayFixedDone = false,
						Callback = FinishCertificationView
					};
					UiManager.Instance.OpenView(EUiViewName.ArtemisActivityCertificationView, param);
				}), (float)(value2 * 1000), (Stat)null, (string)null, true, 1f);
			}
			break;
		}
		case EArtemisState.Rewarded:
		{
			DialoguePanel?.SetShowRewardItems(isShow: true);
			Nullable artemisByActivityIdAndDay = ArtemisActivityConfig.Instance.GetArtemisByActivityIdAndDay(ArtemisData?.GetCacheActivityId ?? 0, index);
			List<TItem>? list;
			if (!artemisByActivityIdAndDay.HasValue)
			{
				list = new List<TItem>();
			}
			else
			{
				Artemis value = artemisByActivityIdAndDay.Value;
				list = GetRewardItem(value.DropId);
			}
			List<TItem> list2 = list;
			DialoguePanel?.SetRewardItems(list2 ?? new List<TItem>(), isRewarded: true);
			DialoguePanel?.ScrollToTop(isTop: false);
			ShowDialogue(isLockStatus: false, isShowEffect: false, ArtemisData?.GetCacheActivityId ?? 0, index);
			break;
		}
		}
	}

	private void FinishCertificationView()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		int currentDayIndex = ArtemisActivityController.Instance.CurrentDayIndex;
		Nullable val = ArtemisActivityConfig.Instance?.GetArtemisByActivityIdAndDay(ArtemisData.GetCacheActivityId, currentDayIndex);
		if (val.HasValue)
		{
			ArtemisQteViewParams artemisQteViewParams = new ArtemisQteViewParams();
			Artemis value = val.Value;
			artemisQteViewParams.GamePlayId = value.QteId;
			artemisQteViewParams.Index = currentDayIndex;
			artemisQteViewParams.CallBack = FinishFixed;
			ArtemisQteViewParams param = artemisQteViewParams;
			UiManager.Instance.OpenView(EUiViewName.ArtemisQteView, param, (bool _, int _) =>
			{
				UiManager.Instance.CloseView(EUiViewName.ArtemisActivityCertificationView);
			});
		}
	}

	private void FinishFixed()
	{
		ArtemisActivityCertificationViewParams param = new ArtemisActivityCertificationViewParams
		{
			Callback = FinishFixedSuccess,
			IsPlayFixedDone = true
		};
		UiManager.Instance.OpenView(EUiViewName.ArtemisActivityCertificationView, param);
	}

	private void FinishFixedSuccess()
	{
		int currentDayIndex = ArtemisActivityController.Instance.CurrentDayIndex;
		ArtemisDaysItem artemisDaysItem = DaysScroll?.GetScrollItemByIndex(currentDayIndex);
		if (artemisDaysItem != null)
		{
			artemisDaysItem?.LoadMaterial(loadMaterial: false);
		}
		ArtemisActivityController.Instance.RequestArtemisStatus(ArtemisData, currentDayIndex + 1, (bool isError) =>
		{
			WaitFixedFinish = false;
			if (isError)
			{
				CloseMe();
			}
		});
	}

	private void OnCloseRewardView()
	{
		PlaySequence("Fix_Done");
		DialoguePanel?.PlayFixDoneSequence();
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.ArtemisActivityRoleChatView, show: true);
	}

	private void SetTitleCurrentDayIndex()
	{
		UUIArtText? artText = GetArtText(1);
		if (artText != null)
		{
			artText.SetText($"0{ArtemisActivityController.Instance.CurrentDayIndex + 1}");
		}
		IReadOnlyList<Artemis> readOnlyList = ArtemisActivityConfig.Instance?.GetArtemisGroupByActivityId(ArtemisData.GetCacheActivityId);
		UUIArtText? artText2 = GetArtText(2);
		if (artText2 != null)
		{
			artText2.SetText($"/0{readOnlyList?.Count ?? 0}");
		}
	}

	public List<TItem>? GetRewardItem(int dropId)
	{
		if (dropId == 0)
		{
			return new List<TItem>();
		}
		List<TItem> list = RewardConfig.Instance?.GetDropPackagePreviewItemList(dropId);
		if (list == null || list.Count == 0)
		{
			return new List<TItem>();
		}
		return list;
	}

	private void SetDialogueUiActive(bool isShow)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
	}

	private void ShowDialogue(bool isLockStatus, bool isShowEffect, int activityId, int index)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SetDialogueUiActive(isShow: true);
		Nullable val = ArtemisActivityConfig.Instance?.GetArtemisByActivityIdAndDay(activityId, index);
		object obj;
		if (!val.HasValue)
		{
			obj = Array.Empty<int>();
		}
		else
		{
			Artemis value = val.Value;
			obj = value.GetChatIdsArray() ?? Array.Empty<int>();
		}
		int[] ids = (int[])obj;
		DialoguePanel?.ShowDialogue(ids, isLockStatus, isShowEffect);
	}

	private void SetUnlockDayLogEvent()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ArtemisActivityConfig.Instance?.GetArtemisByActivityIdAndDay(ArtemisData.GetCacheActivityId, ArtemisActivityController.Instance.CurrentDayIndex);
		if (!val.HasValue)
		{
			return;
		}
		int getCacheActivityId = ArtemisData.GetCacheActivityId;
		Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.FirstUnlockArtemisDayMap) ?? new Dictionary<int, int>();
		Artemis value2;
		if (dictionary.TryGetValue(getCacheActivityId, out var value))
		{
			int num = value;
			value2 = val.Value;
			if (num >= value2.Id)
			{
				return;
			}
		}
		value2 = val.Value;
		dictionary[getCacheActivityId] = value2.Id;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.FirstUnlockArtemisDayMap, dictionary);
		ArtemisLevelUnlockLogEvent artemisLevelUnlockLogEvent = new ArtemisLevelUnlockLogEvent();
		value2 = val.Value;
		artemisLevelUnlockLogEvent.i_id = value2.Id;
		LogReportController.Instance.LogReport(artemisLevelUnlockLogEvent);
	}
}
