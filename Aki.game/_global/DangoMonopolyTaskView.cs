using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoMonopolyTaskView : DangoMonopolyViewBase
{
	private enum EChildType
	{
		BtnClose,
		ItemTabComponent,
		VLayoutReward,
		ItemReward,
		TxtCountDown,
		BtnEmpty,
		TxtTitle,
		CostContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyTaskView dangoMonopolyTaskView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIText? text;
				UUIVerticalLayout? verticalLayout;
				Func<DangoMonopolyTaskItem> gridProxyCreateFunction;
				AActor owner;
				int length;
				switch (num)
				{
				default:
					dangoMonopolyTaskView.InitDataParam();
					val2 = ((UiPanelBase)dangoMonopolyTaskView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_007e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0157;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0157:
					val.GetResult();
					text = dangoMonopolyTaskView.GetText(4);
					if (text != null)
					{
						((UUIItem)text).SetUIActive(false);
					}
					dangoMonopolyTaskView.CurrencyItemListComponent = new CommonCurrencyItemListComponent(dangoMonopolyTaskView.GetItem(7));
					val2 = dangoMonopolyTaskView.CurrencyItemListComponent.SetCurrencyItemList(new int[1] { dangoMonopolyTaskView.ActivityData.DiceItemId });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					break;
					IL_007e:
					val.GetResult();
					dangoMonopolyTaskView.TabComponent = new TabComponent<ShipTowerTeamTabItem>(dangoMonopolyTaskView.GetItem(1), dangoMonopolyTaskView.TabItemProxyCreate, dangoMonopolyTaskView.ToggleTwoTabCallBack, null);
					verticalLayout = dangoMonopolyTaskView.GetVerticalLayout(2);
					gridProxyCreateFunction = dangoMonopolyTaskView.CreateRewardItem;
					owner = ((UActorComponent)dangoMonopolyTaskView.GetItem(3)).GetOwner();
					dangoMonopolyTaskView.RewardScrollView = new GenericLayout<DangoMonopolyTaskItem, DangoMonopolyTaskData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					length = dangoMonopolyTaskView.OpenParam?.TaskList.Count ?? 2;
					val2 = dangoMonopolyTaskView.TabComponent.RefreshTabItemByLengthAsync(length);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0157;
				}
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

	private TabComponent<ShipTowerTeamTabItem>? TabComponent;

	private int CurSelectTabIndex;

	private GenericLayout<DangoMonopolyTaskItem, DangoMonopolyTaskData>? RewardScrollView;

	private TimerHandle? RefreshTimerHandle;

	private long EndTime;

	public bool IsNeedClose;

	public CommonCurrencyItemListComponent? CurrencyItemListComponent;

	public bool IsShowRemainTime;

	public new DangoMonopolyTaskViewParam? OpenParam => base.OpenParam as DangoMonopolyTaskViewParam;

	public DangoMonopolyTaskView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickClose)),
			(5, new Action(OnClickClose))
		};
	}

	private void InitDataParam()
	{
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
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.ShowTextNew("DangoMonopoly_title_4");
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EDangoMonopolyTaskUpdateType>(EEventName.DangoMonopolyTaskUpdate, EventDangoMonopolyTaskUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DangoMonopolyTaskUpdate, (Delegate)new Action<EDangoMonopolyTaskUpdateType>(EventDangoMonopolyTaskUpdate));
	}

	protected override void OnBeforeShow()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		TabFinish();
		if (IsShowRemainTime)
		{
			int num = 200;
			RefreshTimerHandle = TimerSystem.RealTimeInstance.Forever((TTimerAction)OnTimerRefresh, (float)num, 1f, (Stat)null, (string)null, true);
		}
	}

	protected override void OnAfterHide()
	{
		ClearTimer();
	}

	private void TabFinish()
	{
		Dictionary<int, ShipTowerTeamTabItem> tabItemMap = TabComponent.GetTabItemMap();
		List<IDangoMonopolyTaskTabData> list = OpenParam?.TaskList ?? new List<IDangoMonopolyTaskTabData>();
		foreach (KeyValuePair<int, ShipTowerTeamTabItem> item in tabItemMap)
		{
			int key = item.Key;
			ShipTowerTeamTabItem value = item.Value;
			if (key < list.Count)
			{
				value.UpdateNameText(list[key].TaskTypeName);
				value.UpdateRedDotVisible(GetTaskListRedDotState(key));
			}
		}
		TabComponent.SelectToggleByIndex(GetJumpTabIndex(), bIgnored: true);
	}

	public void UpdateTabRedDotState()
	{
		Dictionary<int, ShipTowerTeamTabItem> tabItemMap = TabComponent.GetTabItemMap();
		List<IDangoMonopolyTaskTabData> list = OpenParam?.TaskList ?? new List<IDangoMonopolyTaskTabData>();
		foreach (KeyValuePair<int, ShipTowerTeamTabItem> item in tabItemMap)
		{
			int key = item.Key;
			ShipTowerTeamTabItem value = item.Value;
			if (key < list.Count)
			{
				value.UpdateRedDotVisible(GetTaskListRedDotState(key));
			}
		}
	}

	public bool GetTaskListRedDotState(int index)
	{
		List<IDangoMonopolyTaskTabData> list = OpenParam?.TaskList ?? new List<IDangoMonopolyTaskTabData>();
		if (index >= list.Count)
		{
			return false;
		}
		foreach (DangoMonopolyTaskData task in list[index].TaskList)
		{
			if (task.IsCanReceive() || !ActivityData.IsTaskLooked(task.Id))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateTabRedDotStateByIndex(int index)
	{
		ShipTowerTeamTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		List<IDangoMonopolyTaskTabData> list = OpenParam?.TaskList ?? new List<IDangoMonopolyTaskTabData>();
		if (tabItemByIndex == null || index >= list.Count)
		{
			return;
		}
		foreach (DangoMonopolyTaskData task in list[index].TaskList)
		{
			if (task.IsCanReceive())
			{
				tabItemByIndex.UpdateRedDotVisible(visible: true);
				return;
			}
		}
		tabItemByIndex.UpdateRedDotVisible(visible: false);
	}

	private int GetJumpTabIndex()
	{
		if (OpenParam == null)
		{
			return 0;
		}
		int valueOrDefault = OpenParam.TaskId.GetValueOrDefault();
		ActivityDangoMonopolyData activityData = ActivityData;
		if (activityData != null && activityData.TaskIdMap.TryGetValue(valueOrDefault, out DangoMonopolyTaskData value) && value != null)
		{
			EDangoMonopolyTaskType taskType = value.TaskType;
			List<IDangoMonopolyTaskTabData> taskList = OpenParam.TaskList;
			for (int i = 0; i < taskList.Count; i++)
			{
				if (taskList[i].TaskType == taskType)
				{
					return Math.Max(i, 0);
				}
			}
		}
		List<IDangoMonopolyTaskTabData> taskList2 = OpenParam.TaskList;
		for (int j = 0; j < taskList2.Count; j++)
		{
			foreach (DangoMonopolyTaskData task in taskList2[j].TaskList)
			{
				if (task.IsCanReceive())
				{
					return Math.Max(j, 0);
				}
			}
		}
		return 0;
	}

	protected override void OnBeforeDestroy()
	{
	}

	private ShipTowerTeamTabItem TabItemProxyCreate(UUIItem? _1, int? _2)
	{
		return new ShipTowerTeamTabItem();
	}

	private void ToggleTwoTabCallBack(int index)
	{
		CurSelectTabIndex = index;
		List<IDangoMonopolyTaskTabData> list = OpenParam?.TaskList ?? new List<IDangoMonopolyTaskTabData>();
		if (index < list.Count)
		{
			IDangoMonopolyTaskTabData data = list[index];
			UpdateTaskInfo(data);
		}
	}

	private void UpdateTaskInfo(IDangoMonopolyTaskTabData data)
	{
		RewardScrollView?.RefreshByData(data.TaskList, null, playGridAnim: true);
		UpdateRemainTimeInfo(data);
		List<int> list = new List<int>();
		foreach (DangoMonopolyTaskData task in data.TaskList)
		{
			list.Add(task.Id);
		}
		ActivityDangoMonopolyData activityData = ActivityData;
		if (activityData != null && activityData.AddNewTaskIdList(list))
		{
			UpdateTabRedDotStateByIndex(CurSelectTabIndex);
		}
	}

	public void UpdateRemainTimeInfo(IDangoMonopolyTaskTabData data)
	{
		UUIText text = GetText(4);
		if (IsShowRemainTime)
		{
			EndTime = data.EndTime;
			if (text != null)
			{
				((UUIItem)text).SetUIActive(EndTime > 0);
			}
			OnTimerRefresh(0f);
			return;
		}
		switch (data.TaskType)
		{
		case EDangoMonopolyTaskType.DailyTask:
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			if (text != null)
			{
				text.ShowTextNew("DangoMonopoly_title_22");
			}
			break;
		case EDangoMonopolyTaskType.WeeklyTask:
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			if (text != null)
			{
				text.ShowTextNew("DangoMonopoly_title_23");
			}
			break;
		default:
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			break;
		}
	}

	private DangoMonopolyTaskItem CreateRewardItem()
	{
		return new DangoMonopolyTaskItem
		{
			ClickCallBack = OnClickReceive
		};
	}

	private void OnClickReceive(DangoMonopolyTaskData data)
	{
		ActivityData?.RequestReceiveTask(data.Id);
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void EventDangoMonopolyTaskUpdate(EDangoMonopolyTaskUpdateType updateType)
	{
		switch (updateType)
		{
		case EDangoMonopolyTaskUpdateType.Update:
			ToggleTwoTabCallBack(CurSelectTabIndex);
			break;
		case EDangoMonopolyTaskUpdateType.Add:
		case EDangoMonopolyTaskUpdateType.Remove:
			ShowTipClose();
			break;
		}
		UpdateTabRedDotState();
	}

	public void ShowTipClose()
	{
		if (!IsNeedClose)
		{
			IsNeedClose = true;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BattlePassTaskExpire);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap.Add(1, () =>
			{
				CloseMe();
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnTimerRefresh(float _)
	{
		if (EndTime > 0)
		{
			double remainTime = Math.Max((double)EndTime - TimeUtil.Instance.GetServerTime(), 0.0);
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(remainTime);
			UUIText text = GetText(4);
			LguiUtil.Instance.SetLocalTextNew(text, "DangoMonopoly_title_20", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText));
		}
	}

	private void ClearTimer()
	{
		if (RefreshTimerHandle != null && TimerSystem.RealTimeInstance.Has(RefreshTimerHandle))
		{
			TimerSystem.RealTimeInstance.Remove(RefreshTimerHandle);
			RefreshTimerHandle = null;
		}
	}
}
