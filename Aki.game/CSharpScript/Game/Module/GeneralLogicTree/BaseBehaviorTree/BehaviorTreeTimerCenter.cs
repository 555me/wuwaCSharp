using System;
using System.Collections.Generic;
using Aki.Game.Module.GeneralLogicTree.Timer;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree;

public class BehaviorTreeTimerCenter
{
	private const int TICK_INTETVAL_TIME = 20;

	private const int FAILEDRANGE_INTERTVAL = 100;

	private readonly long TreeIncId;

	private readonly Blackboard Blackboard;

	private readonly Dictionary<string, LogicTreeTimerBase> Timers = new Dictionary<string, LogicTreeTimerBase>();

	public BehaviorTreeTimerCenter(long treeIncId, Blackboard blackBoard)
	{
		TreeIncId = treeIncId;
		Blackboard = blackBoard;
	}

	public void Dispose()
	{
		foreach (LogicTreeTimerBase value in Timers.Values)
		{
			value.Destroy();
		}
		Timers.Clear();
	}

	public void UpdateTimerInfo(TimerInfoPb? timerInfo)
	{
		if (timerInfo == null)
		{
			return;
		}
		string timerType = timerInfo.TimerType;
		if (timerInfo.EndTime == 0L)
		{
			EndShowTimer(timerType);
			return;
		}
		long endTime = timerInfo.EndTime;
		if (endTime == 0L)
		{
			EndShowTimer(timerType);
			return;
		}
		long pauseTime = timerInfo.PauseTime;
		StartShowTimer(timerType, endTime, pauseTime, timerInfo.NodeId);
	}

