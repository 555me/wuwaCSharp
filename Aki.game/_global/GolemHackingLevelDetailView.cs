using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GolemHackingLevelDetailView(UiViewInfo info) : UiViewBase(info)
{
	private enum EDefine
	{
		CaptionItem,
		PanelEasy,
		PanelHard,
		TxtLevelCode,
		TxtName,
		TxtHardModelTitle,
		TxtDesc,
		RewardItem,
		Btn,
		LockItem,
		RedDotItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GolemHackingLevelDetailView _003C_003E4__this;

		private GolemHackingLevelGroupInfo _003Cparam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Invalid comparison between Unknown and I4
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GolemHackingLevelDetailView CS_0024_003C_003E8__locals25 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cparam_003E5__2 = (GolemHackingLevelGroupInfo)CS_0024_003C_003E8__locals25.OpenParam;
					CS_0024_003C_003E8__locals25.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals25.GetItem(0));
					CS_0024_003C_003E8__locals25.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals25.CloseMe();
					});
					CS_0024_003C_003E8__locals25.CaptionItem.SetHelpCallBack(() =>
					{
						HelpController.Instance.OpenHelpById(576);
					});
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals25.EasyItem = new GolemHackingLevelDetailToggle(_003Cparam_003E5__2.LevelGroup[0]);
					CS_0024_003C_003E8__locals25.EasyItem.OnClickedCallback = CS_0024_003C_003E8__locals25.OnClickedToggle;
					list.Add(CS_0024_003C_003E8__locals25.EasyItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals25.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals25.HardItem = new GolemHackingLevelDetailToggleHard(_003Cparam_003E5__2.LevelGroup[1]);
					CS_0024_003C_003E8__locals25.HardItem.OnClickedCallback = CS_0024_003C_003E8__locals25.OnClickedToggle;
					list.Add(CS_0024_003C_003E8__locals25.HardItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals25.GetItem(2)).GetOwner()));
					UUIItem item = CS_0024_003C_003E8__locals25.GetItem(7);
					CS_0024_003C_003E8__locals25.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					list.Add(CS_0024_003C_003E8__locals25.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					CS_0024_003C_003E8__locals25.RewardListComponent.InitGridLayout(CS_0024_003C_003E8__locals25.InitCommonGridItem);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals25.RewardListComponent.SetTitleByTextId("CollectActivity_reward");
				CS_0024_003C_003E8__locals25.SequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals25.GetRootItem());
				GolemHackingLevelInfo levelInfo = GolemHackingController.Instance.GetActivityData().GetLevelInfo(_003Cparam_003E5__2.LevelGroup[1]);
				CS_0024_003C_003E8__locals25.NeedRefreshAfterPlay = (int)levelInfo.State == 1;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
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

	protected PopupCaptionItem CaptionItem;

	protected GolemHackingLevelDetailToggle EasyItem;

	protected GolemHackingLevelDetailToggleHard HardItem;

	protected int CurLevelId;

	protected int[] CurLevelConfigId = Array.Empty<int>();

	protected bool IsInitShow = true;

	protected bool IsHardMode;

	protected bool NeedRefreshAfterPlay = true;

	protected LevelSequencePlayer? SequencePlayer;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickedBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		bool flag = EasyItem.RefreshState();
		HardItem.RefreshState();
		if (NeedRefreshAfterPlay)
		{
			EasyItem.SetSelected(!flag);
			HardItem.SetSelected(flag);
			if (flag)
			{
				HardItem.SetFocusGamepad();
			}
		}
		else if (IsInitShow)
		{
			IsInitShow = false;
			EasyItem.SetSelected(selected: true);
			HardItem.SetSelected(selected: false);
		}
		if (CurLevelId != 0)
		{
			OnClickedToggle(CurLevelId, IsHardMode);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnCloseRewardView, (Action)OnCloseRewardView);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCloseRewardView, (Action)OnCloseRewardView);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	private CommonItemSmallItemGrid InitCommonGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = CheckLevelFinished
		};
	}

	private bool CheckLevelFinished(TItem data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		return (int)GolemHackingController.Instance.GetActivityData().GetLevelInfo(CurLevelId).State == 2;
	}

	private void OnClickedBtn()
	{
		if (!GolemHackingController.Instance.GetActivityData().CheckIfInOpenTime())
		{
			GolemHackingController.Instance.CloseActivityView(new HashSet<int>(), force: true);
		}
		else
		{
			GolemHackingController.Instance.OpenGameplayView(new List<int>(CurLevelConfigId), OnGameplayEnd, isMainLevel: false, OpenLogReport);
		}
	}

	private void OpenLogReport(bool success, int _)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		GolemHackingController.Instance.IsActivityOpen = true;
		int activityOpenTime = (int)TimeUtil.Instance.GetServerTime();
		GolemHackingController.Instance.ActivityOpenTime = activityOpenTime;
		GolemHackingController.Instance.CacheLevelId = CurLevelId;
		GolemHackingController.Instance.CacheHardMode = IsHardMode;
		GolemHackingStartEvent golemHackingStartEvent = new GolemHackingStartEvent();
		golemHackingStartEvent.i_id = CurLevelId;
		golemHackingStartEvent.i_type = ((!IsHardMode) ? 1 : 2);
		golemHackingStartEvent.s_trace_id = activityOpenTime.ToString();
		bool flag = (int)GolemHackingController.Instance.GetActivityData().GetLevelInfo(CurLevelId).State == 2;
		golemHackingStartEvent.i_first_pass = ((!flag) ? 1 : 0);
		LogReportController.Instance.LogReport(golemHackingStartEvent);
	}

	private void OnCloseRewardView()
	{
		if (!NeedRefreshAfterPlay)
		{
			return;
		}
		EventSystem.Instance.Emit(EEventName.OnGolemHackingLevelStateUpdate);
		if (IsHardMode)
		{
			GolemHackingController.Instance.CacheRewardFocus = true;
			CloseMe();
			return;
		}
		bool flag = EasyItem.RefreshState();
		HardItem.RefreshState();
		EasyItem.SetSelected(!flag);
		HardItem.SetSelected(flag);
		if (flag)
		{
			HardItem.SetFocusGamepad();
		}
	}

	private void OnClickedToggle(int levelId, bool isHard)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		IsHardMode = isHard;
		GolemHackingLevelInfo levelInfo = GolemHackingController.Instance.GetActivityData().GetLevelInfo(levelId);
		NeedRefreshAfterPlay = (int)levelInfo.State == 1;
		bool flag = (int)levelInfo.State == 0;
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag);
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		CurLevelId = levelId;
		GolemCrack value = ConfigGolemCrackById.GetConfig(levelId, true).Value;
		int[] array = new int[value.ConfigIdsLength];
		for (int i = 0; i < value.ConfigIdsLength; i++)
		{
			array[i] = value.ConfigIds(i);
		}
		CurLevelConfigId = array;
		string text = ((levelId >= 10) ? $"{levelId}" : $"0{levelId}");
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			text3.ShowTextNew(value.Title);
		}
		UUIText? text4 = GetText(6);
		if (text4 != null)
		{
			text4.ShowTextNew(value.Desc);
		}
		UUIText? text5 = GetText(5);
		if (text5 != null)
		{
			((UUIItem)text5).SetUIActive(true);
		}
		string text6 = (isHard ? "PrefabTextItem_3863107273_Text" : "PrefabTextItem_126203885_Text");
		UUIText? text7 = GetText(5);
		if (text7 != null)
		{
			text7.ShowTextNew(text6);
		}
		if (EasyItem.LevelId != levelId)
		{
			EasyItem.SetSelected(selected: false);
		}
		else
		{
			HardItem.SetSelected(selected: false);
		}
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(value.DropId);
		RewardListComponent.RefreshItemLayout(dropPackagePreviewItemList);
		GolemHackingActivityData activityData = GolemHackingController.Instance.GetActivityData();
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(activityData.CheckLevelRedDot(levelId));
		}
		DoAnimLogic();
	}

	protected void DoAnimLogic()
	{
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence("Switch_ToRed"))
		{
			SequencePlayer?.StopSequenceByKey("Switch_ToRed");
		}
		LevelSequencePlayer? sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.IsPlayingSequence("Switch_ToBlue"))
		{
			SequencePlayer?.StopSequenceByKey("Switch_ToBlue");
		}
		string sequenceName = (IsHardMode ? "Switch_ToRed" : "Switch_ToBlue");
		SequencePlayer?.PlayOrReplaySequenceByName(sequenceName);
	}

	private void OnGameplayEnd(bool isSuccess)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		GolemHackingController.Instance.IsActivityOpen = false;
		if (GolemHackingController.Instance.GetActivityData().CheckIfInOpenTime() && isSuccess)
		{
			UniTaskExtensions.Forget<bool>(GolemHackingController.Instance.RequestGolemCrackUpdate(CurLevelId));
		}
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		GolemHackingController.Instance.CloseActivityView(closeActivities);
	}
}
