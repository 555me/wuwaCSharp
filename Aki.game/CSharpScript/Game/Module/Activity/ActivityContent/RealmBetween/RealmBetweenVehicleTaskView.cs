using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class RealmBetweenVehicleTaskView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RealmBetweenVehicleTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RealmBetweenVehicleTaskView CS_0024_003C_003E8__locals23 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals23.ActivityBaseData = CS_0024_003C_003E8__locals23.OpenParam as ActivityRealmBetweenData;
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = CS_0024_003C_003E8__locals23.GetScrollViewWithScrollbar(1);
					Func<MenuTabToggleItem> gridProxyCreateFunction = CS_0024_003C_003E8__locals23.OnCreateMenuItem;
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals23.MenuScroll = new GenericScrollViewNew<MenuTabToggleItem, MotorChallengePlayData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = CS_0024_003C_003E8__locals23.GetScrollViewWithScrollbar(3);
					Func<MissionToggleItem> gridProxyCreateFunction2 = CS_0024_003C_003E8__locals23.OnCreateTaskItem;
					AActor owner2 = ((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(4)).GetOwner();
					CS_0024_003C_003E8__locals23.TaskScroll = new GenericScrollViewNew<MissionToggleItem, ActivityTaskData>(scrollViewWithScrollbar2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals23.CaptionComponent = new PopupCaptionItem();
					CS_0024_003C_003E8__locals23.CaptionComponent.SetHelpCallBack(CS_0024_003C_003E8__locals23.OnClickHelpBtn);
					list.Add(CS_0024_003C_003E8__locals23.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals23.CaptionComponent.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals23.CloseMe();
					});
					CS_0024_003C_003E8__locals23.BtnJump = new ActivityButtonItem();
					CS_0024_003C_003E8__locals23.BtnJump.SetFunction(CS_0024_003C_003E8__locals23.OnClickBtnJump);
					list.Add(CS_0024_003C_003E8__locals23.BtnJump.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(8)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals23.BtnJump.SetRedDotVisible(bVisible: false);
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

	private PopupCaptionItem? CaptionComponent;

	private ActivityRealmBetweenData ActivityBaseData;

	private GenericScrollViewNew<MenuTabToggleItem, MotorChallengePlayData> MenuScroll;

	private GenericScrollViewNew<MissionToggleItem, ActivityTaskData> TaskScroll;

	private int SelectedTabIndex = -1;

	private MenuTabToggleItem? SelectChildToggle;

	private ActivityButtonItem BtnJump;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshTabList(() =>
		{
			MenuScroll.GetScrollItemByIndex(0)?.SetIsSelect(isSelect: true, fireEvent: true);
		});
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RealmBetweenMotorRefresh, (Action)OnMotorRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RealmBetweenMotorRefresh, (Action)OnMotorRefresh);
	}

	private void OnMotorRefresh()
	{
		List<MotorChallengePlayData> allMotorTabData = ActivityBaseData.GetAllMotorTabData();
		MotorChallengePlayData motorChallengePlayData = ((SelectedTabIndex >= 0 && SelectedTabIndex < allMotorTabData.Count) ? allMotorTabData[SelectedTabIndex] : null);
		RefreshTabList();
		if (motorChallengePlayData != null)
		{
			RefreshContent(motorChallengePlayData);
		}
	}

	private MenuTabToggleItem OnCreateMenuItem()
	{
		return new MenuTabToggleItem
		{
			OnChildToggleCallback = OnClickChildToggle
		};
	}

	private MissionToggleItem OnCreateTaskItem()
	{
		MissionToggleItem missionToggleItem = new MissionToggleItem();
		missionToggleItem.SetClickRewardCb(OnClickRewardCb);
		return missionToggleItem;
	}

	private void OnClickRewardCb()
	{
		List<MotorChallengePlayData> allMotorTabData = ActivityBaseData.GetAllMotorTabData();
		if (SelectedTabIndex < 0 || SelectedTabIndex >= allMotorTabData.Count)
		{
			return;
		}
		MotorChallengePlayData motorChallengePlayData = allMotorTabData[SelectedTabIndex];
		List<int> list = new List<int>();
		foreach (ActivityTaskData motorItemData in ActivityBaseData.GetMotorItemDataList(motorChallengePlayData.RewardIds))
		{
			if (motorItemData.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(motorItemData.Id);
			}
		}
		ActivityRealmBetweenController.Instance.RequestMultiMotorChallengeReward(list.ToArray());
	}

	private void OnClickChildToggle(MotorChallengePlayData tabData, MenuTabToggleItem tabItem)
	{
		if (SelectChildToggle != null)
		{
			SelectChildToggle.SetIsSelect(isSelect: false);
		}
		SelectChildToggle = tabItem;
		SelectChildToggle.SetIsSelect(isSelect: true);
		if (SelectedTabIndex != tabData.TabIndex)
		{
			SelectedTabIndex = tabData.TabIndex;
			if (tabData.IsUnlock && !ActivityBaseData.SaveFirstCheckRedDotState(ERealmBetweenSaveFlag.MotorChallengeNewUnlock, tabData.TabIndex))
			{
				tabItem.SetItemNewVisible(bVisible: false);
			}
			RefreshContent(tabData);
		}
	}

	private void RefreshTabList(Action? onComplete = null)
	{
		List<MotorChallengePlayData> list = new List<MotorChallengePlayData>(ActivityBaseData.GetAllMotorTabData());
		list.Sort((MotorChallengePlayData a, MotorChallengePlayData b) => (a.IsFinished != b.IsFinished) ? (a.IsFinished ? 1 : (-1)) : (a.TabIndex - b.TabIndex));
		MenuScroll.RefreshByData(list, onComplete);
	}

	private void RefreshContent(MotorChallengePlayData tabData)
	{
		bool isUnlock = tabData.IsUnlock;
		List<ActivityTaskData> data = (isUnlock ? ActivityBaseData.GetMotorItemDataList(tabData.RewardIds) : new List<ActivityTaskData>());
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!isUnlock);
		}
		if (!isUnlock)
		{
			UUIText? text = GetText(6);
			if (text != null)
			{
				text.ShowTextNew(ActivityBaseData.GetMotorPlayLockTips(tabData.PlayId));
			}
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(isUnlock);
		}
		TaskScroll.RefreshByData(data, null, playGridAnim: true);
	}

	private void OnClickBtnJump()
	{
		foreach (MotorChallengePlayData allMotorTabDatum in ActivityBaseData.GetAllMotorTabData())
		{
			if (allMotorTabDatum.TabIndex == SelectedTabIndex)
			{
				SkipTaskManager.RunByConfigId(allMotorTabDatum.JumpId);
				break;
			}
		}
	}

	private void OnClickHelpBtn()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityBaseData.LocalConfig.HasValue)
		{
			HelpController instance = HelpController.Instance;
			Activity value = ActivityBaseData.LocalConfig.Value;
			instance.OpenHelpById(value.HelpId);
		}
	}
}
