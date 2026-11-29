using System;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEndingState : SolarSchoolInProgressStateBase
{
	private SolarSchoolEndingFlowGraph? FlowGraph;

	private SolarSchoolEndingTask? CurrentActionTask;

	private int CurrentNodeId;

	protected override void OnEnterState(ESolarSchoolStageStateType? prev)
	{
		SolarSchoolGamePlayModel.Instance.ResetEndingRuntime();
		SolarSchoolGamePlayModel.Instance.CaptureEndingSnapshot();
		SolarSchoolGamePlayModel.Instance.EnterEndingDay();
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		CurrentNodeId = (FlowGraph = SolarSchoolEndingFlowGraph.Create(activityId, SolarSchoolConfig.Instance.GetEndingFlowList(activityId))).StartNodeId;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("activityId", activityId);
		buffer[1] = ("startNodeId", CurrentNodeId);
		instance.Info((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 进入配置化结局流程", (ReadOnlySpan<(string, object)>)buffer);
		AdvanceFlow();
	}

	protected override void OnTaskFinish(int taskId)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolEndingTask currentActionTask = CurrentActionTask;
		CurrentActionTask = null;
		if (currentActionTask == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("nodeId", CurrentNodeId);
			buffer[1] = ("taskId", taskId);
			instance.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 结局 Action Task 完成回调异常，停止结局流程", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!currentActionTask.ActionSucceeded)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("nodeId", CurrentNodeId);
			buffer2[1] = ("taskId", taskId);
			instance2.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 结局 Action 执行失败，停止结局流程", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			SolarSchoolEndingFlowGraph flowGraph = FlowGraph;
			CurrentNodeId = flowGraph.GetNextNodeId(flowGraph.GetNode(CurrentNodeId), conditionResult: false);
			AdvanceFlow();
		}
	}

	protected override void OnExitState(ESolarSchoolStageStateType? next)
	{
		SolarSchoolGamePlayModel.Instance.ClearEndingVisualNovelTime();
		CurrentActionTask = null;
		FlowGraph = null;
		CurrentNodeId = 0;
	}

	private void AdvanceFlow()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolEndingFlowGraph flowGraph = FlowGraph;
		while (CurrentNodeId != 0)
		{
			SolarSchoolEndingFlow node = flowGraph.GetNode(CurrentNodeId);
			switch ((ESolarSchoolEndingFlowNodeType)node.NodeType)
			{
			case ESolarSchoolEndingFlowNodeType.Condition:
			{
				bool flag = ActivityConditionCenter.Instance.CheckGroup(node.ConditionId);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("nodeId", node.Id);
				buffer2[1] = ("conditionId", node.ConditionId);
				buffer2[2] = ("result", flag);
				instance2.Info((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 结局流程条件分支", (ReadOnlySpan<(string, object)>)buffer2);
				CurrentNodeId = flowGraph.GetNextNodeId(node, flag);
				break;
			}
			case ESolarSchoolEndingFlowNodeType.Action:
			{
				SolarSchoolActionBase solarSchoolActionBase = SolarSchoolGamePlayModel.Instance.CreateAction(node.ActionId);
				if (solarSchoolActionBase == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("nodeId", node.Id);
					buffer[1] = ("actionId", node.ActionId);
					instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 结局流程 Action 创建失败，跳过当前节点并继续流程", (ReadOnlySpan<(string, object)>)buffer);
					CurrentNodeId = flowGraph.GetNextNodeId(node, conditionResult: false);
					break;
				}
				SolarSchoolModel.Instance.SetFirstScreenReadyIfNoPreparer(new _003C_003Ez__ReadOnlySingleElementList<SolarSchoolActionBase>(solarSchoolActionBase));
				RunTask(CurrentActionTask = new SolarSchoolEndingTask(solarSchoolActionBase));
				return;
			}
			case ESolarSchoolEndingFlowNodeType.End:
				ReportCycleFinish();
				SolarSchoolGamePlayModel.Instance.ChangeState(ESolarSchoolStageStateType.GameExit);
				return;
			case ESolarSchoolEndingFlowNodeType.NextCycle:
				ReportCycleFinish();
				UniTaskExtensions.Forget<bool>(SolarSchoolGamePlayModel.Instance.StartNextCycleAsync());
				return;
			default:
				ExitWithError("结局流程节点类型无效", ("nodeId", node.Id), ("nodeType", node.NodeType));
				return;
			}
		}
		Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 结局流程走到空后继节点，结束流程", new ReadOnlySpan<(string, object)>(("activityId", (object)flowGraph.ActivityId)));
		ReportCycleFinish();
		SolarSchoolGamePlayModel.Instance.ChangeState(ESolarSchoolStageStateType.GameExit);
	}

	private void ReportCycleFinish()
	{
		SolarSchoolGamePlayModel.Instance.LogReporter.ReportStageSettle(ESolarSchoolStageSettleType.CycleFinish);
	}

	private static void ExitWithError(string message, params (string Key, object? Value)[] args)
	{
		Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] " + message + "，安全退出结局流程", (ReadOnlySpan<(string, object)>)args);
		SolarSchoolGamePlayModel.Instance.ChangeState(ESolarSchoolStageStateType.GameExit);
	}
}
