using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Giant;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.GeneralLogicTree.ControllerAssistant;

public class ServerNotifyAssistant : ControllerAssistantBase
{
	protected override void OnDestroy()
	{
	}

	public override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23007, (Action<IMessage, CallbackStatus>)OnUpdateNodeStatusNotify);
		Net.Instance.Register((ENotifyMessageId)21488, (Action<IMessage, CallbackStatus>)OnUpdateNodeProgressNotify);
		Net.Instance.Register((ENotifyMessageId)22070, (Action<IMessage, CallbackStatus>)OnUpdateChildQuestNodeStatusNotify);
		Net.Instance.Register((ENotifyMessageId)18266, (Action<IMessage, CallbackStatus>)OnRollbackNotify);
		Net.Instance.Register((ENotifyMessageId)26088, (Action<IMessage, CallbackStatus>)OnBtRollbackStartNotify);
		Net.Instance.Register((ENotifyMessageId)26092, (Action<IMessage, CallbackStatus>)OnRollbackInfoNotify);
		Net.Instance.Register((ENotifyMessageId)29172, (Action<IMessage, CallbackStatus>)OnBtSuspendNotify);
		Net.Instance.Register((ENotifyMessageId)27863, (Action<IMessage, CallbackStatus>)OnUpdateTimerInfoNotify);
		Net.Instance.Register((ENotifyMessageId)25834, (Action<IMessage, CallbackStatus>)OnBtVarUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)16786, (Action<IMessage, CallbackStatus>)OnBehaviorTreeInfoNotify);
		Net.Instance.Register((ENotifyMessageId)28831, (Action<IMessage, CallbackStatus>)OnBehaviorTreeDeleteNotify);
		Net.Instance.Register((ENotifyMessageId)20792, (Action<IMessage, CallbackStatus>)OnGmStateNotify);
		Net.Instance.Register((ENotifyMessageId)21125, (Action<IMessage, CallbackStatus>)OnActionOpenSystemBoardNotify);
		Net.Instance.Register((ENotifyMessageId)27925, (Action<IMessage, CallbackStatus>)OnRollBackEndNotify);
	}

	public override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23007);
		Net.Instance.UnRegister((ENotifyMessageId)21488);
		Net.Instance.UnRegister((ENotifyMessageId)22070);
		Net.Instance.UnRegister((ENotifyMessageId)18266);
		Net.Instance.UnRegister((ENotifyMessageId)26092);
		Net.Instance.UnRegister((ENotifyMessageId)29172);
		Net.Instance.UnRegister((ENotifyMessageId)27863);
		Net.Instance.UnRegister((ENotifyMessageId)25834);
		Net.Instance.UnRegister((ENotifyMessageId)16786);
		Net.Instance.UnRegister((ENotifyMessageId)28831);
		Net.Instance.UnRegister((ENotifyMessageId)20792);
		Net.Instance.UnRegister((ENotifyMessageId)21125);
		Net.Instance.UnRegister((ENotifyMessageId)27925);
	}

	private void OnUpdateNodeStatusNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		UpdateNodeStatusNotify val = (UpdateNodeStatusNotify)msg;
		long treeIncId = val.TreeIncId;
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree == null)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "收到节点状态更新协议时：行为树不存在，1.检查本地配置是否正确 2.服务端检查协议下发顺序", new ReadOnlySpan<(string, object)>(("treeId", (object)treeIncId)));
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("树Id", behaviorTree.TreeConfigId);
		buffer[1] = ("节点Id", val.NodeId);
		buffer[2] = ("节点状态", GeneralLogicTreeDefine.btNodeStatusLogString[val.Status]);
		instance.Info((ELogModule)104, (ELogAuthor)19, "行为树节点状态更新", (ReadOnlySpan<(string, object)>)buffer);
		behaviorTree.UpdateNodeState(ENodeStatusUpdateReason.ServerUpdateNodeStatus, val.NodeId, val.Status);
	}

	private void OnUpdateNodeProgressNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		UpdateNodeProgressNotify val = (UpdateNodeProgressNotify)msg;
		long treeIncId = val.TreeIncId;
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree == null)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "收到节点进度更新协议时：行为树不存在，1.检查本地配置是否正确 2.服务端检查协议下发顺序", new ReadOnlySpan<(string, object)>(("treeId", (object)treeIncId)));
		}
		else
		{
			behaviorTree.UpdateNodeProgress(val.NodeId, val.Progress);
		}
	}

	private void OnUpdateChildQuestNodeStatusNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		UpdateChildQuestNodeStatusNotify val = (UpdateChildQuestNodeStatusNotify)msg;
		long treeIncId = val.TreeIncId;
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree == null)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "收到子任务节点状态更新协议时：行为树不存在，1.检查本地配置是否正确 2.服务端检查协议下发顺序", new ReadOnlySpan<(string, object)>(("treeId", (object)val.TreeIncId)));
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("树Id", behaviorTree.TreeConfigId);
		buffer[1] = ("节点Id", val.NodeId);
		buffer[2] = ("ChildQuest子节点状态", GeneralLogicTreeDefine.btChildQuestNodeStatusLogString[val.Status]);
		instance.Info((ELogModule)104, (ELogAuthor)19, "行为树ChildQuest节点状态更新", (ReadOnlySpan<(string, object)>)buffer);
		behaviorTree.UpdateChildQuestNodeState(val.NodeId, val.Status, ENodeStatusUpdateReason.ServerUpdateNodeStatus);
	}

	private void OnRollbackNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		BtRollbackNotify val = (BtRollbackNotify)msg;
		long treeIncId = val.TreeIncId;
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree == null)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "服务器通知回退准备时：行为树不存在，1.检查本地配置是否正确 2.服务端检查协议下发顺序", new ReadOnlySpan<(string, object)>(("treeId", (object)val.TreeIncId)));
			return;
		}
		Log.Instance.Info((ELogModule)154, (ELogAuthor)19, "服务器通知客户端做回退准备", new ReadOnlySpan<(string, object)>(("treeConfigId", (object)behaviorTree.TreeConfigId)));
		EventSystem.Instance.Emit(EEventName.GeneralLogicTreePrepareRollback, behaviorTree.TreeConfigId);
		behaviorTree.PrepareRollback(val.FailReason, val.FailNodeId);
	}

	private void OnBtRollbackStartNotify(IMessage? msg, CallbackStatus? __)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		BtRollbackStartNotify val = (BtRollbackStartNotify)msg;
		if (val.IsRollbackSubLevel || val.IsRollbackPos)
		{
			DelayTask task = new DelayTask("OnBtRollbackStartNotify", null, () =>
			{
				LevelLoadingController.Instance.OpenLoading(ELoadingReason.BehaviorTreeRollback, ELoadingPerform.CameraFade, "BehaviorTreeRollbackNotify", null);
				return true;
			});
			TaskSystem.Instance.AddTask(task);
			TaskSystem.Instance.Run();
		}
	}

	private void OnRollbackInfoNotify(IMessage? msg, CallbackStatus? __)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between Unknown and I4
		BtRollbackInfoNotify val = (BtRollbackInfoNotify)msg;
		long treeIncId = val.TreeIncId;
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree == null)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "收到服务器回退通知时：行为树不存在，1.检查本地配置是否正确 2.服务端检查协议下发顺序", new ReadOnlySpan<(string, object)>(("treeId", (object)treeIncId)));
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.BehaviorTreeRollback, "BehaviorTreeRollbackNotify");
			return;
		}
		Log.Instance.Info((ELogModule)154, (ELogAuthor)19, "服务器通知行为树回退", new ReadOnlySpan<(string, object)>(("treeConfigId", (object)behaviorTree.TreeConfigId)));
		GeneralLogicTreeModel instance = GeneralLogicTreeModel.Instance;
		bool flag = behaviorTree.IsTracking();
		instance.RemoveBehaviorTree(treeIncId, ETreeRemoveReason.TreeRollback);
		global::BaseBehaviorTree newTree = instance.CreateBehaviorTree(val.TreeInfo);
		if (flag)
		{
			if ((int)behaviorTree.BtType == 2)
			{
				LevelPlayModel.Instance.SetTrackLevelPlayId(0);
			}
			else
			{
				newTree?.SetTrack(value: true);
			}
		}
		ActionTask task = new ActionTask("OnRollbackInfoNotify", () =>
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.BehaviorTreeRollback, "BehaviorTreeRollbackNotify");
			EventSystem.Instance.Emit(EEventName.GeneralLogicTreePrepareRollbackFinish, newTree?.TreeConfigId ?? 0);
			return true;
		});
		TaskSystem.Instance.AddTask(task);
		TaskSystem.Instance.Run();
	}

	private void OnRollBackEndNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		QuestRollBackEndNotify val = (QuestRollBackEndNotify)msg;
		EventSystem.Instance.Emit(EEventName.OnQuestRedDotStateChange, val.QuestId);
	}

	private void OnBtSuspendNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BtSuspendNotify val = (BtSuspendNotify)msg;
		long treeIncId = val.TreeIncId;
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree == null)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "收到服务器挂起通知时：行为树不存在，1.检查本地配置是否正确 2.服务端检查协议下发顺序", new ReadOnlySpan<(string, object)>(("treeId", (object)treeIncId)));
		}
		else
		{
			behaviorTree.UpdateOccupations(val.NodeId, val.SuspendType, (IReadOnlyList<OccupationPbInfo>)val.OccupationInfo);
		}
	}

	private void OnUpdateTimerInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		UpdateTimerInfoNotify val = (UpdateTimerInfoNotify)msg;
		long treeIncId = val.TreeIncId;
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree == null)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "服务器通知更新定时器时：行为树不存在，1.检查本地配置是否正确 2.服务端检查协议下发顺序", new ReadOnlySpan<(string, object)>(("treeId", (object)treeIncId)));
		}
		else
		{
			behaviorTree.UpdateTimer(val.TimerInfo);
		}
	}

	private void OnBtVarUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BtVarUpdateNotify val = (BtVarUpdateNotify)msg;
		long treeIncId = val.TreeIncId;
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree == null)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)32, "服务器通知更新变量时：行为树不存在，1.检查本地配置是否正确 2.服务端检查协议下发顺序", new ReadOnlySpan<(string, object)>(("treeId", (object)treeIncId)));
		}
		else
		{
			behaviorTree.UpdateTreeVars(val);
		}
	}

	private void OnBehaviorTreeInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<TreeInfo> treeInfos = ((BehaviorTreeInfoNotify)msg).TreeInfos;
		if (treeInfos == null || treeInfos.Count == 0)
		{
			return;
		}
		foreach (TreeInfo item in treeInfos)
		{
			GeneralLogicTreeModel.Instance.CreateBehaviorTree(item);
		}
	}

	private void OnBehaviorTreeDeleteNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<long> treeIncIds = ((BehaviorTreeDeleteNotify)msg).TreeIncIds;
		if (treeIncIds == null || treeIncIds.Count == 0)
		{
			return;
		}
		foreach (long item in treeIncIds)
		{
			GeneralLogicTreeModel.Instance.RemoveBehaviorTree(item);
		}
	}

	private void OnGmStateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AutoQuestNotify val = (AutoQuestNotify)msg;
		AutoRunModel.Instance.ShouldFastSkip = val.IsAuto;
		AutoRunModel.Instance.SetAutoRunMode(val.IsAuto ? EAutoRunMode.ServerControlledSkip : EAutoRunMode.Disabled, (BtType)0);
		AutoRunModel.Instance.SetAutoRunState(val.IsAuto ? EAutoRunState.Running : EAutoRunState.Stopped);
	}

	private void OnActionOpenSystemBoardNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected I4, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		ActionOpenSystemBoardNotify val = (ActionOpenSystemBoardNotify)msg;
		int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
		if (valueOrDefault != 0 && val.PlayerId != valueOrDefault)
		{
			return;
		}
		ActionOpenSystemParam protoParams = val.Param;
		if (protoParams == null)
		{
			return;
		}
		ActionOpenSystemType actionOpenType = protoParams.ActionOpenType;
		switch (actionOpenType - 1)
		{
		case 0:
		{
			OpenSystemBoardData openSystemBoardData = protoParams.OpenSystemBoardData;
			if (openSystemBoardData == null)
			{
				Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "ActionOpenSystemBoardNotify:打开带返回值的确认框时，服务端下发参数为空", default(ReadOnlySpan<(string, object)>));
				break;
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)openSystemBoardData.BoardId);
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				OpenSystemBoardResultRequest(0, protoParams.IncId);
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				OpenSystemBoardResultRequest(1, protoParams.IncId);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			break;
		}
		case 1:
		{
			SoaringChallengeData soaringChallengeData = protoParams.SoaringChallengeData;
			if (soaringChallengeData == null)
			{
				Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "ActionOpenSystemBoardNotify:打开翱翔结算时，服务端下发参数为空", default(ReadOnlySpan<(string, object)>));
				break;
			}
			FlySettlementViewParams param2 = new FlySettlementViewParams(soaringChallengeData.Score, soaringChallengeData.RankS, soaringChallengeData.RankA, soaringChallengeData.RankB, GeneralLogicTreeModel.Instance.HistorySoarScore, protoParams.IncId);
			UiManager.Instance.OpenView(EUiViewName.FlySettlementView, param2);
			break;
		}
		case 2:
		{
			FishingHandInData fishingHandInData = protoParams.FishingHandInData;
			if (fishingHandInData == null)
			{
				Log.Instance.Error((ELogModule)154, (ELogAuthor)10, "ActionOpenSystemBoardNotify:打开捕鱼交付界面时，服务端下发参数为空", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				FishingController.Instance.OpenDockyardInteractView(fishingHandInData.HandInId, protoParams.IncId);
			}
			break;
		}
		case 3:
		{
			GreatSwordChallengeData greatSwordChallengeData = protoParams.GreatSwordChallengeData;
			if (greatSwordChallengeData == null)
			{
				Log.Instance.Error((ELogModule)154, (ELogAuthor)89, "ActionOpenSystemBoardNotify:打开大剑挑战时，服务端下发参数为空", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				GreatSwordController.Instance.RequestGreatSwordInfoAndOpenView(greatSwordChallengeData.Id, protoParams.IncId);
			}
			break;
		}
		case 4:
		{
			InfrHandInData infrHandInData = protoParams.InfrHandInData;
			if (infrHandInData == null)
			{
				Log.Instance.Error((ELogModule)302, (ELogAuthor)87, "ActionOpenSystemBoardNotify:打开基建交付时，服务端下发参数为空", default(ReadOnlySpan<(string, object)>));
			}
			else if (CreatureModel.Instance.GetIsLoadingScene())
			{
				GeneralLogicTreeController.Instance.OpenSystemBoardResultRequest(0, protoParams.IncId);
			}
			else
			{
				InfrastructureController.Instance.OpenMaterialDelivery(infrHandInData.Type, infrHandInData.Id, protoParams.IncId, InfrastructureDefine.EMaterialDeliveryOpenSource.BigWorld);
			}
			break;
		}
		case 5:
		{
			MotorRaceChallengeData motorRaceChallengeData = protoParams.MotorRaceChallengeData;
			if (motorRaceChallengeData == null)
			{
				Log.Instance.Error((ELogModule)302, (ELogAuthor)72, "ActionOpenSystemBoardNotify:打开摩托模拟赛结算时，服务端下发参数为空", default(ReadOnlySpan<(string, object)>));
				break;
			}
			MotorSettlementViewParams param3 = new MotorSettlementViewParams(motorRaceChallengeData.Score, motorRaceChallengeData.RankS, motorRaceChallengeData.RankA, motorRaceChallengeData.RankB, protoParams.IncId);
			UiManager.Instance.OpenView(EUiViewName.MotorRaceSettlementView, param3);
			break;
		}
		case 7:
		{
			GiantSystemBoardData giantSystemBoardData = protoParams.GiantSystemBoardData;
			if (giantSystemBoardData == null)
			{
				Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "ActionOpenSystemBoardNotify:打开巨人交付界面时，服务端下发参数为空", default(ReadOnlySpan<(string, object)>));
				break;
			}
			GiantSystemCollectOpenParam param = new GiantSystemCollectOpenParam
			{
				EcoType = (GiantEcoNetType)giantSystemBoardData.GiantEcoType,
				IncId = protoParams.IncId
			};
			UiManager.Instance.OpenView(EUiViewName.GiantSystemCollectView, param);
			break;
		}
		case 6:
			break;
		}
	}

	public void OpenSystemBoardResultRequest(int result, int incId)
	{
		int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
		OpenSystemBoardResultRequest val = OpenSystemBoardResultRequest.Create();
		val.PlayerId = valueOrDefault;
		val.Result = result;
		val.IncId = incId;
		Net.Instance.Call((ERequestMessageId)24936, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			OpenSystemBoardResultResponse val2 = (OpenSystemBoardResultResponse)msg;
			if ((int)val2.Code != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 23490, null, showToScreen: false);
			}
		}), 0);
	}
}
