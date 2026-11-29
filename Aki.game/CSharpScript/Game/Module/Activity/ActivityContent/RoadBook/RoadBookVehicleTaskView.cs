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

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class RoadBookVehicleTaskView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoadBookVehicleTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoadBookVehicleTaskView CS_0024_003C_003E8__locals17 = _003C_003E4__this;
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
						goto IL_017d;
					}
					CS_0024_003C_003E8__locals17.ActivityBaseData = CS_0024_003C_003E8__locals17.OpenParam as ActivityRoadBookData;
					CS_0024_003C_003E8__locals17.MenuScroll = new GenericScrollViewNew<TabGroupGridItem, ITabGroupData>(CS_0024_003C_003E8__locals17.GetScrollViewWithScrollbar(1), CS_0024_003C_003E8__locals17.OnCreateMenuItem, null, isRefreshAsync: true);
					CS_0024_003C_003E8__locals17.TaskScroll = new GenericScrollViewNew<MotorChallengeItem, ActivityTaskData>(CS_0024_003C_003E8__locals17.GetScrollViewWithScrollbar(3), CS_0024_003C_003E8__locals17.OnCreateTaskItem);
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals17.CaptionComponent = new PopupCaptionItem();
					CS_0024_003C_003E8__locals17.CaptionComponent.SetHelpCallBack(CS_0024_003C_003E8__locals17.OnClickHelpBtn);
					list.Add(CS_0024_003C_003E8__locals17.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals17.CaptionComponent.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals17.CloseMe();
					});
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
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
				val2 = CS_0024_003C_003E8__locals17.RefreshTabGroup();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_017d;
				IL_017d:
				val.GetResult();
				CS_0024_003C_003E8__locals17.MenuScroll.GetScrollItemByIndex(0)?.SelectFirstTab();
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
	private struct _003CRefreshTabGroup_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoadBookVehicleTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoadBookVehicleTaskView roadBookVehicleTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<MotorChallengePlayData> allMotorTabData = roadBookVehicleTaskView.ActivityBaseData.GetAllMotorTabData();
					Dictionary<int, List<MotorChallengePlayData>> dictionary = new Dictionary<int, List<MotorChallengePlayData>>();
					List<MotorChallengePlayData>.Enumerator enumerator = allMotorTabData.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							MotorChallengePlayData current = enumerator.Current;
							int classId = current.ClassId;
							if (!dictionary.ContainsKey(classId))
							{
								dictionary[classId] = new List<MotorChallengePlayData>();
							}
							dictionary[classId].Add(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<ITabGroupData> list = new List<ITabGroupData>();
					RoadBookConfig activityConfig = roadBookVehicleTaskView.ActivityBaseData.GetActivityConfig();
					Dictionary<int, List<MotorChallengePlayData>>.Enumerator enumerator2 = dictionary.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<int, List<MotorChallengePlayData>> current2 = enumerator2.Current;
							List<MotorChallengePlayData> value = current2.Value;
							int key = current2.Key;
							value.Sort((MotorChallengePlayData a, MotorChallengePlayData b) => (a.IsFinished != b.IsFinished) ? (a.IsFinished ? 1 : (-1)) : (a.TabIndex - b.TabIndex));
							TabGroupData tabGroupData = new TabGroupData
							{
								TabDataList = value
							};
							DicIntString value2 = activityConfig.VehicleClassificationName(key).Value;
							tabGroupData.GroupTitleId = value2.Value;
							list.Add(tabGroupData);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = roadBookVehicleTaskView.MenuScroll.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabGroup_003Ed__17>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionComponent;

	private ActivityRoadBookData ActivityBaseData;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private GenericScrollViewNew<TabGroupGridItem, ITabGroupData> MenuScroll;

	private GenericScrollViewNew<MotorChallengeItem, ActivityTaskData> TaskScroll;

	private int SelectedTabIndex = -1;

	private MenuTabToggleItem? SelectChildToggle;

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
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnClickBtnJump)) };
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoadBookMotorRefresh, (Action)OnRoadBookMotorRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoadBookMotorRefresh, (Action)OnRoadBookMotorRefresh);
	}

	private void OnRoadBookMotorRefresh()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		MotorChallengePlayData tabData = ActivityBaseData.GetAllMotorTabData()[SelectedTabIndex];
		UniTaskExtensions.Forget(RefreshTabGroup());
		RefreshContent(tabData);
	}

	private TabGroupGridItem OnCreateMenuItem()
	{
		return new TabGroupGridItem
		{
			OnChildToggleCallback = OnClickChildToggle
		};
	}

	private MotorChallengeItem OnCreateTaskItem()
	{
		MotorChallengeItem motorChallengeItem = new MotorChallengeItem(ActivityBaseData);
		motorChallengeItem.SetClickRewardCb(OnClickRewardCb);
		return motorChallengeItem;
	}

	private void OnClickRewardCb()
	{
		MotorChallengePlayData motorChallengePlayData = ActivityBaseData.GetAllMotorTabData()[SelectedTabIndex];
		List<int> list = new List<int>();
		foreach (ActivityTaskData motorItemData in ActivityBaseData.GetMotorItemDataList(motorChallengePlayData.RewardIds))
		{
			if (motorItemData.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(motorItemData.Id);
			}
		}
		ActivityRoadBookController.Instance.RequestMultiTakeMotorChallengeReward(list.ToArray());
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
			if (tabData.IsUnlock && !ActivityBaseData.SaveFirstCheckRedDotState(ERoadBookSaveFlag.MotorChallengeNewUnlock, tabData.TabIndex))
			{
				tabItem.SetItemNewVisible(bVisible: false);
			}
			RefreshContent(tabData);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTabGroup_003Ed__17))]
	private UniTask RefreshTabGroup()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabGroup_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabGroup_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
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
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HelpController instance = HelpController.Instance;
		Activity value = ActivityBaseData.LocalConfig.Value;
		instance.OpenHelpById(value.HelpId);
	}
}