	private void StartShowTimer(string timerType, long endTime, long pauseTime, int nodeId)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected I4, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Invalid comparison between Unknown and I4
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		LogicTreeTimerBase logicTreeTimerBase = null;
		ETimerType val = default;
		if (!ETimerTypeExtensions.TryFromString(timerType, ref val))
		{
			if (timerType == "FailedNodeOutRangeTimerType")
			{
				logicTreeTimerBase = GetTimer(ETimerTypeExtensions.ToEnumString((ETimerType)0));
				double remainTime = GetRemainTime((ETimerType)0);
				if (logicTreeTimerBase == null || remainTime > 10.0)
				{
					logicTreeTimerBase = GetTimer(timerType) as FailRangeTimer;
					if (logicTreeTimerBase == null)
					{
						logicTreeTimerBase = new FailRangeTimer(TreeIncId, timerType, 100.0);
						Timers[timerType] = logicTreeTimerBase;
					}
				}
			}
			else if (timerType == "NpcFarAwayOutRangeTimerType")
			{
				logicTreeTimerBase = GetTimer(ETimerTypeExtensions.ToEnumString((ETimerType)0));
				double remainTime2 = GetRemainTime((ETimerType)0);
				if (logicTreeTimerBase == null || remainTime2 > 10.0)
				{
					logicTreeTimerBase = GetTimer(timerType) as FailRangeTimer;
					if (logicTreeTimerBase == null)
					{
						logicTreeTimerBase = new FailRangeTimer(TreeIncId, timerType, 100.0);
						Timers[timerType] = logicTreeTimerBase;
					}
				}
			}
		}
		else
		{
			switch ((int)val)
			{
			case 0:
			case 2:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
				logicTreeTimerBase = GetTimer(timerType);
				if (logicTreeTimerBase == null)
				{
					BehaviorNodeBase node = Blackboard.GetNode(nodeId);
					ETimerUiType val2 = (ETimerUiType)0;
					string uiTitle = "";
					if (node is QuestFailedBehaviorNode { TimerUiConfig: var timerUiConfig } questFailedBehaviorNode)
					{
						val2 = (ETimerUiType)((timerUiConfig != null) ? ((int)timerUiConfig.UiType) : 0);
						ITimerUiConfig? timerUiConfig2 = questFailedBehaviorNode.TimerUiConfig;
						uiTitle = (string.IsNullOrEmpty((timerUiConfig2 != null) ? timerUiConfig2.TidTitle : null) ? $"{Blackboard.TreeConfigId}-{nodeId}" : (PublicUtil.Instance.GetConfigTextByKey(questFailedBehaviorNode.TimerUiConfig.TidTitle) ?? $"{Blackboard.TreeConfigId}-{nodeId}"));
					}
					else if (node is TimerNode { TimerUiConfig: var timerUiConfig3 } timerNode)
					{
						val2 = (ETimerUiType)((timerUiConfig3 != null) ? ((int)timerUiConfig3.UiType) : 0);
						ITimerUiConfig? timerUiConfig4 = timerNode.TimerUiConfig;
						uiTitle = (string.IsNullOrEmpty((timerUiConfig4 != null) ? timerUiConfig4.TidTitle : null) ? $"{Blackboard.TreeConfigId}-{nodeId}" : (PublicUtil.Instance.GetConfigTextByKey(timerNode.TimerUiConfig.TidTitle) ?? $"{Blackboard.TreeConfigId}-{nodeId}"));
					}
					logicTreeTimerBase = (((int)val != 0 || (int)val2 != 8) ? ((LogicTreeTimerBase)new CountDownTimer(TreeIncId, nodeId, val, val2, uiTitle, 20.0)) : ((LogicTreeTimerBase)new MechaScoreCountDownTimer(TreeIncId, val, 20.0, GetConfiguredTotalSeconds(node))));
					Timers[timerType] = logicTreeTimerBase;
				}
				break;
			case 3:
				logicTreeTimerBase = GetTimer(timerType) as NoUiTimer;
				if (logicTreeTimerBase == null)
				{
					logicTreeTimerBase = new NoUiTimer(TreeIncId, timerType);
					Timers[timerType] = logicTreeTimerBase;
				}
				break;
			case 1:
				logicTreeTimerBase = GetTimer(timerType) as LevelPlayPrepareTimer;
				if (logicTreeTimerBase == null)
				{
					logicTreeTimerBase = new LevelPlayPrepareTimer(TreeIncId, timerType, needTick: false);
					Timers[timerType] = logicTreeTimerBase;
				}
				break;
			}
		}
		logicTreeTimerBase?.StartShowTimer(endTime, pauseTime);
	}

	private static int? GetConfiguredTotalSeconds(BehaviorNodeBase? node)
	{
		if (!(node is TimerNode { TimerTotalSeconds: var timerTotalSeconds }))
		{
			if (!(node is QuestFailedBehaviorNode { TimerTotalSeconds: var timerTotalSeconds2 }))
			{
				return null;
			}
			return timerTotalSeconds2;
		}
		return timerTotalSeconds;
	}

	private void EndShowTimer(string timerType)
	{
		LogicTreeTimerBase timer = GetTimer(timerType);
		if (timer != null)
		{
			if (timerType == "FailedNodeOutRangeTimerType" || timerType == "NpcFarAwayOutRangeTimerType" || timerType == ETimerTypeExtensions.ToEnumString((ETimerType)1))
			{
				timer.EndShowTimer();
				return;
			}
			timer.Destroy();
			Timers.Remove(timerType);
		}
	}

	public LogicTreeTimerBase? GetTimer(string timerType)
	{
		return Timers.GetValueOrDefault(timerType);
	}

	public double GetRemainTime(Nullable timerType = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		ETimerType valueOrDefault = timerType.GetValueOrDefault();
		if (!timerType.HasValue)
		{
			valueOrDefault = (ETimerType)0;
			timerType = valueOrDefault;
		}
		return GetTimer(ETimerTypeExtensions.ToEnumString(timerType.Value))?.GetRemainTime() ?? 0.0;
	}

	public bool HasRunningTimers(List<string>? includes = null, List<string>? excludes = null)
	{
		foreach (var (item, logicTreeTimerBase2) in Timers)
		{
			if ((includes == null || includes.Contains(item)) && (excludes == null || !excludes.Contains(item)) && logicTreeTimerBase2.GetRemainTime() > 0.0)
			{
				return true;
			}
		}
		return false;
	}
}
