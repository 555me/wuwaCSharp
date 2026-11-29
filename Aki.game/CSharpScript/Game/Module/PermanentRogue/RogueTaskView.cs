using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueTaskView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRolePortrait_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueTaskView rogueTaskView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fe;
				}
				List<int> taskRoleList = ActivityPermanentRogueModel.Instance.GetTaskRoleList();
				List<int> list = new List<int> { 7, 8, 9 };
				if (taskRoleList.Count == 3)
				{
					List<UniTask> list2 = new List<UniTask>();
					for (int i = 0; i < taskRoleList.Count; i++)
					{
						RogueTaskRoleItem rogueTaskRoleItem = new RogueTaskRoleItem(taskRoleList[i], bIsLock: false);
						rogueTaskView.RoleItemList.Add(rogueTaskRoleItem);
						list2.Add(rogueTaskRoleItem.CreateThenShowByActorAsync(((UActorComponent)rogueTaskView.GetItem(list[i])).GetOwner()));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRolePortrait_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00fe;
				}
				goto end_IL_000e;
				IL_00fe:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnBeforeShowAsyncImplement_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueTaskView rogueTaskView = _003C_003E4__this;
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
						goto IL_00e0;
					}
					val2 = rogueTaskView.InitRolePortrait();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__15>(ref val, ref this);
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
				val2 = rogueTaskView.TabLayout.RefreshByDataAsync(rogueTaskView.CreateTabItemDataList());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_00e0;
				IL_00e0:
				val.GetResult();
				rogueTaskView.OnClickTab(rogueTaskView.CurrentTypeIndex);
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

	protected GenericLayout<RogueTaskTabItem, RogueTaskRewardTabData>? TabLayout;

	protected int CurrentTypeIndex = 1;

	protected List<int> TabTypeList = new List<int>();

	protected GenericScrollViewNew<RogueTaskItem, RogueTaskData>? ScrollView;

	private PopupCaptionItem? CaptionItem;

	private List<RogueTaskData> DataList = new List<RogueTaskData>();

	private TimerHandle? RefreshTimer;

	private string RemainTimeText = "";

	private readonly List<RogueTaskRoleItem> RoleItemList = new List<RogueTaskRoleItem>();

	private bool TimeoutConfirm;

	private const int MAX_ROLE_COUNT = 3;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(OnClickBtnRogue)) };
	}

	protected override void OnStart()
	{
		RemainTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		RefreshTimeTitle();
		TabLayout = new GenericLayout<RogueTaskTabItem, RogueTaskRewardTabData>((UUILayoutBase)(object)GetHorizontalLayout(1), TabItemProxyCreate);
		ScrollView = new GenericScrollViewNew<RogueTaskItem, RogueTaskData>(GetScrollViewWithScrollbar(3), InitTaskItem);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickBackBtn);
		CaptionItem.SetHelpBtnActive(state: false);
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		ScrollView = null;
		TabLayout = null;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__15))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimerRefresh, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		OnTimerRefresh(0f);
	}

	protected override void OnAfterHide()
	{
		if (TimerSystem.GameplayTimeInstance.Has(RefreshTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PermanentRogueRewardUpdate, (Action)OnGetRewardUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PermanentRogueRewardUpdate, (Action)OnGetRewardUpdate);
	}

	[AsyncStateMachine(typeof(_003CInitRolePortrait_003Ed__20))]
	private UniTask InitRolePortrait()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRolePortrait_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRolePortrait_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private RogueTaskTabItem TabItemProxyCreate()
	{
		return new RogueTaskTabItem();
	}

	private RogueTaskItem InitTaskItem()
	{
		return new RogueTaskItem();
	}

	private void OnClickTab(int index)
	{
		if (index == 4 && !ActivityPermanentRogueModel.Instance.GetActivityData().SaveFirstCheckRedDotState(EPermanentRogueSaveFlag.NewTaskCheck))
		{
			EventSystem.Instance.Emit(EEventName.PermanentRogueRewardUpdate);
			TabLayout.GetLayoutItemByIndex(TabTypeList.IndexOf(index)).RefreshRedDot();
		}
		for (int i = 0; i < TabTypeList.Count; i++)
		{
			TabLayout.GetLayoutItemByIndex(i).SetToggleState(index == TabTypeList[i], bFire: false);
		}
		CurrentTypeIndex = index;
		RefreshScrollView(CurrentTypeIndex);
	}

	private void OnGetRewardUpdate()
	{
		TabLayout.GetLayoutItemByIndex(TabTypeList.IndexOf(CurrentTypeIndex)).RefreshRedDot();
		RefreshScrollView(CurrentTypeIndex);
	}

	private void OnClickBtnRogue()
	{
		int newSeasonId = ActivityPermanentRogueModel.Instance.GetNewSeasonId();
		CloseMe();
		if (UiManager.Instance.IsViewOpen(EUiViewName.RogueSeasonEntranceView))
		{
			UiManager.Instance.NormalResetToView(EUiViewName.RogueSeasonEntranceView);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.RogueSeasonEntranceView, newSeasonId);
		}
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnTimerRefresh(float delta)
	{
		RefreshTimeTitle();
	}

	private List<RogueTaskRewardTabData> CreateTabItemDataList()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		ActivityPermanentRogueData activityData = ActivityPermanentRogueModel.Instance.GetActivityData();
		Nullable config = ConfigRogueResTaskThemeById.GetConfig(activityData.GetTaskThemeId(), true);
		List<RogueTaskRewardTabData> list = new List<RogueTaskRewardTabData>();
		TabTypeList.Clear();
		RogueResTaskTheme value = config.Value;
		foreach (DicIntString item in value.TabNamesIter())
		{
			DicIntString current = item;
			if (activityData.GetTaskListByType(current.Key).Count != 0)
			{
				RogueTaskRewardTabData rogueTaskRewardTabData = new RogueTaskRewardTabData();
				rogueTaskRewardTabData.NameTextId = current.Value;
				rogueTaskRewardTabData.Index = current.Key;
				rogueTaskRewardTabData.ClickedCallback = OnClickTab;
				rogueTaskRewardTabData.RefreshRedDot = (int tabIndex) => ActivityPermanentRogueModel.Instance.CheckTaskRedDot(tabIndex);
				list.Add(rogueTaskRewardTabData);
				TabTypeList.Add(rogueTaskRewardTabData.Index);
			}
		}
		CurrentTypeIndex = ((TabTypeList.Count > 0) ? TabTypeList[0] : (-1));
		return list;
	}

	private void RefreshScrollView(int tabIndex)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		DataList.Clear();
		List<RogueTaskData> taskDataListById = ActivityPermanentRogueModel.Instance.GetTaskDataListById(tabIndex);
		taskDataListById.Sort(ActivityPermanentRogueModel.Instance.SortTaskData);
		DataList = taskDataListById;
		ScrollView.RefreshByDataAsync(DataList, playGridAnim: true);
		int taskProgressByType = ActivityPermanentRogueModel.Instance.GetTaskProgressByType(TabTypeList[tabIndex - 1]);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "RogueRes_Task_Progress", new _003C_003Ez__ReadOnlySingleElementList<object>(taskProgressByType));
	}

	private void RefreshTimeTitle()
	{
		long endTime = MathUtils.Instance.LongToNumber(ActivityPermanentRogueModel.Instance.GetTaskEndTime());
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(endTime, RemainTimeText);
		UUIText? text = GetText(10);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(remainTimeText != null);
		}
		if (text != null)
		{
			text.SetText(remainTimeText ?? "0", true);
		}
		if (ActivityPermanentRogueModel.Instance.GetTaskIsEnd() && !TimeoutConfirm)
		{
			TimeoutConfirm = true;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
			confirmBoxDataNew.FunctionMap.Add(1, confirmCallback);
			confirmBoxDataNew.FunctionMap.Add(0, confirmCallback);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		static void confirmCallback()
		{
			UiManager.Instance.ResetToBattleView();
		}
	}
}
