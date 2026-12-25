using System;
using System.Collections.Generic;
using Aki.Game.NewWorld.MechaScore.UI;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace Aki.Game.NewWorld.MechaScore;

[Controller(0)]
[TickController(0)]
public sealed class MechaScoreController : ControllerBase
{
	private const float SCORE_UI_OPEN_RETRY_DELAY_MS = 200f;

	private readonly Queue<MechaScoreUiCommand> PendingUiCommands = new Queue<MechaScoreUiCommand>();

	private readonly Dictionary<int, MechaScorePerformData> ActiveContinuousPerforms = new Dictionary<int, MechaScorePerformData>();

	private bool IsOpeningScoreFloatTips;

	private float PendingMultiplier = 1f;

	private TimerHandle? ScoreUiOpenRetryTimer;

	private MechaScoreSession? Session;

	private MechaScoreFinishLogData? CurrentResultLogData;

	private int UiSessionGeneration;

	private readonly Dictionary<int, int> DebugAccumulatedScores = new Dictionary<int, int>();

	private static MechaScoreController? _Instance;

	public int LocalEstimatedTotal => Session?.LocalEstimatedTotal ?? 0;

	public bool IsRunning => Session != null;

	public float CurrentMultiplier => Session?.MultiplierTracker.CurrentMultiplier ?? 1f;

	public bool IsUiPerformSuppressed { get; set; }

	public bool IsAudioPerformSuppressed { get; set; }

	public static MechaScoreController Instance => _Instance;

