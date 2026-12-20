using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class QuestTreeController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CJumpToQuestOutOfThisChapter_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeController _003C_003E4__this;

		public QuestTreeNodeData node;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeController questTreeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				UiLayer.Instance.SetShowMaskLayer("QuestNodeGoto", show: true);
				questTreeController.CloseNodeDetailView();
				QuestTreeChapterData chapterDataById = QuestTreeModel.Instance.GetChapterDataById(node.ChapterId);
				if (chapterDataById != null)
				{
					UniTask val2 = QuestTreeModel.Instance.ViewModelChapter.RefreshViewByData(chapterDataById);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CJumpToQuestOutOfThisChapter_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00bb;
				}
				UiLayer.Instance.SetShowMaskLayer("QuestNodeGoto", show: false);
				goto end_IL_000e;
				IL_00bb:
				val.GetResult();
				QuestTreeModel.Instance.ViewModelChapter.SelectData(node);
				UiLayer.Instance.SetShowMaskLayer("QuestNodeGoto", show: false);
				questTreeController.OpenNodeDetailView(node);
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

	private static QuestTreeController? _Instance;

	public bool IsGmSetAllNodeFinish
	{
		get
		{
			bool result = false;
			UKuroVariableFunctionLibrary.GetBoolValue("Gm_QuestTreeNode_Finish", ref result);
			return result;
		}
	}

	public static QuestTreeController Instance => _Instance;

	public void OpenMainView()
	{
		UiManager.Instance.OpenView(EUiViewName.QuestTreeMainView);
	}

	public void OpenChapterView(int chapterId, int? id, int? chronicleZoneId = null)
	{
		QuestTreeChapterViewParam param = new QuestTreeChapterViewParam
		{
			ChapterId = chapterId,
			NodeId = id,
			ChronicleZoneId = chronicleZoneId
		};
		UiManager.Instance.OpenView(EUiViewName.QuestTreeChapterView, param);
	}

	public void OpenNodeDetailView(QuestTreeNodeData node)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.QuestTreeNodeDetailView) is QuestTreeNodeDetailView questTreeNodeDetailView)
		{
			questTreeNodeDetailView.ChangeData(node);
		}
		UiManager.Instance.OpenView(EUiViewName.QuestTreeNodeDetailView, node);
	}

	public void CloseNodeDetailView()
	{
		UiManager.Instance.CloseView(EUiViewName.QuestTreeNodeDetailView);
	}

	public void OpenAvailableListView(List<QuestTreeNodeData> data)
	{
		UiManager.Instance.OpenView(EUiViewName.QuestTreeAvailableListView, data);
	}

	public void TrackNode(QuestTreeNodeData node, bool gotoAfterTrack = true)
	{
		int questId = node.QuestId;
		ESetTrackResult eSetTrackResult = QuestNewController.Instance.RequestTrackQuest(questId, bTrack: true, ERequestTrackOperate.Manual);
		EventSystem.Instance.Emit(EEventName.QuestTreeNodeDataUpdate, node);
		switch (eSetTrackResult)
		{
		case ESetTrackResult.QuestNotExist:
			return;
		case ESetTrackResult.QuestIsSuspend:
			ScrollingTipsController.Instance.ShowTipsByTextId("Task_NoSwitch_Tips");
			return;
		case ESetTrackResult.QuestNotCanShowTrackExpression:
			ScrollingTipsController.Instance.ShowTipsById("FollowQuestStepGuide");
			return;
		case ESetTrackResult.FocusModeCanNotTrackOtherQuest:
			return;
		}
		if (gotoAfterTrack)
		{
			GotoNode(node);
		}
	}

	public bool GotoNode(QuestTreeNodeData node)
	{
		return GotoNodeByQuestId(node.QuestId);
	}

	public bool GotoNodeNyQuestId(int questId)
	{
		return GotoNodeByQuestId(questId);
	}

	public bool GotoNodeByQuestId(int questId)
	{
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		Quest quest = QuestNewModel.Instance.GetQuest(questId);
		if (quest == null)
		{
			return false;
		}
		ITrackCustomBoard currentTrackCustomBoard = quest.GetCurrentTrackCustomBoard();
		if (((currentTrackCustomBoard != null) ? currentTrackCustomBoard.TrackPhoneMessageBoard : null) != null && QuestUtil.Instance.HandleTrackCustomBoard(currentTrackCustomBoard))
		{
			UiManager.Instance.CloseView(EUiViewName.QuestTreeNodeDetailView);
			return true;
		}
		List<BehaviorNodeBase> currentActiveChildQuestNodes = quest.GetCurrentActiveChildQuestNodes();
		if (currentActiveChildQuestNodes == null || currentActiveChildQuestNodes.Count == 0)
		{
			return false;
		}
		bool flag;
		foreach (BehaviorNodeBase item in currentActiveChildQuestNodes)
		{
			int? defaultMark = quest.GetDefaultMark(item.NodeId);
			flag = ((!defaultMark.HasValue || defaultMark.GetValueOrDefault() == 0) ? true : false);
			if (flag)
			{
				continue;
			}
			if (MapUtil.GetDungeonsRelation(CreatureModel.Instance.GetInstanceId(), quest.DungeonId) == EDungeonRelationType.SameDungeon)
			{
				float trackDistanceByMarkId = MapUtil.GetTrackDistanceByMarkId(defaultMark.GetValueOrDefault());
				if (trackDistanceByMarkId == 0f)
				{
					continue;
				}
				int num = ConfigCommonParamById.GetIntConfig("QuestTrackNeedOpenWordMapDistance") ?? 50;
				if (trackDistanceByMarkId < (float)num)
				{
					UiManager.Instance.ResetToBattleView();
					flag = true;
					goto IL_01e8;
				}
			}
			WorldMapViewOpenParams param = new WorldMapViewOpenParams();
			param.MarkType = EMarkType.Quest;
			param.MarkId = defaultMark;
			param.IsNotFocusTween = true;
			param.OpenFogId = 0;
			UiLayer.Instance.SetShowMaskLayer("QuestNodeGoto", show: true);
			if (UiManager.Instance.GetViewByName(EUiViewName.WorldMapView) != null)
			{
				UniTaskExtensions.ContinueWith<bool>(UiManager.Instance.CloseViewAsync(EUiViewName.WorldMapView), (Action<bool>)((bool _) =>
				{
					OpenWorldMapView();
				}));
			}
			else
			{
				OpenWorldMapView();
			}
			UiManager.Instance.CloseView(EUiViewName.QuestTreeNodeDetailView);
			flag = true;
			goto IL_01e8;
			void OpenWorldMapView()
			{
				UiManager.Instance.OpenView(EUiViewName.WorldMapView, param, (bool _, int _) =>
				{
					UiLayer.Instance.SetShowMaskLayer("QuestNodeGoto", show: false);
				});
			}
		}
		ScrollingTipsController.Instance.ShowTipsById("FollowQuestStepGuide");
		return false;
		IL_01e8:
		return flag;
	}

	public void CancelTrackNode(QuestTreeNodeData node)
	{
		QuestNewController.Instance.RequestTrackQuest(node.QuestId, bTrack: false, ERequestTrackOperate.Manual, ESetTrackReason.None, () =>
		{
			EventSystem.Instance.Emit(EEventName.QuestTreeNodeDataUpdate, node);
		});
	}

	public void TrackOrGotoNode(QuestTreeNodeData node)
	{
		QuestNewModel instance = QuestNewModel.Instance;
		int questId = node.QuestId;
		Quest quest = instance.GetQuest(questId);
		if (quest == null)
		{
			return;
		}
		switch (instance.GetQuestSpecialState(quest))
		{
		case EQuestSpecialState.Suspend:
		{
			if (instance.IsInFocusMode() && !instance.IsInFocusOnQuest(questId))
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FocusModeSwitchToCommonQuest);
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					int curFocusQuestId = QuestNewModel.Instance.GetCurFocusQuestId();
					QuestNewController.Instance.RequestCancelQuestFocusMode(curFocusQuestId, () =>
					{
						GeneralLogicTreeController.Instance.RequestForcedOccupation(quest.TreeId.GetValueOrDefault(), () =>
						{
							TrackNode(node);
						});
					});
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				break;
			}
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.QuestForceOccupy);
			confirmBoxDataNew2.FunctionMap[2] = () =>
			{
				GeneralLogicTreeController.Instance.RequestForcedOccupation(quest.TreeId.GetValueOrDefault(), () =>
				{
					TrackNode(node);
				});
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
			break;
		}
		case EQuestSpecialState.LockByLackResource:
			QuestNewController.Instance.SetVideoResourceDownloadTriggerId(quest.Id);
			SubPackageDownLoadModel.Instance.OpenSubPackageByQuest(quest.Id);
			break;
		case EQuestSpecialState.ResourceReadyButLock:
			QuestNewController.Instance.ConfirmQuestResourceRequest(quest.Id, () =>
			{
				EventSystem.Instance.Emit(EEventName.QuestTreeNodeDataUpdate, node);
			});
			break;
		case EQuestSpecialState.LockByFocusMode:
		{
			ConfirmBoxDataNew confirmBoxDataNew4 = new ConfirmBoxDataNew(EConfirmBoxConfigId.FocusModeSwitchToCommonQuest);
			confirmBoxDataNew4.FunctionMap[2] = () =>
			{
				int curFocusQuestId = QuestNewModel.Instance.GetCurFocusQuestId();
				QuestNewController.Instance.RequestCancelQuestFocusMode(curFocusQuestId, () =>
				{
					QuestNewController.Instance.RequestAcceptFocusWaitQuest(quest.Id, () =>
					{
						GotoNode(node);
						EventSystem.Instance.Emit(EEventName.QuestTreeNodeDataUpdate, node);
					});
				});
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew4);
			break;
		}
		case EQuestSpecialState.NotInFocusModeButLock:
			QuestNewController.Instance.RequestAcceptFocusWaitQuest(quest.Id, () =>
			{
				EventSystem.Instance.Emit(EEventName.QuestTreeNodeDataUpdate, node);
			});
			break;
		case EQuestSpecialState.FocusOtherQuest:
		{
			ConfirmBoxDataNew confirmBoxDataNew3 = new ConfirmBoxDataNew(EConfirmBoxConfigId.FocusModeSwitchConfirm);
			confirmBoxDataNew3.FunctionMap[2] = () =>
			{
				QuestNewController.Instance.RequestSetQuestFocusMode(quest.Id, (bool _) =>
				{
					TrackNode(node);
				});
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew3);
			break;
		}
		default:
			if (node.IsTracking)
			{
				GotoNode(node);
			}
			else
			{
				TrackNode(node);
			}
			break;
		}
	}

	public int? TryAddMapMarkForNode(QuestTreeNodeData node)
	{
		return TryAddMapMarkForQuestId(node.QuestId);
	}

	public int? TryAddMapMarkForQuestId(int questId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		IQuest questConfig = QuestNewModel.Instance.GetQuestConfig(questId);
		if (questConfig == null)
		{
			return null;
		}
		IAddInteractOption addInteractOption = questConfig.AddInteractOption;
		Nullable questTypeConfig = QuestNewConfig.Instance.GetQuestTypeConfig((int)questConfig.Type);
		if (addInteractOption == null || !questTypeConfig.HasValue)
		{
			return null;
		}
		QuestUtil instance = QuestUtil.Instance;
		QuestType value = questTypeConfig.Value;
		int? questMarkId = instance.GetQuestMarkId(value.MainId, questId);
		if ((!questMarkId.HasValue || questMarkId.GetValueOrDefault() == 0) ? true : false)
		{
			return null;
		}
		if (QuestNewModel.Instance.QuestIdToExternalAddedQuestMarkId.TryGetValue(questId, out var value2) && value2 != 0)
		{
			return value2;
		}
		QuestMarkCreateInfo info = new QuestMarkCreateInfo(new QuestMarkCreateParams
		{
			TrackTarget = addInteractOption.EntityId,
			MarkConfigId = questMarkId.Value,
			MarkType = EMarkType.Quest,
			TrackSource = ETrackSource.Quest,
			TreeId = questId,
			NodeId = 0,
			EntityConfigId = addInteractOption.EntityId,
			MapAndDungeonInfo = new MapAndDungeonInfo
			{
				DungeonId = questConfig.DungeonId
			}
		});
		int value3 = MapModel.Instance.CreateMapMark(info);
		QuestNewModel.Instance.QuestIdToExternalAddedQuestMarkId[questId] = value3;
		return value3;
	}

	public void JumpToQuest(int questId)
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		QuestTreeNodeData nodeDataFromQuestId = QuestTreeModel.Instance.GetNodeDataFromQuestId(questId);
		if (nodeDataFromQuestId == null)
		{
			if (GotoNodeByQuestId(questId))
			{
				return;
			}
			UiManager.Instance.CloseView(EUiViewName.QuestTreeNodeDetailView);
			Quest quest = QuestNewModel.Instance.GetQuest(questId);
			int? num = null;
			if (quest != null && quest.GetCanAcceptMapMarkId() > 0)
			{
				num = quest.GetCanAcceptMapMarkId();
			}
			int? num2 = num;
			if (!num2.HasValue)
			{
				num = TryAddMapMarkForQuestId(questId);
			}
			WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
			if (num > 0)
			{
				worldMapViewOpenParams.MarkType = EMarkType.Quest;
				worldMapViewOpenParams.MarkId = num;
			}
			else
			{
				worldMapViewOpenParams.MarkType = EMarkType.None;
				worldMapViewOpenParams.MarkId = 0;
			}
			worldMapViewOpenParams.OpenFogId = 0;
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, worldMapViewOpenParams, (bool isSuccess, int _) =>
			{
				if (isSuccess)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("QuestTree_NotTreeNode_Unavailable");
				}
			});
		}
		else if (nodeDataFromQuestId.State == EQuestTreeNodeState.None)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("QuestTree_NotTreeNode_Unavailable");
		}
		else if (QuestTreeModel.Instance.ViewModelChapter.SelectedData?.ChapterId == nodeDataFromQuestId.ChapterId)
		{
			QuestTreeModel.Instance.ViewModelChapter.SelectData(nodeDataFromQuestId);
			OpenNodeDetailView(nodeDataFromQuestId);
		}
		else
		{
			UniTaskExtensions.Forget(JumpToQuestOutOfThisChapter(nodeDataFromQuestId));
		}
	}

	[AsyncStateMachine(typeof(_003CJumpToQuestOutOfThisChapter_003Ed__16))]
	private UniTask JumpToQuestOutOfThisChapter(QuestTreeNodeData node)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CJumpToQuestOutOfThisChapter_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.node = node;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CJumpToQuestOutOfThisChapter_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void GmSetAllNodeFinish()
	{
		UKuroVariableFunctionLibrary.RemoveBoolValue("Gm_QuestTreeNode_Finish");
		UKuroVariableFunctionLibrary.SetBoolValue("Gm_QuestTreeNode_Finish", true);
	}

	public void GmResetAllNodeFinish()
	{
		UKuroVariableFunctionLibrary.RemoveBoolValue("Gm_QuestTreeNode_Finish");
		UKuroVariableFunctionLibrary.SetBoolValue("Gm_QuestTreeNode_Finish", false);
	}

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<int, int>(EEventName.TsHandleQuestTreeNodeResponse, OnTsHandleQuestTreeNodeResponse);
		Net.Instance.Register((ENotifyMessageId)26666, (Action<IMessage, CallbackStatus>)OnQuestTreeInfoNotify);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.TsHandleQuestTreeNodeResponse, (Delegate)new Action<int, int>(OnTsHandleQuestTreeNodeResponse));
		Net.Instance.UnRegister((ENotifyMessageId)26666);
		return true;
	}

	private void OnQuestTreeInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		QuestTreeInfoNotify val = (QuestTreeInfoNotify)msg;
		QuestTreeModel.Instance.UpdateServerUnlockInfo((IReadOnlyList<int>)val.UnlockChapterIds, (IReadOnlyList<int>)val.UnlockChapterNodeIds);
		foreach (int unlockChapterNodeId in val.UnlockChapterNodeIds)
		{
			QuestTreeNodeData nodeDataFromNodeId = QuestTreeModel.Instance.GetNodeDataFromNodeId(unlockChapterNodeId);
			if (nodeDataFromNodeId != null)
			{
				EventSystem.Instance.Emit(EEventName.QuestTreeNodeDataUpdate, nodeDataFromNodeId);
			}
		}
	}

	private void OnTsHandleQuestTreeNodeResponse(int type, int nodeId)
	{
		QuestTreeNodeData nodeDataFromNodeId = QuestTreeModel.Instance.GetNodeDataFromNodeId(nodeId);
		if (nodeDataFromNodeId == null)
		{
			return;
		}
		switch ((ETsHandleQuestTreeNodeResponseType)type)
		{
		case ETsHandleQuestTreeNodeResponseType.TrackNode:
			QuestNewModel.Instance.SetQuestTrackState(nodeDataFromNodeId.QuestId, bTrack: true);
			EventSystem.Instance.Emit(EEventName.QuestTreeNodeDataUpdate, nodeDataFromNodeId);
			break;
		case ETsHandleQuestTreeNodeResponseType.UpdateNode:
			EventSystem.Instance.Emit(EEventName.QuestTreeNodeDataUpdate, nodeDataFromNodeId);
			break;
		case ETsHandleQuestTreeNodeResponseType.RemoveLockByFocus:
		{
			Quest? quest = QuestNewModel.Instance.GetQuest(nodeDataFromNodeId.QuestId);
			if (quest != null && quest.LockByFocusMode)
			{
				QuestNewModel.Instance.RemovePendingAcceptQuestOnFocusMode(nodeDataFromNodeId.QuestId);
			}
			break;
		}
		case ETsHandleQuestTreeNodeResponseType.RemoveLackResource:
			QuestNewModel.Instance.RemoveLackResourceQuest(nodeDataFromNodeId.QuestId);
			break;
		}
	}

	public void ReportClickNode(QuestTreeNodeData node)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		QuestTreeClickLogEvent questTreeClickLogEvent = new QuestTreeClickLogEvent();
		questTreeClickLogEvent.i_chapter_id = node.ChapterId;
		questTreeClickLogEvent.i_quest_id = node.QuestId;
		questTreeClickLogEvent.i_quest_status = (int)node.State;
		QuestTreeNode config = node.Config;
		questTreeClickLogEvent.i_quest_type = config.QuestType;
		LogReportController.Instance.LogReport(questTreeClickLogEvent);
	}

	public void ReportJump(QuestTreeNodeData node, EQuestTreeLogReportJumpMotion motion)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		QuestTreeJumpLogEvent questTreeJumpLogEvent = new QuestTreeJumpLogEvent();
		questTreeJumpLogEvent.i_chapter_id = node.ChapterId;
		questTreeJumpLogEvent.i_quest_id = node.QuestId;
		questTreeJumpLogEvent.i_quest_status = (int)node.State;
		QuestTreeNode config = node.Config;
		questTreeJumpLogEvent.i_quest_type = config.QuestType;
		questTreeJumpLogEvent.i_motion = (int)motion;
		LogReportController.Instance.LogReport(questTreeJumpLogEvent);
	}

	public static QuestTreeController GetOrCreateInstance()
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
		_Instance = new QuestTreeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuestTreeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
