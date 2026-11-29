using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RegressBpTaskTabView : UiTabViewBase, IRegressBpTabView
{
	private class EComponents
	{
		public const int MissionScroll = 0;

		public const int Item = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RegressBpTaskTabView _003C_003E4__this;

		private void MoveNext()
		{
			RegressBpTaskTabView regressBpTaskTabView = _003C_003E4__this;
			try
			{
				UUILoopScrollViewComponent? loopScrollViewComponent = regressBpTaskTabView.GetLoopScrollViewComponent(0);
				AActor owner = ((UActorComponent)regressBpTaskTabView.GetItem(1)).GetOwner();
				regressBpTaskTabView.TaskScrollView = new LoopScrollView<RegressBpTaskItem, RegressQuest>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), regressBpTaskTabView.OnCreateTaskItem);
				regressBpTaskTabView.RefreshView();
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

	private static readonly Dictionary<ERegressTaskType, int> RegressTaskTypeSortRecord;

	private static readonly Dictionary<ERegressRewardState, int> RegressTaskRewardStateSortRecord;

	private LoopScrollView<RegressBpTaskItem, RegressQuest>? TaskScrollView;

	static RegressBpTaskTabView()
	{
		RegressTaskTypeSortRecord = new Dictionary<ERegressTaskType, int>
		{
			{
				ERegressTaskType.Constant,
				1
			},
			{
				ERegressTaskType.Daily,
				0
			},
			{
				ERegressTaskType.Cultivate,
				2
			},
			{
				ERegressTaskType.Once,
				3
			}
		};
		RegressTaskRewardStateSortRecord = new Dictionary<ERegressRewardState, int>
		{
			{
				ERegressRewardState.UnReach,
				1
			},
			{
				ERegressRewardState.Reached,
				0
			},
			{
				ERegressRewardState.Claim,
				2
			}
		};
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnClickBtnClaimAll()
	{
		ActivityRegressController.Instance.RequestClaimAllTaskReward();
	}

	public void RefreshBtnClaimVisible(UUIItem uiItem)
	{
		uiItem.SetUIActive(ActivityRegressModel.Instance.ActivityData.HasReachableConstantTask());
	}

	protected override void OnBeforeShow()
	{
		RefreshView(playAnim: true);
	}

	public void RefreshView(bool playAnim = false)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ActivityRegressData activityData = ActivityRegressModel.Instance.ActivityData;
		if (TaskScrollView == null || activityData == null)
		{
			return;
		}
		List<RegressQuest> list = new List<RegressQuest>();
		ERegressTaskType[] array = new ERegressTaskType[3]
		{
			ERegressTaskType.Constant,
			ERegressTaskType.Daily,
			ERegressTaskType.Once
		};
		for (int i = 0; i < array.Length; i++)
		{
			List<RegressQuest> regressTaskListByType = activityData.GetRegressTaskListByType(array[i]);
			if (regressTaskListByType != null && regressTaskListByType.Count > 0)
			{
				for (int j = 0; j < regressTaskListByType.Count; j++)
				{
					list.Add(regressTaskListByType[j]);
				}
			}
		}
		if (list.Count != 0)
		{
			SortTask(list);
			TaskScrollView.RefreshByData(list, keepContentPosition: false, null, playAnim);
		}
	}

	private RegressBpTaskItem OnCreateTaskItem()
	{
		return new RegressBpTaskItem();
	}

	private void SortTask(List<RegressQuest> taskList)
	{
		taskList.Sort((RegressQuest a, RegressQuest b) =>
		{
			ERegressRewardState taskRewardState = ActivityRegressModel.Instance.ActivityData.GetTaskRewardState(a.Id);
			ERegressRewardState taskRewardState2 = ActivityRegressModel.Instance.ActivityData.GetTaskRewardState(b.Id);
			if (taskRewardState != taskRewardState2)
			{
				return RegressTaskRewardStateSortRecord[taskRewardState] - RegressTaskRewardStateSortRecord[taskRewardState2];
			}
			ERegressTaskType taskType = (ERegressTaskType)a.TaskType;
			ERegressTaskType taskType2 = (ERegressTaskType)b.TaskType;
			return (taskType != taskType2) ? (RegressTaskTypeSortRecord[taskType] - RegressTaskTypeSortRecord[taskType2]) : (a.Id - b.Id);
		});
	}
}
