using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueRewardView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshProgressItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass20_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass20_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.ProgressItem.RefreshProgressItem(obj.currentCount, obj.dataList);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshProgressItem_003Eb__0_003Ed>(ref val2, ref this);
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

		public SurvivorsRogueRewardView _003C_003E4__this;

		public int currentCount;

		public List<SurvivorsMilestoneData> dataList;

		[AsyncStateMachine(typeof(_003C_003CRefreshProgressItem_003Eb__0_003Ed))]
		internal UniTask _003CRefreshProgressItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshProgressItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshProgressItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueRewardView survivorsRogueRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsRogueRewardView.ActivityDataBase = SurvivorsRogueModel.Instance.ActivityData;
					PopupCaptionItem popupCaptionItem = new PopupCaptionItem(survivorsRogueRewardView.GetItem(0));
					popupCaptionItem.SetCloseCallBack(survivorsRogueRewardView.OnCloseBtnClick);
					popupCaptionItem.SetHelpCallBack(() =>
					{
						SurvivorsRogueController.Instance.OpenRogueHelp();
					});
					survivorsRogueRewardView.TabLayout = new GenericLayout<SurvivorsRewardTabItem, SurvivorRewardTaskTabData>((UUILayoutBase)(object)survivorsRogueRewardView.GetHorizontalLayout(4), survivorsRogueRewardView.CreateTabItem);
					survivorsRogueRewardView.TaskLayout = new GenericScrollViewNew<SurvivorsRewardTaskItem, ActivityTaskData>(survivorsRogueRewardView.GetScrollViewWithScrollbar(1), survivorsRogueRewardView.CreateTaskItem);
					List<UniTask> list = new List<UniTask>();
					survivorsRogueRewardView.ProgressItem = new SurvivorsScoreProgressPanel();
					list.Add(survivorsRogueRewardView.ProgressItem.CreateByActorAsync(((UActorComponent)survivorsRogueRewardView.GetItem(6)).GetOwner()));
					survivorsRogueRewardView.ProgressItem.OnClickToGet = survivorsRogueRewardView.OnClickGetProgressReward;
					survivorsRogueRewardView.AddChild(survivorsRogueRewardView.ProgressItem);
					list.Add(survivorsRogueRewardView.TabLayout.RefreshByDataAsync(survivorsRogueRewardView.GetTaskTabList()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				survivorsRogueRewardView.RemainTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
				survivorsRogueRewardView.RefreshProgressItem();
				survivorsRogueRewardView.RefreshTimeText();
				survivorsRogueRewardView.TabLayout.GetLayoutItemByIndex(0)?.SetToggleState(bSelect: true, bFire: true);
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

	protected SurvivorsActivityData? ActivityDataBase;

	private int CurTaskTabTypeId = -1;

	private GenericLayout<SurvivorsRewardTabItem, SurvivorRewardTaskTabData> TabLayout;

	private GenericScrollViewNew<SurvivorsRewardTaskItem, ActivityTaskData> TaskLayout;

	private SurvivorsScoreProgressPanel ProgressItem;

	private string RemainTimeText = string.Empty;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnCardDetailBtnClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SurvivorsActivityController.Instance.CheckIsActivityClose();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshView));
	}

	private void OnRefreshView(int activityId)
	{
		if (ActivityDataBase.Id == activityId)
		{
			List<SurvivorsRewardTabItem> layoutItemList = TabLayout.GetLayoutItemList();
			for (int i = 0; i < layoutItemList.Count; i++)
			{
				layoutItemList[i].RefreshRedDot();
			}
			RefreshTaskLayout();
			RefreshProgressItem();
		}
	}

	private SurvivorsRewardTabItem CreateTabItem()
	{
		return new SurvivorsRewardTabItem();
	}

	private void OnTabClickCallBack(SurvivorRewardTaskTabData data)
	{
		if (CurTaskTabTypeId != data.Type && CurTaskTabTypeId != -1)
		{
			TabLayout.GetLayoutItemByKey(CurTaskTabTypeId)?.SetToggleState(bSelect: false, bFire: false);
		}
		TabLayout.SelectGridProxy(data.Index);
		CurTaskTabTypeId = data.Type;
		RefreshTaskLayout();
	}

	private bool GetTabRedDotState(SurvivorRewardTaskTabData data)
	{
		return ActivityDataBase.GetTypeRedDotState(data.Type);
	}

	private IReadOnlyList<SurvivorRewardTaskTabData> GetTaskTabList()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		List<SurvivorRewardTaskTabData> list = new List<SurvivorRewardTaskTabData>();
		List<int> list2 = new List<int>(ActivityDataBase.RewardType2TaskIdList.Keys);
		list2.Sort((int a, int b) => a - b);
		SurvivorsActivityConfig value = SurvivorsRogueConfig.Instance.GetSurvivorsActivityConfigByActivityId(ActivityDataBase.Id).Value;
		int num = 0;
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			int num3 = list2[num2];
			string nameTextId = null;
			for (int num4 = 0; num4 < value.TaskTypeLength; num4++)
			{
				Nullable val = value.TaskType(num4);
				if (val.HasValue)
				{
					DicIntString value2 = val.Value;
					if (value2.Key == num3)
					{
						value2 = val.Value;
						nameTextId = value2.Value;
						break;
					}
				}
			}
			SurvivorRewardTaskTabData item = new SurvivorRewardTaskTabData
			{
				Type = num3,
				Index = num,
				NameTextId = nameTextId,
				ClickedCallback = OnTabClickCallBack,
				RefreshRedDot = GetTabRedDotState
			};
			list.Add(item);
			num++;
		}
		return list;
	}

	private SurvivorsRewardTaskItem CreateTaskItem()
	{
		return new SurvivorsRewardTaskItem
		{
			OnGetBtnClick = OnTaskClickCallBack
		};
	}

	private void RefreshTaskLayout()
	{
		List<ActivityTaskData> rewardTaskDataListByTypeId = ActivityDataBase.GetRewardTaskDataListByTypeId(CurTaskTabTypeId);
		TaskLayout.RefreshByData(rewardTaskDataListByTypeId, () =>
		{
			TaskLayout.ScrollToTopByIndex(0);
		}, playGridAnim: true);
	}

	private void OnTaskClickCallBack()
	{
		List<int> availableGetTaskRewardIdsByType = ActivityDataBase.GetAvailableGetTaskRewardIdsByType(CurTaskTabTypeId);
		if (availableGetTaskRewardIdsByType.Count > 0)
		{
			SurvivorsActivityController.Instance.RequestGetRewardTask(availableGetTaskRewardIdsByType.ToArray());
		}
	}

	private void RefreshProgressItem()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass20_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass20_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.dataList = ActivityDataBase.GetAllMilestoneReward();
		CS_0024_003C_003E8__locals4.currentCount = ActivityDataBase.GetMilestoneItemCount();
		UiAsyncTask task = new UiAsyncTask("SurvivorsRogueRewardView.RefreshProgressItem", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass20_0._003C_003CRefreshProgressItem_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass20_0._003C_003CRefreshProgressItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass20_0._003C_003CRefreshProgressItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	private void OnClickGetProgressReward()
	{
		List<int> allAvailableGetMilestoneRewardIds = ActivityDataBase.GetAllAvailableGetMilestoneRewardIds();
		if (allAvailableGetMilestoneRewardIds.Count > 0)
		{
			SurvivorsActivityController.Instance.RequestGetRewardScore(allAvailableGetMilestoneRewardIds.ToArray());
		}
	}

	protected override void OnTick(float delta)
	{
		RefreshTimeText();
	}

	private void RefreshTimeText()
	{
		if (ActivityDataBase != null && ActivityDataBase.CheckIfInOpenTime())
		{
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityDataBase.EndOpenTime, RemainTimeText);
			UUIText? text = GetText(7);
			if (text != null)
			{
				text.SetText(remainTimeText, true);
			}
		}
	}

	private void OnCardDetailBtnClick()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueActivityConfig = SurvivorsRogueModel.Instance.GetRogueActivityConfig();
		int? num;
		if (!rogueActivityConfig.HasValue)
		{
			num = null;
		}
		else
		{
			SurvivorsActivityConfig valueOrDefault = rogueActivityConfig.GetValueOrDefault();
			num = valueOrDefault.TaskDisplayItemId;
		}
		int? num2 = num;
		if (num2.HasValue)
		{
			ItemController.Instance.OpenItemTipsByItemId(num2.Value);
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
