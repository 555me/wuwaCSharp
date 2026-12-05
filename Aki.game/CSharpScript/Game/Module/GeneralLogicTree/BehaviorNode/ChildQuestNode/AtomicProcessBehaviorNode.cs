using System;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelFlow;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class AtomicProcessBehaviorNode : ChildQuestNodeBase
{
	public AtomicProcessBehaviorNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		if ((int)val.Condition.Type != 52)
		{
			return false;
		}
		return true;
	}

	protected override void OnStart(ENodeStatusUpdateReason reason)
	{
		EventSystem.Instance.Add(EEventName.OnLevelFlowFinished, (Action)OnLevelFlowFinished);
		LevelFlowController.Instance.InitTaskTreeInfo(TreeIncId, NodeId);
		LevelFlowController.Instance.StartLevelFlow();
	}

	protected override void OnEnd(bool bFinished)
	{
		if (!bFinished)
		{
			PrepareRollback();
		}
		else
		{
			EventSystem.Instance.Remove(EEventName.OnLevelFlowFinished, (Action)OnLevelFlowFinished);
		}
	}

	private void PrepareRollback()
	{
		if (!LevelFlowModel.Instance.IsEnd)
		{
			AsyncTask task = new AsyncTask("LevelFlowPrepareRollback", [AsyncStateMachine(typeof(_003C_003Ec._003C_003CPrepareRollback_003Eb__4_0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec._003C_003CPrepareRollback_003Eb__4_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CPrepareRollback_003Eb__4_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			TaskSystem.Instance.AddTask(task);
		}
	}

	private void OnLevelFlowFinished()
	{
		SubmitNode();
	}
}
