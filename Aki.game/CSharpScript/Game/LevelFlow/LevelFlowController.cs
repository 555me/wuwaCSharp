using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

namespace CSharpScript.Game.LevelFlow;

[TickController(0)]
public class LevelFlowController : ControllerBase
{
	private static LevelFlowController? _Instance;

	public static LevelFlowController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (System.Action)OnTimeDilationChange);
		return true;
	}

	public void InitTaskTreeInfo(long treeIncId, int nodeId)
	{
		LevelFlowModel.Instance.InitTaskTreeInfo(treeIncId, nodeId);
	}

	public void StartLevelFlow(int index = 0)
	{
		LevelFlowModel.Instance.InitTiTanLevelFlowInfo();
		LevelFlowModel.Instance.StartLevelFlow(index);
	}

	public void ResetLevelFlow(bool isEnd = false)
	{
		LevelFlowModel.Instance.ResetLevelFlow(isEnd);
	}

	protected override void OnTick(float delta)
	{
		LevelFlowModel.Instance.OnTick(delta);
		LevelFlowResourceManager.OnTick(delta);
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (System.Action)OnTimeDilationChange);
		return true;
	}

	private void OnTimeDilationChange()
	{
		LevelFlowResourceManager.OnTimeDilationChange();
	}

	public void LevelFlowTeleportRequest(int targetEntityId, Action<bool> callback)
	{
		AtomicProcessTeleportRequest val = AtomicProcessTeleportRequest.Create();
		val.TreeOwnerId = PlayerInfoModel.Instance.GetId().Value;
		val.TreeIncId = MathUtils.Instance.BigIntToLong(LevelFlowModel.Instance.TreeIncId);
		val.NodeId = LevelFlowModel.Instance.TreeNodeId;
		val.SplineEntityId = targetEntityId;
		Net.Instance.Call((ERequestMessageId)24800, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			AtomicProcessTeleportResponse val2 = (AtomicProcessTeleportResponse)msg;
			if (val2 == null)
			{
				callback(obj: false);
			}
			else if ((int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 27008);
				callback(obj: false);
			}
			else
			{
				callback(obj: true);
			}
		}), 0);
	}

	public void LevelFlowAddBuffRequest(List<long> buffIdList)
	{
		if (LevelFlowModel.Instance.IsEnd)
		{
			return;
		}
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(LevelFlowModel.Instance.TreeIncId);
		if (behaviorTree == null)
		{
			return;
		}
		Blackboard blackBoard = behaviorTree.GetBlackBoard();
		if (blackBoard == null || blackBoard.ContainTag(EBehaviorTreeTag.RollbackWaiting) || blackBoard.ContainTag(EBehaviorTreeTag.Suspending) || blackBoard.ContainTag(EBehaviorTreeTag.SuspendingCanShow))
		{
			return;
		}
		AtomicProcessAddBuffRequest val = AtomicProcessAddBuffRequest.Create();
		val.TreeOwnerId = PlayerInfoModel.Instance.GetId().Value;
		val.TreeIncId = MathUtils.Instance.BigIntToLong(LevelFlowModel.Instance.TreeIncId);
		val.NodeId = LevelFlowModel.Instance.TreeNodeId;
		val.BuffIds.AddRange((IEnumerable<long>)buffIdList);
		Net.Instance.Call((ERequestMessageId)27678, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			AtomicProcessAddBuffResponse val2 = (AtomicProcessAddBuffResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 15504);
			}
		}), 0);
	}

	public void LevelFlowRemoveBuffRequest(List<long> buffIdList)
	{
		if (LevelFlowModel.Instance.IsEnd)
		{
			return;
		}
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(LevelFlowModel.Instance.TreeIncId);
		if (behaviorTree == null)
		{
			return;
		}
		Blackboard blackBoard = behaviorTree.GetBlackBoard();
		if (blackBoard == null || blackBoard.ContainTag(EBehaviorTreeTag.RollbackWaiting) || blackBoard.ContainTag(EBehaviorTreeTag.Suspending) || blackBoard.ContainTag(EBehaviorTreeTag.SuspendingCanShow))
		{
			return;
		}
		AtomicProcessRemoveBuffRequest val = AtomicProcessRemoveBuffRequest.Create();
		val.TreeOwnerId = PlayerInfoModel.Instance.GetId().Value;
		val.TreeIncId = MathUtils.Instance.BigIntToLong(LevelFlowModel.Instance.TreeIncId);
		val.NodeId = LevelFlowModel.Instance.TreeNodeId;
		val.BuffIds.AddRange((IEnumerable<long>)buffIdList);
		Net.Instance.Call((ERequestMessageId)19269, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			AtomicProcessRemoveBuffResponse val2 = (AtomicProcessRemoveBuffResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 24883);
			}
		}), 0);
	}

	public static LevelFlowController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new LevelFlowController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelFlowController()
	{
		StaticVariableRegister.RegisterAndExecute((System.Action)CreateStaticDefaultValue, (System.Action)ResetStaticDefaultValue);
	}
}
