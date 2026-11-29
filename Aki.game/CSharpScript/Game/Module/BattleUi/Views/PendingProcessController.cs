using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class PendingProcessController(Func<bool> checkDeleteSameTreeHandle, Func<MissionItemViewStartTrackProcess, UniTask<bool>> missionItemViewStartTrackHandle, Func<MissionItemViewEndTrackProcess, UniTask<bool>> missionItemViewEndTrackHandle, Func<MissionItemViewRefreshProcess, UniTask<bool>> missionItemViewRefreshHandle, Func<ShowQuestUpdateTipsProcess, UniTask<bool>> showQuestUpdateTipsHandle, Func<StepConditionIndexChangeProcess, UniTask<bool>> stepConditionIndexChange) : MissionPanelControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CProcessCacheList_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PendingProcessController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PendingProcessController pendingProcessController = _003C_003E4__this;
			try
			{
				bool flag;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (pendingProcessController.ProcessQueue.Count != 0 && pendingProcessController.CurProcess == null)
					{
						pendingProcessController.CurProcess = pendingProcessController.ProcessQueue[0];
						flag = false;
						TPendingProcess curProcess = pendingProcessController.CurProcess;
						if (!(curProcess is MissionItemViewStartTrackProcess arg))
						{
							if (!(curProcess is MissionItemViewEndTrackProcess arg2))
							{
								if (!(curProcess is MissionItemViewRefreshProcess arg3))
								{
									if (!(curProcess is ShowQuestUpdateTipsProcess arg4))
									{
										if (!(curProcess is StepConditionIndexChangeProcess arg5))
										{
											break;
										}
										val = pendingProcessController.stepConditionIndexChange(arg5).GetAwaiter();
										if (!val.IsCompleted)
										{
											num = (_003C_003E1__state = 4);
											_003C_003Eu__1 = val;
											_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessCacheList_003Ed__30>(ref val, ref this);
											return;
										}
										goto IL_02d0;
									}
									val = pendingProcessController.showQuestUpdateTipsHandle(arg4).GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 3);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessCacheList_003Ed__30>(ref val, ref this);
										return;
									}
									goto IL_0264;
								}
								val = pendingProcessController.missionItemViewRefreshHandle(arg3).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessCacheList_003Ed__30>(ref val, ref this);
									return;
								}
								goto IL_01f5;
							}
							val = pendingProcessController.missionItemViewEndTrackHandle(arg2).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessCacheList_003Ed__30>(ref val, ref this);
								return;
							}
							goto IL_0186;
						}
						val = pendingProcessController.missionItemViewStartTrackHandle(arg).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessCacheList_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_0117;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0117;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0186;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f5;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0264;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02d0;
					}
					IL_02d0:
					flag = val.GetResult();
					break;
					IL_0186:
					flag = val.GetResult();
					break;
					IL_0117:
					flag = val.GetResult();
					break;
					IL_01f5:
					flag = val.GetResult();
					break;
					IL_0264:
					flag = val.GetResult();
					break;
				}
				if (flag && pendingProcessController.ProcessQueue.Count > 0 && pendingProcessController.ProcessQueue[0].ProcessId == pendingProcessController.CurProcess.ProcessId)
				{
					pendingProcessController.ProcessQueue.RemoveAt(0);
				}
				if (pendingProcessController.CurProcess is ShowQuestUpdateTipsProcess showQuestUpdateTipsProcess)
				{
					pendingProcessController.AddNewProcessToFirst(new MissionItemViewRefreshProcess(showQuestUpdateTipsProcess.Info.MissionViewShowData, showQuestUpdateTipsProcess.Info.IsSkipAnim));
				}
				while (!pendingProcessController.AddToFirstProcessQueue.Empty)
				{
					pendingProcessController.ProcessQueue.Insert(0, pendingProcessController.AddToFirstProcessQueue.Pop());
				}
				pendingProcessController.CurProcess = null;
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

	private readonly List<TPendingProcess> ProcessQueue = new List<TPendingProcess>();

	private readonly Queue<TPendingProcess> AddToFirstProcessQueue = new Queue<TPendingProcess>(4);

	private TPendingProcess? CurProcess;

	private int FishingEntrustViewShowId;

	protected override EMissionPanelControllerType ControllerType => EMissionPanelControllerType.PendingProcessController;

	public override void OnDestroy()
	{
		CurProcess = null;
		ProcessQueue.Clear();
		AddToFirstProcessQueue.Clear();
	}

	public override void AddEvents()
	{
		EventSystem.Instance.Add<BehaviorTreeViewShowData, ETreeTextExpressReason, bool>(EEventName.GeneralLogicTreeStartShowTrackText, BehaviorTreeStartShow);
		EventSystem.Instance.Add<FishingEntrustViewShowData, ETreeTextExpressReason>(EEventName.FishingEntrustStartShowTrackText, FishingEntrustStartShow);
		EventSystem.Instance.Add<int, ETreeTextExpressReason>(EEventName.FishingEntrustEndShowTrackText, FishingEntrustEndShow);
		EventSystem.Instance.Add<bool>(EEventName.DriveFishingShipStateChanged, OnDriveFishingShipStateChanged);
		EventSystem.Instance.Add<long, ETreeTextExpressReason, bool>(EEventName.GeneralLogicTreeEndShowTrackText, BehaviorTreeEndShow);
		EventSystem.Instance.Add<BehaviorTreeViewShowData, bool>(EEventName.GeneralLogicTreeUpdateShowTrackText, OnLogicTreeUpdateShow);
		EventSystem.Instance.Add<QuestUpdateTipsShowData>(EEventName.QuestUpdateInfoAdd, ShowQuestUpdateTips);
		EventSystem.Instance.Add<int>(EEventName.OnFishingSailing, OnFishingSailing);
		EventSystem.Instance.Add<EMissionItemView, int, int?>(EEventName.MissionPanelStepConditionIndexChange, OnStepConditionIndexChange);
		EventSystem.Instance.Add<int>(EEventName.FocusQuestChange, OnFocusQuestChange);
	}

	public override void RemoveEvents()
	{
		EventSystem.Instance.Remove<BehaviorTreeViewShowData, ETreeTextExpressReason, bool>(EEventName.GeneralLogicTreeStartShowTrackText, BehaviorTreeStartShow);
		EventSystem.Instance.Remove<FishingEntrustViewShowData, ETreeTextExpressReason>(EEventName.FishingEntrustStartShowTrackText, FishingEntrustStartShow);
		EventSystem.Instance.Remove<int, ETreeTextExpressReason>(EEventName.FishingEntrustEndShowTrackText, FishingEntrustEndShow);
		EventSystem.Instance.Remove<bool>(EEventName.DriveFishingShipStateChanged, OnDriveFishingShipStateChanged);
		EventSystem.Instance.Remove<long, ETreeTextExpressReason, bool>(EEventName.GeneralLogicTreeEndShowTrackText, BehaviorTreeEndShow);
		EventSystem.Instance.Remove<BehaviorTreeViewShowData, bool>(EEventName.GeneralLogicTreeUpdateShowTrackText, OnLogicTreeUpdateShow);
		EventSystem.Instance.Remove<QuestUpdateTipsShowData>(EEventName.QuestUpdateInfoAdd, ShowQuestUpdateTips);
		EventSystem.Instance.Remove<int>(EEventName.OnFishingSailing, OnFishingSailing);
		EventSystem.Instance.Remove<EMissionItemView, int, int?>(EEventName.MissionPanelStepConditionIndexChange, OnStepConditionIndexChange);
		EventSystem.Instance.Remove<int>(EEventName.FocusQuestChange, OnFocusQuestChange);
	}

	private void OnDriveFishingShipStateChanged(bool isDriving)
	{
		if (isDriving)
		{
			FishingQuestModel.Instance.StartShowTrackText(FishingQuestModel.Instance.CurrentTraceEntrust, ETreeTextExpressReason.DrivingStateChange);
		}
		else
		{
			FishingEntrustEndShow(FishingEntrustViewShowId, ETreeTextExpressReason.DrivingStateChange);
		}
	}

	private void OnFishingSailing(int id)
	{
		FishingEntrustEndShow(FishingEntrustViewShowId, ETreeTextExpressReason.OnFishingSailing);
		if (id > 0)
		{
			FishingQuestModel.Instance.StartShowTrackText(id, ETreeTextExpressReason.OnFishingSailing);
		}
	}

	public void FishingEntrustStartShow(FishingEntrustViewShowData showData, ETreeTextExpressReason reason)
	{
		if (FishingModel.Instance.GetShipData().IsShipDriving() && ((uint)(reason - 5) <= 1u || UiManager.Instance.GetViewByName(EUiViewName.FishingDockView) == null))
		{
			bool isSkipAnim = AutoRunModel.Instance.GetAutoRunMode() != EAutoRunMode.Disabled;
			if (FishingEntrustViewShowId == showData.Id)
			{
				AddNewProcess(new MissionItemViewRefreshProcess(showData, isSkipAnim));
			}
			else
			{
				AddNewProcess(new MissionItemViewStartTrackProcess(showData, reason, isSkipAnim));
			}
			FishingEntrustViewShowId = (int)showData.Id;
		}
	}

	private void FishingEntrustEndShow(int id, ETreeTextExpressReason reason)
	{
		bool isSkipAnim = AutoRunModel.Instance.GetAutoRunMode() != EAutoRunMode.Disabled;
		switch (reason)
		{
		case ETreeTextExpressReason.OnFishingSailing:
			isSkipAnim = true;
			break;
		default:
			if (UiManager.Instance.GetViewByName(EUiViewName.FishingDockView) != null)
			{
				return;
			}
			break;
		case ETreeTextExpressReason.DrivingStateChange:
			break;
		}
		AddNewProcess(new MissionItemViewEndTrackProcess(id, (int)reason, isSkipAnim));
		FishingEntrustViewShowId = 0;
	}

	public void BehaviorTreeStartShow(BehaviorTreeViewShowData showData, ETreeTextExpressReason reason, bool bSkipAnim)
	{
		if (checkDeleteSameTreeHandle())
		{
			DeleteSameTreeProcess(showData.Id);
		}
		BaseBehaviorTree? behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(showData.Id);
		if (behaviorTree != null && behaviorTree.GetBlackBoard().ContainTag(EBehaviorTreeTag.BindingLevelPlayTrack))
		{
			DeleteSameTreeProcess(showData.Id);
		}
		AddNewProcess(new MissionItemViewStartTrackProcess(showData, reason, bSkipAnim));
	}

	private void BehaviorTreeEndShow(long treeIncId, ETreeTextExpressReason reason, bool bSkipAnim)
	{
		if (checkDeleteSameTreeHandle())
		{
			DeleteSameTreeProcess(treeIncId);
		}
		BaseBehaviorTree? behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree != null && behaviorTree.GetBlackBoard().ContainTag(EBehaviorTreeTag.BindingLevelPlayTrack))
		{
			DeleteSameTreeProcess(treeIncId);
		}
		AddNewProcess(new MissionItemViewEndTrackProcess(treeIncId, (int)reason, bSkipAnim));
	}

	private void DeleteSameTreeProcess(long id)
	{
		if (ProcessQueue.Count == 0)
		{
			return;
		}
		for (int i = 0; i < ProcessQueue.Count; i++)
		{
			TPendingProcess tPendingProcess = ProcessQueue[i];
			bool flag = false;
			if (!(tPendingProcess is MissionItemViewStartTrackProcess missionItemViewStartTrackProcess))
			{
				if (!(tPendingProcess is MissionItemViewRefreshProcess missionItemViewRefreshProcess))
				{
					if (!(tPendingProcess is MissionItemViewEndTrackProcess missionItemViewEndTrackProcess))
					{
						if (tPendingProcess is ShowQuestUpdateTipsProcess showQuestUpdateTipsProcess)
						{
							flag = showQuestUpdateTipsProcess.Info.MissionViewShowData.Id == id;
						}
					}
					else
					{
						flag = missionItemViewEndTrackProcess.Id == id;
					}
				}
				else
				{
					flag = missionItemViewRefreshProcess.ShowData.Id == id;
				}
			}
			else
			{
				flag = missionItemViewStartTrackProcess.ShowData.Id == id;
			}
			bool flag2 = CurProcess != null && CurProcess.ProcessId == tPendingProcess.ProcessId;
			if (flag && !flag2)
			{
				ProcessQueue.RemoveAt(i);
			}
		}
	}

	private void OnLogicTreeUpdateShow(BehaviorTreeViewShowData showData, bool bSkipAnim)
	{
		AddNewProcess(new MissionItemViewRefreshProcess(showData, bSkipAnim));
	}

	private void ShowQuestUpdateTips(QuestUpdateTipsShowData info)
	{
		AddNewProcess(new ShowQuestUpdateTipsProcess(info));
	}

	private void OnStepConditionIndexChange(EMissionItemView viewId, int stepId, int? curConditionTextIndex)
	{
		AddNewProcessToFirst(new StepConditionIndexChangeProcess(viewId, stepId, curConditionTextIndex));
	}

	private void OnFocusQuestChange(int questId)
	{
		if (questId == 0 || ProcessQueue.Count == 0)
		{
			return;
		}
		for (int num = ProcessQueue.Count - 1; num >= 0; num--)
		{
			TPendingProcess tPendingProcess = ProcessQueue[num];
			if (tPendingProcess is ShowQuestUpdateTipsProcess showQuestUpdateTipsProcess && questId != showQuestUpdateTipsProcess.Info.QuestId && CurProcess != tPendingProcess)
			{
				ProcessQueue.RemoveAt(num);
			}
		}
	}

	private void AddNewProcess(TPendingProcess processInfo, bool addToFirst = false)
	{
		foreach (PendingProcessControllerRuleConfigBase pendingProcessExCheck in PendingProcessControllerRuleConfigInstance.Instance.PendingProcessExCheckList)
		{
			if (pendingProcessExCheck.IsActive() && !pendingProcessExCheck.PendingProgressExCheck(processInfo))
			{
				return;
			}
		}
		if (addToFirst)
		{
			AddNewProcessToFirst(processInfo);
		}
		else
		{
			ProcessQueue.Add(processInfo);
		}
	}

	private void AddNewProcessToFirst(TPendingProcess processInfo)
	{
		if (CurProcess != null)
		{
			AddToFirstProcessQueue.Push(processInfo);
		}
		else
		{
			ProcessQueue.Insert(0, processInfo);
		}
	}

	public void RestoreTrackedQuestOnLogin(BehaviorTreeViewShowData showData, long trackedTreeId)
	{
		EMissionItemView? viewType = BattleUiModel.Instance.CheckMissionViewItem(showData, ETreeTextExpressReason.None);
		ProcessQueue.RemoveAll((TPendingProcess process) =>
		{
			if (process is ShowQuestUpdateTipsProcess showQuestUpdateTipsProcess)
			{
				Quest quest = QuestNewModel.Instance.GetQuest(showQuestUpdateTipsProcess.Info.QuestId);
				if (quest != null)
				{
					quest.IsNewQuest = false;
				}
				return true;
			}
			if (process is MissionItemViewStartTrackProcess missionItemViewStartTrackProcess)
			{
				if (!IsTrackedTree(missionItemViewStartTrackProcess.ShowData.Id) && !IsTrackedTree(missionItemViewStartTrackProcess.ShowData.ParentId))
				{
					if (viewType.HasValue)
					{
						return BattleUiModel.Instance.CheckMissionViewItem(missionItemViewStartTrackProcess.ShowData, missionItemViewStartTrackProcess.Reason) == viewType;
					}
					return false;
				}
				return true;
			}
			if (process is MissionItemViewRefreshProcess missionItemViewRefreshProcess)
			{
				if (!IsTrackedTree(missionItemViewRefreshProcess.ShowData.Id) && !IsTrackedTree(missionItemViewRefreshProcess.ShowData.ParentId))
				{
					if (showData.ParentId.HasValue)
					{
						return missionItemViewRefreshProcess.ShowData.ParentId == showData.ParentId;
					}
					return false;
				}
				return true;
			}
			if (process is MissionItemViewEndTrackProcess missionItemViewEndTrackProcess)
			{
				return IsTrackedTree(missionItemViewEndTrackProcess.Id);
			}
			return process is StepConditionIndexChangeProcess { ViewId: var viewId } && viewId == viewType;
		});
		AddNewProcess(new MissionItemViewStartTrackProcess(showData, ETreeTextExpressReason.None, isSkipAnim: true), addToFirst: true);
		bool IsTrackedTree(long? id)
		{
			if (id != trackedTreeId)
			{
				return id == showData.Id;
			}
			return true;
		}
	}

	[AsyncStateMachine(typeof(_003CProcessCacheList_003Ed__30))]
	public UniTask ProcessCacheList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessCacheList_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessCacheList_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public TPendingProcess? GetCurrentProcess()
	{
		return CurProcess;
	}
}