	public void OnStart(BaseBehaviorTree tree, int nodeId, List<IQuestMechaTrackScore> stats)
	{
		if (stats.Count <= 0)
		{
			return;
		}
		long treeIncId = tree.TreeIncId;
		if (IsRunning)
		{
			if (Session.OwningTreeIncId == treeIncId && Session.OwningNodeId == nodeId)
			{
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("旧TreeIncId", Session.OwningTreeIncId);
			buffer[1] = ("旧NodeId", Session.OwningNodeId);
			buffer[2] = ("新TreeIncId", treeIncId);
			buffer[3] = ("新NodeId", nodeId);
			instance.Warn((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:新归属开启,先停止旧归属", (ReadOnlySpan<(string, object)>)buffer);
			StopInternal();
		}
		MechaScoreSession mechaScoreSession = MechaScoreSessionBuilder.TryBuild(tree, nodeId, stats, OnScoreHit, OnContinuousPerformEnd, (MechaScoreSession source) => Session == source);
		if (mechaScoreSession == null)
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		SceneTeamItem? getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem == null || !getCurrentTeamItem.IsMecha() || getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("TreeIncId", treeIncId);
			buffer2[1] = ("NodeId", nodeId);
			instance2.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:当前操控角色未处于机甲状态,已跳过计分模块开启", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		Session = mechaScoreSession;
		CurrentResultLogData = new MechaScoreFinishLogData
		{
			i_config_id = tree.TreeConfigId
		};
		UiSessionGeneration++;
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnVehicleChanged);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnVehicleChanged);
		EventSystem.Instance.Add<float>(EEventName.OnMechaScoreMultiplierChange, OnMultiplierChanged);
		mechaScoreSession.Context.OwnerEntityHandle = getCurrentEntity;
		foreach (IMechaScoreDetector detector in mechaScoreSession.Detectors)
		{
			detector.Bind(mechaScoreSession.Context);
		}
		mechaScoreSession.MultiplierBinder.Bind(mechaScoreSession.Context);
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
		buffer3[0] = ("TreeOwnerId", mechaScoreSession.OwningTreeOwnerId);
		buffer3[1] = ("TreeIncId", treeIncId);
		buffer3[2] = ("NodeId", nodeId);
		buffer3[3] = ("计分组数量", mechaScoreSession.ConfigCaches.Count);
		buffer3[4] = ("统计项数量", stats.Count);
		instance3.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:系统已开启", (ReadOnlySpan<(string, object)>)buffer3);
	}

	public void OnStop(long treeIncId, int nodeId, bool isNodeCompletedSuccess)
	{
		if (IsRunning && treeIncId == Session.OwningTreeIncId && nodeId == Session.OwningNodeId)
		{
			StopInternal(isNodeCompletedSuccess);
		}
	}

	public void OnOwningTreeRemoved(long treeIncId)
	{
		if (IsRunning && treeIncId == Session.OwningTreeIncId)
		{
			Log.Instance.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:归属行为树已移除,兜底关闭系统", new ReadOnlySpan<(string, object)>(("TreeIncId", (object)treeIncId)));
			StopInternal();
		}
	}

	public void ForceStop()
	{
		if (IsRunning)
		{
			StopInternal();
		}
	}

	protected override bool OnLeaveLevel()
	{
		ForceStop();
		return true;
	}

	protected override bool OnChangeMode()
	{
		ForceStop();
		return true;
	}

	protected override bool OnClear()
	{
		ForceStop();
		return true;
	}

	protected override void OnTick(float delta)
	{
		MechaScoreSession session = Session;
		if (session == null || Time.Instance.TimeDilation <= 0f || Time.Instance.FlowTimeDilation <= 0f)
		{
			return;
		}
		long nowMs = (long)Time.Instance.FlowTime;
		foreach (IMechaScoreDetector detector in session.Detectors)
		{
			detector.Tick(nowMs);
			if (Session != session)
			{
				return;
			}
		}
		session.Reporter.Tick(nowMs);
	}

	private void StopInternal(bool isNodeCompletedSuccess = false)
	{
		MechaScoreSession session = Session;
		if (session == null)
		{
			return;
		}
		MechaScoreFinishLogData currentResultLogData = CurrentResultLogData;
		Session = null;
		CurrentResultLogData = null;
		if (currentResultLogData != null)
		{
			currentResultLogData.i_result_type = (isNodeCompletedSuccess ? 1 : 0);
			currentResultLogData.i_score = session.LocalEstimatedTotal;
		}
		session.Reporter.Flush();
		EventSystem.Instance.Remove<float>(EEventName.OnMechaScoreMultiplierChange, OnMultiplierChanged);
		foreach (IMechaScoreDetector detector in session.Detectors)
		{
			detector.Unbind();
		}
		session.MultiplierBinder.Unbind();
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnVehicleChanged);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnVehicleChanged);
		PendingUiCommands.Clear();
		ActiveContinuousPerforms.Clear();
		IsOpeningScoreFloatTips = false;
		CancelScoreUiOpenRetry();
		PendingMultiplier = 1f;
		UiSessionGeneration++;
		if (UiManager.Instance.IsViewOpen(EUiViewName.MechaScoreFloatTips))
		{
			UiManager.Instance.CloseView(EUiViewName.MechaScoreFloatTips);
		}
		if (UiManager.Instance.GetViewByName(EUiViewName.MechaScoreCountDownFloatTips) is MechaScoreCountDownFloatTips mechaScoreCountDownFloatTips && mechaScoreCountDownFloatTips.IsOwnedBy(session.OwningTreeIncId))
		{
			UiManager.Instance.CloseViewById(mechaScoreCountDownFloatTips.GetViewId());
		}
		if (currentResultLogData != null)
		{
			LogReportController.Instance.LogReport(currentResultLogData);
		}
	}

	private void OnScoreHit(MechaScoreSession session, MechaScoreRule rule)
	{
		if (Session != session)
		{
			return;
		}
		float currentMultiplier = session.MultiplierTracker.CurrentMultiplier;
		if (!float.IsFinite(currentMultiplier) || currentMultiplier <= 0f || currentMultiplier > 10f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ScoreId", rule.ScoreId);
			buffer[1] = ("Multiplier", currentMultiplier);
			instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:当前倍率非法,已忽略本次计分", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		int num = 1000000 - session.LocalEstimatedTotal;
		if (num > 0)
		{
			int num2 = (int)MathF.Min(MathF.Round((float)rule.ScoreValue * currentMultiplier), num);
			if (num2 > 0)
			{
				session.LocalEstimatedTotal += num2;
				int num3 = session.AccumulatedScoreByScoreId.GetValueOrDefault(rule.ScoreId, 0) + num2;
				session.AccumulatedScoreByScoreId[rule.ScoreId] = num3;
				session.Reporter.Enqueue(new MechaScoreHit
				{
					GroupId = rule.ReportGroupId,
					Score = num2
				});
				PlayPerform(rule, num2, num3, currentMultiplier);
			}
		}
	}

	private void PlayPerform(MechaScoreRule rule, int finalScore, int accumulatedScore, float multiplier)
	{
		bool flag = rule.EventType == EMechaScoreEventType.TagDetection && rule.TagScoreType == EMechaScoreTagScoreType.Continuous;
		MechaScorePerformData mechaScorePerformData = new MechaScorePerformData
		{
			GroupId = rule.ReportGroupId,
			ScoreId = rule.ScoreId,
			UiStyleType = rule.UiStyleType,
			FinalScore = finalScore,
			AccumulatedScore = accumulatedScore,
			Multiplier = multiplier,
			IsContinuous = flag,
			Tid = rule.Tid,
			ScoreItemStyleType = rule.ScoreItemStyleType,
			StyleUpgradeThreshold = rule.StyleUpgradeThreshold
		};
		if (flag)
		{
			ActiveContinuousPerforms[rule.ScoreId] = new MechaScorePerformData
			{
				GroupId = mechaScorePerformData.GroupId,
				ScoreId = mechaScorePerformData.ScoreId,
				UiStyleType = mechaScorePerformData.UiStyleType,
				FinalScore = mechaScorePerformData.FinalScore,
				AccumulatedScore = mechaScorePerformData.AccumulatedScore,
				Multiplier = mechaScorePerformData.Multiplier,
				IsContinuous = true,
				Tid = mechaScorePerformData.Tid,
				ScoreItemStyleType = mechaScorePerformData.ScoreItemStyleType,
				StyleUpgradeThreshold = mechaScorePerformData.StyleUpgradeThreshold
			};
		}
		if (!IsUiPerformSuppressed)
		{
			EventSystem.Instance.Emit(EEventName.OnMechaScorePerform, mechaScorePerformData);
			ShowScorePerform(mechaScorePerformData);
		}
		if (!IsAudioPerformSuppressed && !string.IsNullOrEmpty(rule.WwiseEventName))
		{
			AudioSystem.Instance.PostEvent(rule.WwiseEventName);
		}
	}

	private void ShowScorePerform(MechaScorePerformData data)
	{
		PendingUiCommands.Enqueue(new MechaScoreUiCommand
		{
			Type = EMechaScoreUiCommandType.Perform,
			PerformData = data,
			GroupId = data.GroupId,
			ScoreId = data.ScoreId
		});
		PendingMultiplier = data.Multiplier;
		TryDeliverOrOpenScoreFloatTips();
	}

	private void OnMultiplierChanged(float multiplier)
	{
		if (!IsUiPerformSuppressed)
		{
			PendingMultiplier = multiplier;
			MechaScoreFloatTips usableScoreFloatTips = GetUsableScoreFloatTips();
			if (usableScoreFloatTips != null)
			{
				usableScoreFloatTips.UpdateMultiplier(multiplier);
			}
			else
			{
				TryOpenScoreFloatTips();
			}
		}
	}

	private void OnContinuousPerformEnd(MechaScoreSession session, MechaScoreRule rule)
	{
		if (Session == session)
		{
			EndContinuousPerform(rule.ReportGroupId, rule.ScoreId);
		}
	}

	private void EndContinuousPerform(int groupId, int scoreId)
	{
		ActiveContinuousPerforms.Remove(scoreId);
		MechaScoreUiCommand mechaScoreUiCommand = new MechaScoreUiCommand
		{
			Type = EMechaScoreUiCommandType.EndContinuous,
			GroupId = groupId,
			ScoreId = scoreId
		};
		MechaScoreFloatTips usableScoreFloatTips = GetUsableScoreFloatTips();
		if (usableScoreFloatTips != null)
		{
			usableScoreFloatTips.PushCommand(mechaScoreUiCommand);
		}
		else
		{
			PendingUiCommands.Enqueue(mechaScoreUiCommand);
		}
	}

	private void TryDeliverOrOpenScoreFloatTips()
	{
		if (!IsOpeningScoreFloatTips)
		{
			MechaScoreFloatTips usableScoreFloatTips = GetUsableScoreFloatTips();
			if (usableScoreFloatTips != null)
			{
				DeliverPendingCommands(usableScoreFloatTips);
			}
			else
			{
				TryOpenScoreFloatTips();
			}
		}
	}

	private void TryOpenScoreFloatTips()
	{
		if (IsOpeningScoreFloatTips)
		{
			return;
		}
		if (UiManager.Instance.IsViewCreating(EUiViewName.MechaScoreFloatTips))
		{
			ScheduleScoreUiOpenRetry();
			return;
		}
		CancelScoreUiOpenRetry();
		int pendingCommandCount = PendingUiCommands.Count;
		MechaScoreUiCommand[] array = PendingUiCommands.ToArray();
		HashSet<int> pendingPerformScoreIds = NoLinq.ToHashSet<int>(NoLinq.Select<MechaScoreUiCommand, int>(NoLinq.Where<MechaScoreUiCommand>((IEnumerable<MechaScoreUiCommand>)array, (Func<MechaScoreUiCommand, bool>)((MechaScoreUiCommand command) => command.Type == EMechaScoreUiCommandType.Perform)), (Func<MechaScoreUiCommand, int>)((MechaScoreUiCommand command) => command.ScoreId)));
		MechaScoreUiCommand[] initialCommands = NoLinq.ConcatToArray<MechaScoreUiCommand>(NoLinq.Select<MechaScorePerformData, MechaScoreUiCommand>(NoLinq.Where<MechaScorePerformData>((IEnumerable<MechaScorePerformData>)ActiveContinuousPerforms.Values, (Func<MechaScorePerformData, bool>)((MechaScorePerformData data) => !pendingPerformScoreIds.Contains(data.ScoreId))), (Func<MechaScorePerformData, MechaScoreUiCommand>)((MechaScorePerformData data) =>
		{
			MechaScorePerformData mechaScorePerformData = new MechaScorePerformData
			{
				GroupId = data.GroupId,
				ScoreId = data.ScoreId,
				UiStyleType = data.UiStyleType,
				FinalScore = 0,
				AccumulatedScore = 0,
				Multiplier = data.Multiplier,
				IsContinuous = true,
				Tid = data.Tid,
				ScoreItemStyleType = data.ScoreItemStyleType,
				StyleUpgradeThreshold = data.StyleUpgradeThreshold
			};
			return new MechaScoreUiCommand
			{
				Type = EMechaScoreUiCommandType.Perform,
				PerformData = mechaScorePerformData,
				GroupId = mechaScorePerformData.GroupId,
				ScoreId = mechaScorePerformData.ScoreId
			};
		})), (IEnumerable<MechaScoreUiCommand>)array);
		IsOpeningScoreFloatTips = true;
		int generation = UiSessionGeneration;
		SkipClosingScoreFloatTips();
		UiManager.Instance.OpenView(EUiViewName.MechaScoreFloatTips, new MechaScoreFloatTipsParam
		{
			InitialCommands = initialCommands,
			InitialMultiplier = PendingMultiplier
		}, (bool success, int viewId) =>
		{
			if (generation != UiSessionGeneration)
			{
				if (success)
				{
					UiManager.Instance.CloseViewById(viewId, (bool _) =>
					{
						if (Session != null && PendingUiCommands.Count > 0)
						{
							TryOpenScoreFloatTips();
						}
					});
				}
				else if (Session != null)
				{
					ScheduleScoreUiOpenRetry();
				}
			}
			else
			{
				IsOpeningScoreFloatTips = false;
				if (!success)
				{
					ScheduleScoreUiOpenRetry();
				}
				else if (UiManager.Instance.GetView(viewId) is MechaScoreFloatTips { WaitToDestroy: false, IsDestroyOrDestroying: false, IsHideOrHiding: false, IsShow: not false } mechaScoreFloatTips)
				{
					for (int num = 0; num < pendingCommandCount; num++)
					{
						if (PendingUiCommands.Count <= 0)
						{
							break;
						}
						PendingUiCommands.Dequeue();
					}
					CancelScoreUiOpenRetry();
					DeliverPendingCommands(mechaScoreFloatTips);
				}
				else
				{
					UiManager.Instance.CloseViewById(viewId);
					ScheduleScoreUiOpenRetry();
				}
			}
		});
	}

	private void ScheduleScoreUiOpenRetry()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		if (Session == null || ScoreUiOpenRetryTimer != null)
		{
			return;
		}
		ScoreUiOpenRetryTimer = TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
		{
			ScoreUiOpenRetryTimer = null;
			if (Session != null)
			{
				TryDeliverOrOpenScoreFloatTips();
			}
		}), 200f, (Stat)null, (string)null, true, 1f);
	}

	private void CancelScoreUiOpenRetry()
	{
		if (ScoreUiOpenRetryTimer != null)
		{
			TimerSystem.FlowTimeInstance.Remove(ScoreUiOpenRetryTimer);
			ScoreUiOpenRetryTimer = null;
		}
	}

	private void DeliverPendingCommands(MechaScoreFloatTips view)
	{
		view.UpdateMultiplier(PendingMultiplier);
		while (PendingUiCommands.Count > 0 && !view.WaitToDestroy)
		{
			view.PushCommand(PendingUiCommands.Dequeue());
		}
	}

	private static void SkipClosingScoreFloatTips()
	{
		if (!UiManager.Instance.GetNameToViewSetMap().TryGetValue(EUiViewName.MechaScoreFloatTips, out HashSet<UiViewBase> value))
		{
			return;
		}
		UiViewBase[] array = NoLinq.ToArray<UiViewBase>((IEnumerable<UiViewBase>)value);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] is MechaScoreFloatTips { IsClosingWindow: not false } mechaScoreFloatTips)
			{
				mechaScoreFloatTips.SkipCloseAnimation();
			}
		}
	}

	private static MechaScoreFloatTips? GetUsableScoreFloatTips()
	{
		if (!(UiManager.Instance.GetViewByName(EUiViewName.MechaScoreFloatTips) is MechaScoreFloatTips { WaitToDestroy: false, IsDestroyOrDestroying: false, IsHideOrHiding: false, IsClosingWindow: false, IsShow: not false } mechaScoreFloatTips))
		{
			return null;
		}
		return mechaScoreFloatTips;
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		MechaScoreSession session = Session;
		if (session != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("TreeIncId", session.OwningTreeIncId);
			buffer[1] = ("NodeId", session.OwningNodeId);
			buffer[2] = ("原实体Id", oldEntity?.Id ?? 0);
			buffer[3] = ("新实体Id", newEntity?.Id ?? 0);
			buffer[4] = ("本地累计分", session.LocalEstimatedTotal);
			instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:玩法中途发生换人/上下机甲,违反本玩法约束,已停止计分", (ReadOnlySpan<(string, object)>)buffer);
			ForceStop();
		}
	}

	private void OnVehicleChanged(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (IsRunning && info.IsDriver && info.IsRolePassenger(control: true))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TreeIncId", Session.OwningTreeIncId);
			buffer[1] = ("NodeId", Session.OwningNodeId);
			buffer[2] = ("机甲实体Id", ((ObjectBase)(info.VehicleEntity?)).Id ?? 0);
			buffer[3] = ("是否换人触发", byChangeRole);
			instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:玩法中途发生机甲驾驶状态变化,已停止计分", (ReadOnlySpan<(string, object)>)buffer);
			ForceStop();
		}
	}

	public void DebugShowScorePerform(MechaScorePerformData data)
	{
		int num = DebugAccumulatedScores.GetValueOrDefault(data.ScoreId, 0) + data.FinalScore;
		DebugAccumulatedScores[data.ScoreId] = num;
		data.AccumulatedScore = num;
		ShowScorePerform(data);
	}

	public void DebugUpdateMultiplier(float multiplier)
	{
		OnMultiplierChanged(multiplier);
	}

	public void DebugEndContinuousPerform(int groupId, int scoreId)
	{
		EndContinuousPerform(groupId, scoreId);
	}

	public static MechaScoreController GetOrCreateInstance()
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
		_Instance = new MechaScoreController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechaScoreController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
