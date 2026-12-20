using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM;
using Cysharp.Threading.Tasks;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;

public class DangoBrawlBattleReportPlayer
{
	public class StateEntry
	{
		public int ApplyMs;

		public int SourceGroupUid;

		public int OriginalIndex;

		public int SegmentIndex;

		public int TargetFighterUId;

		public IDangoBrawlBattleAction Action;

		public Dictionary<int, int>? AttrDeltas;

		public bool ForceLoserZero;
	}

	public class VisualCue
	{
		public int SettleMs;

		public int SourceGroupUid;

		public int OriginalIndex;

		public int SegmentIndex;

		public IDangoBrawlBattleAction Action;
	}

	public class BattleActionGroupEx
	{
		public int GroupUid;

		public int TriggerMs;

		public List<int> SegmentSettleMsList = new List<int>();

		public List<IDangoBrawlBattleAction> Actions = new List<IDangoBrawlBattleAction>();

		public DangoBrawlFightActionSkillCastInfo? SkillCastRef;
	}

	public class AnimCue
	{
		public int TriggerMs;

		public EDangoBrawlMontageState State;

		public bool IsSelf;
	}

	private readonly List<TimerHandle> PendingHandles = new List<TimerHandle>();

	private readonly List<int> ActiveEffectIds = new List<int>();

	private readonly float MaxTime = 60000f;

	private bool HasReportFightOver;

	private bool HasChangedToSettle;

	private float TerminalStartMs = -1f;

	private const float TerminalTimeoutMs = 5000f;

	private bool HasNotifiedFatigueFirstTime;

	private bool HasPendingDamageGeometryReset;

	private readonly List<StateEntry> StateTrack = new List<StateEntry>();

	private readonly List<VisualCue> VisualTrack = new List<VisualCue>();

	private int NextStateIdx;

	private int NextVisualIdx;

	private readonly Dictionary<int, Dictionary<int, int>> AttrSnapshotForBuild = new Dictionary<int, Dictionary<int, int>>();

	private const int NoLoser = -1;

	private int TrueLoserFighterUId = -1;

	private readonly List<AnimCue> SelfAnimTrack = new List<AnimCue>();

	private readonly List<AnimCue> OpponentAnimTrack = new List<AnimCue>();

	private int NextSelfAnimIdx;

	private int NextOpponentAnimIdx;

	public DangoBrawlBattleSkillManager SkillManager { get; } = new DangoBrawlBattleSkillManager();

	public DangoBrawlBattleBuffManager BuffManager { get; } = new DangoBrawlBattleBuffManager();

	public DangoBrawlBattleFatigueDamageManager FatigueDamageManager { get; } = new DangoBrawlBattleFatigueDamageManager();

	public bool IsFightOver()
	{
		return HasReportFightOver;
	}

	private void DriveTerminalAnimation()
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null || !battleManager.IsWin.HasValue)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[DriveTerminalAnimation] 无法确定胜负（IsWin 为空），跳过终结态动画", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool value = battleManager.IsWin.Value;
		DangoBrawlMontageComponent? dangoBrawlMontageComponent = battleManager.GetEntity(value)?.GetComponent<DangoBrawlMontageComponent>();
		DangoBrawlMontageComponent? dangoBrawlMontageComponent2 = battleManager.GetEntity(!value)?.GetComponent<DangoBrawlMontageComponent>();
		LogFightOver(battleManager, value);
		dangoBrawlMontageComponent2?.PlayDefeat();
		dangoBrawlMontageComponent?.PlayVictorySequence();
	}

	private void LogFightOver(DangoBrawlBattleManager manager, bool selfWin)
	{
		DangoBrawlFightingClock fightingClock = manager.FightingClock;
		if ((NextVisualIdx < VisualTrack.Count || NextStateIdx < StateTrack.Count) && fightingClock != null)
		{
			_ = fightingClock.Elapsed;
			_ = MaxTime;
		}
	}

	private static int GetHpForLog(DangoBrawlBattleManager manager, bool isSelf)
	{
		return (manager.GetEntity(isSelf)?.GetComponent<DangoAttributeComponent>())?.GetAttribute(1) ?? (-1);
	}

	private void TryChangeToRoundSettle()
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		if (HasChangedToSettle)
		{
			return;
		}
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null || battleManager.IsLeavingBattle)
		{
			return;
		}
		DangoBrawlFightingClock fightingClock = battleManager.FightingClock;
		if (TerminalStartMs < 0f && fightingClock != null)
		{
			TerminalStartMs = fightingClock.Elapsed;
		}
		bool flag = ((!battleManager.IsWin.HasValue) ? null : battleManager.GetEntity(battleManager.IsWin.Value)?.GetComponent<DangoBrawlMontageComponent>())?.IsTerminalAnimFinished() ?? true;
		int num;
		if (fightingClock != null && TerminalStartMs >= 0f)
		{
			num = ((fightingClock.Elapsed - TerminalStartMs >= 5000f) ? 1 : 0);
			if (num != 0)
			{
				Log.Instance.Warn((ELogModule)348, (ELogAuthor)78, "[TryChangeToRoundSettle] 终结态动画等待超时，强制切 RoundSettle", new ReadOnlySpan<(string, object)>(("winnerDone", (object)flag)));
			}
		}
		else
		{
			num = 0;
		}
		if (num != 0 || flag)
		{
			HasChangedToSettle = true;
			DangoBrawlFsm? battleFsm = battleManager.GetBattleFsm();
			if (battleFsm != null)
			{
				UniTaskExtensions.Forget(battleFsm.ChangeState(EDangoBrawlFsmState.RoundSettle));
			}
		}
	}

	public void Init()
	{
		SkillManager.Init();
		BuffManager.Init();
		FatigueDamageManager.Init();
		BuildDualTracks();
	}

	public void Tick(float delta)
	{
		DangoBrawlFightingClock dangoBrawlFightingClock = DangoBrawlModel.Instance.GetBattleManager()?.FightingClock;
		if (dangoBrawlFightingClock == null)
		{
			return;
		}
		float elapsed = dangoBrawlFightingClock.Elapsed;
		int nowMs = (int)elapsed;
		if (elapsed >= MaxTime)
		{
			if (!HasReportFightOver)
			{
				ForceFlushStateTrack();
				BuffManager.FlushPendingRemovals();
				ClearAllPerformances();
				NextVisualIdx = VisualTrack.Count;
				FlushAnimTracksToIdle();
				HasReportFightOver = true;
				DriveTerminalAnimation();
			}
			TryChangeToRoundSettle();
			return;
		}
		int nextStateIdx = NextStateIdx;
		TickStateTrack(nowMs);
		bool flag = StateAdvancedBuffSince(nextStateIdx);
		TickVisualTrack(nowMs);
		BuffManager.FlushPendingRemovals();
		TickAnimTracks(nowMs);
		SkillManager.Tick(delta);
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBattleBuffUpdate);
		}
		TryResetDamageGeometryWhenIdle();
		if (NextVisualIdx >= VisualTrack.Count && NextStateIdx >= StateTrack.Count && !SkillManager.HasActivePerformer && !HasReportFightOver)
		{
			HasReportFightOver = true;
			DriveTerminalAnimation();
		}
		if (HasReportFightOver)
		{
			TryChangeToRoundSettle();
		}
	}

	private void TryResetDamageGeometryWhenIdle()
	{
		UDamageUiManager? ueDamageUiManager = DamageUiManager.Instance.UeDamageUiManager;
		UDamageBatchView val = ((ueDamageUiManager != null) ? ueDamageUiManager.DamageBatchView : null);
		if (val == null)
		{
			return;
		}
		if (val.SimpleDamageViewInfoList.Count > 0)
		{
			HasPendingDamageGeometryReset = true;
		}
		else if (HasPendingDamageGeometryReset)
		{
			UUIDynamicBatchMesh dynamicBatch = val.DynamicBatch;
			if (dynamicBatch != null)
			{
				dynamicBatch.ClearAllGeometries();
			}
			HasPendingDamageGeometryReset = false;
		}
	}

	private bool StateAdvancedBuffSince(int stateBefore)
	{
		for (int i = stateBefore; i < NextStateIdx; i++)
		{
			IDangoBrawlBattleAction action = StateTrack[i].Action;
			if (action.BuffChange != null || action.BuffRemove != null)
			{
				return true;
			}
		}
		return false;
	}

	public void Destroy()
	{
		ClearAllPerformances();
		SkillManager.Destroy();
		BuffManager.Destroy();
		FatigueDamageManager.Destroy();
	}

	private void ClearAllPerformances()
	{
		foreach (TimerHandle pendingHandle in PendingHandles)
		{
			pendingHandle.Remove();
		}
		PendingHandles.Clear();
		foreach (int activeEffectId in ActiveEffectIds)
		{
			EffectSystem.Instance.StopEffectById(activeEffectId, "DangoBrawlBattleReportPlayer.ClearAllPerformances", immediately: true);
		}
		ActiveEffectIds.Clear();
	}

	public void BuildDualTracks()
	{
		StateTrack.Clear();
		VisualTrack.Clear();
		NextStateIdx = 0;
		NextVisualIdx = 0;
		AttrSnapshotForBuild.Clear();
		SelfAnimTrack.Clear();
		OpponentAnimTrack.Clear();
		NextSelfAnimIdx = 0;
		NextOpponentAnimIdx = 0;
		TrueLoserFighterUId = -1;
		List<IDangoBrawlBattleAction> list = DangoBrawlModel.Instance.GetBattleManager()?.BattleReport;
		if (list != null && list.Count != 0)
		{
			InitAttrSnapshotFromFighters();
			ResolveTrueLoser(list);
			List<BattleActionGroupEx> groupsEx = BuildGroupsEx(list);
			DispatchToTracks(list, groupsEx);
			RetimeLoserDeathToFatalHp();
			SortTracksStable();
			TruncateTracksAtDeath();
			BuildAnimTrack(list);
			LogTracksBuilt(list);
		}
	}

	private void LogTracksBuilt(List<IDangoBrawlBattleAction> report)
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager != null && TrueLoserFighterUId != -1)
		{
			battleManager.GetIsSelfByFighterUid(TrueLoserFighterUId);
		}
		if (StateTrack.Count > 0)
		{
			_ = StateTrack[StateTrack.Count - 1].ApplyMs;
		}
		if (VisualTrack.Count > 0)
		{
			_ = VisualTrack[VisualTrack.Count - 1].SettleMs;
		}
	}

	private void ResolveTrueLoser(List<IDangoBrawlBattleAction> report)
	{
		for (int num = report.Count - 1; num >= 0; num--)
		{
			if (report[num].Death != null)
			{
				TrueLoserFighterUId = report[num].Death.TargetFighterUId;
				return;
			}
		}
		TrueLoserFighterUId = -1;
	}

	private StateEntry? FindLoserFatalHpEntry()
	{
		StateEntry stateEntry = null;
		foreach (StateEntry item in StateTrack)
		{
			if (item.TargetFighterUId == TrueLoserFighterUId && item.AttrDeltas != null && item.AttrDeltas.TryGetValue(1, out var value) && value < 0 && (stateEntry == null || item.ApplyMs > stateEntry.ApplyMs))
			{
				stateEntry = item;
			}
		}
		return stateEntry;
	}

	private void RetimeLoserDeathToFatalHp()
	{
		if (TrueLoserFighterUId == -1)
		{
			return;
		}
		StateEntry stateEntry = FindLoserFatalHpEntry();
		if (stateEntry == null)
		{
			return;
		}
		foreach (StateEntry item in StateTrack)
		{
			if (item.Action.Death != null && item.Action.Death.TargetFighterUId == TrueLoserFighterUId)
			{
				item.ApplyMs = stateEntry.ApplyMs;
			}
		}
	}

	private void TruncateTracksAtDeath()
	{
		if (TrueLoserFighterUId == -1)
		{
			return;
		}
		StateEntry cutEntry = FindLoserFatalHpEntry();
		if (cutEntry == null)
		{
			int deathMs = int.MinValue;
			foreach (StateEntry item in StateTrack)
			{
				if (item.Action.Death != null && item.Action.Death.TargetFighterUId == TrueLoserFighterUId)
				{
					deathMs = item.ApplyMs;
					break;
				}
			}
			if (deathMs != int.MinValue)
			{
				StateTrack.RemoveAll((StateEntry e) => e.ApplyMs > deathMs);
				VisualTrack.RemoveAll((VisualCue c) => c.SettleMs > deathMs);
			}
		}
		else
		{
			cutEntry.ForceLoserZero = true;
			StateTrack.RemoveAll((StateEntry e) => e.ApplyMs > cutEntry.ApplyMs);
			VisualTrack.RemoveAll((VisualCue c) => c.SettleMs > cutEntry.ApplyMs);
		}
	}

	private void BuildAnimTrack(List<IDangoBrawlBattleAction> report)
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager != null)
		{
			int montageSpaceTime = DangoBrawlConfig.Instance.GetMontageSpaceTime();
			BuildAnimTrackForSide(report, battleManager, isSelf: true, SelfAnimTrack, montageSpaceTime);
			BuildAnimTrackForSide(report, battleManager, isSelf: false, OpponentAnimTrack, montageSpaceTime);
		}
	}

	private void BuildAnimTrackForSide(List<IDangoBrawlBattleAction> report, DangoBrawlBattleManager manager, bool isSelf, List<AnimCue> track, int spaceTimeMs)
	{
		if (manager.GetEntity(isSelf)?.GetComponent<DangoBrawlMontageComponent>() == null)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[BuildAnimTrack] 取不到 MontageComponent", new ReadOnlySpan<(string, object)>(("isSelf", (object)isSelf)));
			return;
		}
		bool flag = false;
		foreach (IDangoBrawlBattleAction item in report)
		{
			DangoBrawlFightActionSkillCastInfo skillCast = item.SkillCast;
			if (skillCast != null && manager.GetIsSelfByFighterUid(skillCast.SourceFighterUId) == isSelf)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			track.Add(new AnimCue
			{
				TriggerMs = 0,
				State = EDangoBrawlMontageState.AttackStart,
				IsSelf = isSelf
			});
		}
	}

	private void InitAttrSnapshotFromFighters()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected I4, but got Unknown
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			return;
		}
		foreach (KeyValuePair<int, bool> item in battleManager.GetFighterUidToIsSelfMap())
		{
			int key = item.Key;
			DangoAttributeComponent dangoAttributeComponent = battleManager.GetEntity(item.Value)?.GetComponent<DangoAttributeComponent>();
			if (dangoAttributeComponent == null)
			{
				continue;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (DangoBrawlProType value in Enum.GetValues(typeof(DangoBrawlProType)))
			{
				int num = (int)value;
				if (dangoAttributeComponent.HasAttribute(num))
				{
					dictionary[num] = dangoAttributeComponent.GetAttribute(num);
				}
			}
			AttrSnapshotForBuild[key] = dictionary;
		}
	}

	private List<BattleActionGroupEx> BuildGroupsEx(List<IDangoBrawlBattleAction> report)
	{
		List<BattleActionGroupEx> list = new List<BattleActionGroupEx>();
		Dictionary<int, BattleActionGroupEx> dictionary = new Dictionary<int, BattleActionGroupEx>();
		foreach (IDangoBrawlBattleAction item in report)
		{
			if (item.ActionGroupUid == 0)
			{
				BattleActionGroupEx battleActionGroupEx = new BattleActionGroupEx
				{
					GroupUid = 0,
					TriggerMs = item.TimeMs,
					Actions = new List<IDangoBrawlBattleAction> { item }
				};
				if (item.SkillCast != null)
				{
					battleActionGroupEx.SkillCastRef = item.SkillCast;
				}
				list.Add(battleActionGroupEx);
				continue;
			}
			if (!dictionary.TryGetValue(item.ActionGroupUid, out var value))
			{
				value = new BattleActionGroupEx
				{
					GroupUid = item.ActionGroupUid,
					TriggerMs = item.TimeMs,
					Actions = new List<IDangoBrawlBattleAction>()
				};
				dictionary[item.ActionGroupUid] = value;
			}
			if (item.SkillCast != null && value.SkillCastRef == null)
			{
				value.SkillCastRef = item.SkillCast;
			}
			if (item.TimeMs < value.TriggerMs)
			{
				value.TriggerMs = item.TimeMs;
			}
			value.Actions.Add(item);
		}
		foreach (BattleActionGroupEx value2 in dictionary.Values)
		{
			list.Add(value2);
		}
		foreach (BattleActionGroupEx item2 in list)
		{
			item2.SegmentSettleMsList = new List<int>();
			if (item2.SkillCastRef != null)
			{
				DangoBrawlDamageInfo damageInfo = item2.SkillCastRef.DamageInfo;
				if (((damageInfo != null) ? damageInfo.Damages : null) != null && item2.SkillCastRef.DamageInfo.Damages.Count > 0)
				{
					int count = item2.SkillCastRef.DamageInfo.Damages.Count;
					for (int i = 0; i < count; i++)
					{
						item2.SegmentSettleMsList.Add(item2.TriggerMs + GetSegmentHitDelay(item2.SkillCastRef.SkillConfigId, i));
					}
					continue;
				}
			}
			item2.SegmentSettleMsList.Add(item2.TriggerMs);
		}
		return list;
	}

	private void DispatchToTracks(List<IDangoBrawlBattleAction> report, List<BattleActionGroupEx> groupsEx)
	{
		Dictionary<int, BattleActionGroupEx> dictionary = new Dictionary<int, BattleActionGroupEx>();
		int i = 0;
		foreach (BattleActionGroupEx item in groupsEx)
		{
			if (item.GroupUid != 0)
			{
				dictionary[item.GroupUid] = item;
			}
		}
		for (int j = 0; j < report.Count; j++)
		{
			IDangoBrawlBattleAction dangoBrawlBattleAction = report[j];
			BattleActionGroupEx value = null;
			if (dangoBrawlBattleAction.ActionGroupUid != 0)
			{
				dictionary.TryGetValue(dangoBrawlBattleAction.ActionGroupUid, out value);
			}
			else
			{
				for (; i < groupsEx.Count; i++)
				{
					if (groupsEx[i].GroupUid == 0 && groupsEx[i].Actions.Count == 1 && groupsEx[i].Actions[0] == dangoBrawlBattleAction)
					{
						value = groupsEx[i];
						i++;
						break;
					}
				}
			}
			if (value == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("idx", j);
				buffer[1] = ("groupUid", dangoBrawlBattleAction.ActionGroupUid);
				instance.Error((ELogModule)348, (ELogAuthor)78, "[DispatchToTracks] action 找不到所属 group", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			if (dangoBrawlBattleAction.AttrChange != null)
			{
				DispatchAttrChangeToState(dangoBrawlBattleAction, value, j);
			}
			if (dangoBrawlBattleAction.BuffChange != null || dangoBrawlBattleAction.BuffRemove != null || dangoBrawlBattleAction.Death != null)
			{
				StateTrack.Add(new StateEntry
				{
					ApplyMs = value.TriggerMs,
					SourceGroupUid = value.GroupUid,
					OriginalIndex = j,
					SegmentIndex = 0,
					TargetFighterUId = ExtractTargetFighterUId(dangoBrawlBattleAction),
					Action = dangoBrawlBattleAction
				});
			}
			DispatchVisualForAction(dangoBrawlBattleAction, value, j);
		}
	}

	private void DispatchAttrChangeToState(IDangoBrawlBattleAction action, BattleActionGroupEx group, int originalIdx)
	{
		DangoBrawlFightActionAttrChangeInfo? attrChange = action.AttrChange;
		int targetFighterUId = attrChange.TargetFighterUId;
		if (!AttrSnapshotForBuild.TryGetValue(targetFighterUId, out Dictionary<int, int> value))
		{
			value = new Dictionary<int, int>();
			AttrSnapshotForBuild[targetFighterUId] = value;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> finalAttr in attrChange.FinalAttrs)
		{
			int num = (value.TryGetValue(finalAttr.Key, out var value2) ? value2 : 0);
			int num2 = finalAttr.Value - num;
			_ = finalAttr.Key;
			_ = 1;
			if (num2 != 0)
			{
				dictionary[finalAttr.Key] = num2;
			}
			value[finalAttr.Key] = finalAttr.Value;
		}
		if (dictionary.Count == 0)
		{
			return;
		}
		if (group.SkillCastRef != null)
		{
			DangoBrawlDamageInfo damageInfo = group.SkillCastRef.DamageInfo;
			if (((damageInfo != null) ? damageInfo.Damages : null) != null && group.SkillCastRef.DamageInfo.Damages.Count > 0)
			{
				RepeatedField<DangoBrawlDamageSegment> damages = group.SkillCastRef.DamageInfo.Damages;
				int count = damages.Count;
				int[] array = new int[count];
				long num3 = 0L;
				for (int i = 0; i < count; i++)
				{
					array[i] = damages[i].Damage;
					num3 += array[i];
				}
				Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
				Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					if (IsHpLikeAttr(item.Key))
					{
						dictionary2[item.Key] = item.Value;
					}
					else
					{
						dictionary3[item.Key] = item.Value;
					}
				}
				if (dictionary2.Count > 0)
				{
					Dictionary<int, int>[] array2 = new Dictionary<int, int>[count];
					for (int j = 0; j < count; j++)
					{
						array2[j] = new Dictionary<int, int>();
					}
					foreach (KeyValuePair<int, int> item2 in dictionary2)
					{
						int value3 = item2.Value;
						int num4 = 0;
						if (num3 == 0L)
						{
							for (int k = 0; k < count - 1; k++)
							{
								int num5 = (int)Math.Round((double)value3 * (double)(k + 1) / (double)count);
								array2[k][item2.Key] = num5 - num4;
								num4 = num5;
							}
						}
						else
						{
							long num6 = 0L;
							for (int l = 0; l < count - 1; l++)
							{
								num6 += array[l];
								int num7 = (int)Math.Round((double)value3 * (double)num6 / (double)num3);
								array2[l][item2.Key] = num7 - num4;
								num4 = num7;
							}
						}
						array2[count - 1][item2.Key] = value3 - num4;
					}
					for (int m = 0; m < count; m++)
					{
						if (array2[m].Count != 0)
						{
							array2[m].TryGetValue(1, out var _);
							StateTrack.Add(new StateEntry
							{
								ApplyMs = group.SegmentSettleMsList[m],
								SourceGroupUid = group.GroupUid,
								OriginalIndex = originalIdx,
								SegmentIndex = m,
								TargetFighterUId = targetFighterUId,
								Action = action,
								AttrDeltas = array2[m]
							});
						}
					}
				}
				if (dictionary3.Count > 0)
				{
					StateTrack.Add(new StateEntry
					{
						ApplyMs = group.SegmentSettleMsList[count - 1],
						SourceGroupUid = group.GroupUid,
						OriginalIndex = originalIdx,
						SegmentIndex = count - 1,
						TargetFighterUId = targetFighterUId,
						Action = action,
						AttrDeltas = dictionary3
					});
				}
				return;
			}
		}
		StateTrack.Add(new StateEntry
		{
			ApplyMs = group.TriggerMs,
			SourceGroupUid = group.GroupUid,
			OriginalIndex = originalIdx,
			SegmentIndex = 0,
			TargetFighterUId = targetFighterUId,
			Action = action,
			AttrDeltas = dictionary
		});
	}

	private void DispatchVisualForAction(IDangoBrawlBattleAction action, BattleActionGroupEx group, int originalIdx)
	{
		int num;
		if (group.SkillCastRef != null)
		{
			DangoBrawlDamageInfo damageInfo = group.SkillCastRef.DamageInfo;
			if (((damageInfo != null) ? damageInfo.Damages : null) != null)
			{
				num = ((group.SkillCastRef.DamageInfo.Damages.Count > 0) ? 1 : 0);
				goto IL_003c;
			}
		}
		num = 0;
		goto IL_003c;
		IL_003c:
		bool flag = (byte)num != 0;
		int num2 = (flag ? group.SkillCastRef.DamageInfo.Damages.Count : 0);
		if (action.SkillCast != null)
		{
			VisualTrack.Add(new VisualCue
			{
				SettleMs = group.TriggerMs,
				SourceGroupUid = group.GroupUid,
				OriginalIndex = originalIdx,
				SegmentIndex = 0,
				Action = action
			});
		}
		if (action.ReflectDamage != null)
		{
			int num3 = action.ReflectDamage.Damages?.Count ?? 0;
			if (flag && num3 != num2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("reflect", num3);
				buffer[1] = ("skill", num2);
				instance.Warn((ELogModule)348, (ELogAuthor)78, "[DispatchVisualForAction] ReflectDamage 段数与 SkillCast 不一致", (ReadOnlySpan<(string, object)>)buffer);
			}
			int num4 = (flag ? Math.Min(num3, num2) : num3);
			for (int i = 0; i < num4; i++)
			{
				VisualTrack.Add(new VisualCue
				{
					SettleMs = group.SegmentSettleMsList[Math.Min(i, group.SegmentSettleMsList.Count - 1)],
					SourceGroupUid = group.GroupUid,
					OriginalIndex = originalIdx,
					SegmentIndex = i,
					Action = action
				});
			}
		}
		if (action.Heal != null)
		{
			int num5 = action.Heal.HealValues?.Count ?? 0;
			if (flag)
			{
				if (num5 != num2)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("heal", num5);
					buffer2[1] = ("skill", num2);
					instance2.Warn((ELogModule)348, (ELogAuthor)78, "[DispatchVisualForAction] Heal 段数与 SkillCast 不一致", (ReadOnlySpan<(string, object)>)buffer2);
				}
				int num6 = Math.Min(num5, num2);
				for (int j = 0; j < num6; j++)
				{
					VisualTrack.Add(new VisualCue
					{
						SettleMs = group.SegmentSettleMsList[j],
						SourceGroupUid = group.GroupUid,
						OriginalIndex = originalIdx,
						SegmentIndex = j,
						Action = action
					});
				}
			}
			else
			{
				for (int k = 0; k < num5; k++)
				{
					VisualTrack.Add(new VisualCue
					{
						SettleMs = group.TriggerMs,
						SourceGroupUid = group.GroupUid,
						OriginalIndex = originalIdx,
						SegmentIndex = k,
						Action = action
					});
				}
			}
		}
		if (action.Lifesteal != null)
		{
			int num7 = action.Lifesteal.HealValues?.Count ?? 0;
			if (flag)
			{
				if (num7 != num2)
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("lifesteal", num7);
					buffer3[1] = ("skill", num2);
					instance3.Warn((ELogModule)348, (ELogAuthor)78, "[DispatchVisualForAction] Lifesteal 段数与 SkillCast 不一致", (ReadOnlySpan<(string, object)>)buffer3);
				}
				int num8 = Math.Min(num7, num2);
				for (int l = 0; l < num8; l++)
				{
					VisualTrack.Add(new VisualCue
					{
						SettleMs = group.SegmentSettleMsList[l],
						SourceGroupUid = group.GroupUid,
						OriginalIndex = originalIdx,
						SegmentIndex = l,
						Action = action
					});
				}
			}
			else
			{
				for (int m = 0; m < num7; m++)
				{
					VisualTrack.Add(new VisualCue
					{
						SettleMs = group.TriggerMs,
						SourceGroupUid = group.GroupUid,
						OriginalIndex = originalIdx,
						SegmentIndex = m,
						Action = action
					});
				}
			}
		}
		if (action.BuffChange != null || action.BuffRemove != null || action.FatigueDamage != null || action.ShieldAdd != null || action.BuffTick != null || action.WeaponStop != null || action.EffectShow != null || action.InitWeaponCd != null)
		{
			VisualTrack.Add(new VisualCue
			{
				SettleMs = group.TriggerMs,
				SourceGroupUid = group.GroupUid,
				OriginalIndex = originalIdx,
				SegmentIndex = 0,
				Action = action
			});
		}
	}

	private void SortTracksStable()
	{
		NoLinq.SortStable<StateEntry>(StateTrack, (Comparison<StateEntry>)CompareStateEntry);
		NoLinq.SortStable<VisualCue>(VisualTrack, (Comparison<VisualCue>)CompareVisualCue);
	}

	private static int CompareStateEntry(StateEntry a, StateEntry b)
	{
		int num = a.ApplyMs.CompareTo(b.ApplyMs);
		if (num != 0)
		{
			return num;
		}
		num = a.OriginalIndex.CompareTo(b.OriginalIndex);
		if (num != 0)
		{
			return num;
		}
		return a.SegmentIndex.CompareTo(b.SegmentIndex);
	}

	private static int CompareVisualCue(VisualCue a, VisualCue b)
	{
		int num = a.SettleMs.CompareTo(b.SettleMs);
		if (num != 0)
		{
			return num;
		}
		num = a.OriginalIndex.CompareTo(b.OriginalIndex);
		if (num != 0)
		{
			return num;
		}
		return a.SegmentIndex.CompareTo(b.SegmentIndex);
	}

	private void TickStateTrack(int nowMs)
	{
		while (NextStateIdx < StateTrack.Count && StateTrack[NextStateIdx].ApplyMs <= nowMs)
		{
			ApplyStateEntry(StateTrack[NextStateIdx]);
			NextStateIdx++;
		}
	}

	private void TickVisualTrack(int nowMs)
	{
		while (NextVisualIdx < VisualTrack.Count && VisualTrack[NextVisualIdx].SettleMs <= nowMs)
		{
			PlayVisualCue(VisualTrack[NextVisualIdx]);
			NextVisualIdx++;
		}
	}

	private void TickAnimTracks(int nowMs)
	{
		if (!HasReportFightOver)
		{
			while (NextSelfAnimIdx < SelfAnimTrack.Count && SelfAnimTrack[NextSelfAnimIdx].TriggerMs <= nowMs)
			{
				PlayAnimCue(SelfAnimTrack[NextSelfAnimIdx]);
				NextSelfAnimIdx++;
			}
			while (NextOpponentAnimIdx < OpponentAnimTrack.Count && OpponentAnimTrack[NextOpponentAnimIdx].TriggerMs <= nowMs)
			{
				PlayAnimCue(OpponentAnimTrack[NextOpponentAnimIdx]);
				NextOpponentAnimIdx++;
			}
		}
	}

	private void PlayAnimCue(AnimCue cue)
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlMontageComponent dangoBrawlMontageComponent = DangoBrawlModel.Instance.GetBattleManager()?.GetEntity(cue.IsSelf)?.GetComponent<DangoBrawlMontageComponent>();
		if (dangoBrawlMontageComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("isSelf", cue.IsSelf);
			buffer[1] = ("state", cue.State);
			instance.Error((ELogModule)348, (ELogAuthor)78, "[PlayAnimCue] 取不到 MontageComponent", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		dangoBrawlMontageComponent.PlayMontage(cue.State);
		if (cue.State != EDangoBrawlMontageState.AttackStart)
		{
			return;
		}
		int id = DangoBrawlModel.Instance.GetBattleManager()?.GetDangoId(cue.IsSelf) ?? 0;
		object obj;
		if (!cue.IsSelf)
		{
			Nullable opponentConfigById = DangoBrawlConfig.Instance.GetOpponentConfigById(id);
			if (!opponentConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlOpponent valueOrDefault = opponentConfigById.GetValueOrDefault();
				obj = valueOrDefault.AudioAttackStart;
			}
		}
		else
		{
			Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(id);
			if (!roleConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlRole valueOrDefault2 = roleConfigById.GetValueOrDefault();
				obj = valueOrDefault2.AudioAttackStart;
			}
		}
		string eventName = (string)obj;
		PostDangoAudio(cue.IsSelf, eventName);
	}

	private void PostDangoAudio(bool isSelf, string? eventName)
	{
		if (!string.IsNullOrEmpty(eventName))
		{
			ACharacter val = DangoBrawlModel.Instance.GetBattleManager()?.GetEntity(isSelf)?.GetComponent<DangoBrawlActorComponent>()?.SpawnedActor;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				AudioSystem.Instance.PostEvent(eventName, (AActor)(object)val, (Nullable)null);
			}
		}
	}

	private void FlushAnimTracksToIdle()
	{
		NextSelfAnimIdx = SelfAnimTrack.Count;
		NextOpponentAnimIdx = OpponentAnimTrack.Count;
		DangoBrawlBattleManager? battleManager = DangoBrawlModel.Instance.GetBattleManager();
		battleManager?.GetEntity(isSelf: true)?.GetComponent<DangoBrawlMontageComponent>()?.PlayMontage(EDangoBrawlMontageState.Idle);
		battleManager?.GetEntity(isSelf: false)?.GetComponent<DangoBrawlMontageComponent>()?.PlayMontage(EDangoBrawlMontageState.Idle);
	}

	private void ApplyStateEntry(StateEntry entry)
	{
		if (entry.AttrDeltas != null)
		{
			DangoAttributeComponent attrComp = GetAttrComp(entry.TargetFighterUId);
			if (attrComp != null)
			{
				foreach (KeyValuePair<int, int> attrDelta in entry.AttrDeltas)
				{
					int num = attrComp.GetAttribute(attrDelta.Key) + attrDelta.Value;
					if (attrDelta.Key == 1)
					{
						if (entry.TargetFighterUId == TrueLoserFighterUId)
						{
							if (entry.ForceLoserZero || num < 0)
							{
								num = 0;
							}
						}
						else if (num < 1)
						{
							num = 1;
						}
					}
					attrComp.SetAttribute(attrDelta.Key, num);
				}
			}
		}
		if (entry.Action.BuffChange != null || entry.Action.BuffRemove != null)
		{
			BuffManager.ApplyStateForAction(entry.Action);
		}
		if (entry.Action.Death != null && entry.Action.Death.TargetFighterUId == TrueLoserFighterUId)
		{
			bool isSelf = DangoBrawlModel.Instance.GetBattleManager()?.GetIsSelfByFighterUid(entry.Action.Death.TargetFighterUId) ?? false;
			DangoBrawlModel.Instance.GetBattleManager()?.GetEntity(isSelf)?.GetComponent<DangoBrawlMontageComponent>()?.PlayDefeat();
		}
	}

	private void PlayVisualCue(VisualCue cue)
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		if (cue.Action.SkillCast != null)
		{
			BattleActionGroup battleActionGroup = new BattleActionGroup
			{
				GroupUid = cue.SourceGroupUid,
				TriggerMs = cue.SettleMs,
				Actions = new List<IDangoBrawlBattleAction> { cue.Action }
			};
			SkillManager.OnActivateGroup(battleActionGroup);
		}
		else if (cue.Action.FatigueDamage != null)
		{
			if (!HasNotifiedFatigueFirstTime)
			{
				HasNotifiedFatigueFirstTime = true;
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlFatigueFirstTriggered);
			}
			BattleActionGroup battleActionGroup2 = new BattleActionGroup
			{
				GroupUid = cue.SourceGroupUid,
				TriggerMs = cue.SettleMs,
				Actions = new List<IDangoBrawlBattleAction> { cue.Action }
			};
			FatigueDamageManager.OnActivateGroup(battleActionGroup2);
		}
		else if (cue.Action.BuffChange != null || cue.Action.BuffRemove != null)
		{
			BuffManager.PlayVisualForAction(cue.Action);
			if (cue.Action.BuffChange == null)
			{
				return;
			}
			DangoBrawlFightActionBuffChangeInfo buffChange = cue.Action.BuffChange;
			if (buffChange.NextReadyMs <= 0 || !DangoBrawlUtil.ShouldTriggerItemUIEffect(buffChange.SourceItemUId, EDangoBrawlUIEffectSource.BuffChange))
			{
				return;
			}
			Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(buffChange.BuffConfigId);
			DangoBrawlBuff valueOrDefault;
			if (buffConfigById.HasValue)
			{
				valueOrDefault = buffConfigById.GetValueOrDefault();
				if (valueOrDefault.NeedBuffChangeUICD)
				{
					EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemCdUpdate, buffChange.SourceItemUId, buffChange.NextReadyMs);
				}
			}
			if (buffConfigById.HasValue)
			{
				valueOrDefault = buffConfigById.GetValueOrDefault();
				if (valueOrDefault.NeedBuffChangeUIEffect)
				{
					EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemUIEffectShow, new DangoBrawlItemUIEffectData
					{
						ItemUId = buffChange.SourceItemUId,
						IsTriggerLimit = false
					});
				}
			}
		}
		else if (cue.Action.BuffTick != null)
		{
			BuffManager.ReportBuffTick(cue.Action.BuffTick);
		}
		else if (cue.Action.Heal != null || cue.Action.ShieldAdd != null || cue.Action.ReflectDamage != null || cue.Action.Lifesteal != null)
		{
			ReportSimpleDamageAction(cue.Action, cue.SegmentIndex);
		}
		else if (cue.Action.EffectShow != null)
		{
			DangoBrawlModel.Instance.GetBattleManager()?.Damage?.ReportEffectShow(cue.Action.EffectShow.OwnerFighterUId, cue.Action.EffectShow.EffectId);
			int itemUId = cue.Action.EffectShow.ItemUId;
			if (itemUId != 0 && DangoBrawlUtil.ShouldTriggerItemUIEffect(itemUId, EDangoBrawlUIEffectSource.EffectShow))
			{
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemUIEffectShow, new DangoBrawlItemUIEffectData
				{
					ItemUId = itemUId,
					IsTriggerLimit = cue.Action.EffectShow.IsTriggerLimit
				});
			}
		}
		else if (cue.Action.WeaponStop != null)
		{
			DangoBrawlFightActionWeaponStopInfo weaponStop = cue.Action.WeaponStop;
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlWeaponStop, weaponStop.WeaponSourceItemUid, weaponStop.StopMs);
		}
		else
		{
			if (cue.Action.InitWeaponCd == null)
			{
				return;
			}
			MapField<int, int> weaponNextReadyMs = cue.Action.InitWeaponCd.WeaponNextReadyMs;
			if (weaponNextReadyMs == null)
			{
				return;
			}
			foreach (KeyValuePair<int, int> item in weaponNextReadyMs)
			{
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemCdUpdate, item.Key, item.Value);
			}
		}
	}

	private string DescribeVisualCue(VisualCue cue)
	{
		IDangoBrawlBattleAction action = cue.Action;
		if (action.SkillCast != null)
		{
			return $"SkillCast(skillConfigId={action.SkillCast.SkillConfigId},weaponItemId={action.SkillCast.WeaponItemId},weaponItem={DescribeItemUid(action.SkillCast.WeaponItemUId)},srcFighter={DescribeFighterUid(action.SkillCast.SourceFighterUId)},targetFighter={DescribeFighterUid(action.SkillCast.TargetFighterUId)})";
		}
		if (action.FatigueDamage != null)
		{
			return "FatigueDamage(疲劳烧血)";
		}
		if (action.BuffChange != null)
		{
			return $"BuffChange(buffConfigId={action.BuffChange.BuffConfigId},buffUid={action.BuffChange.BuffUId},srcItem={DescribeItemUid(action.BuffChange.SourceItemUId)},nextReadyMs={action.BuffChange.NextReadyMs})";
		}
		if (action.BuffRemove != null)
		{
			return $"BuffRemove(buffUid={action.BuffRemove.BuffUId})";
		}
		if (action.BuffTick != null)
		{
			return $"BuffTick(buffUid={action.BuffTick.BuffUId}{DescribeBuffUid(action.BuffTick.BuffUId)})";
		}
		if (action.Heal != null)
		{
			return $"Heal(itemConfigId={action.Heal.ItemConfigId},itemUid={action.Heal.ItemUId},target={DescribeFighterUid(action.Heal.TargetFighterUId)})";
		}
		if (action.ShieldAdd != null)
		{
			return $"ShieldAdd(item={DescribeItemUid(action.ShieldAdd.ItemUId)},target={DescribeFighterUid(action.ShieldAdd.TargetFighterUId)})";
		}
		if (action.ReflectDamage != null)
		{
			return "ReflectDamage(target=" + DescribeFighterUid(action.ReflectDamage.TargetFighterUId) + ")";
		}
		if (action.Lifesteal != null)
		{
			return "Lifesteal(target=" + DescribeFighterUid(action.Lifesteal.TargetFighterUId) + ")";
		}
		if (action.EffectShow != null)
		{
			return $"EffectShow(effectId={action.EffectShow.EffectId},owner={DescribeFighterUid(action.EffectShow.OwnerFighterUId)},item={DescribeItemUid(action.EffectShow.ItemUId)})";
		}
		if (action.WeaponStop != null)
		{
			return $"WeaponStop(weaponItem={DescribeItemUid(action.WeaponStop.WeaponSourceItemUid)},stopMs={action.WeaponStop.StopMs})";
		}
		if (action.InitWeaponCd != null)
		{
			return $"InitWeaponCd(count={action.InitWeaponCd.WeaponNextReadyMs?.Count ?? 0})";
		}
		return "Unknown";
	}

	private static string DescribeFighterUid(int fighterUid)
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager != null)
		{
			return $"{fighterUid}({(battleManager.GetIsSelfByFighterUid(fighterUid) ? "Self" : "Opponent")})";
		}
		return $"{fighterUid}";
	}

	private static string DescribeItemUid(int itemUid)
	{
		if (itemUid == 0)
		{
			return "0";
		}
		int configIdByItemUid = DangoBrawlUtil.GetConfigIdByItemUid(itemUid);
		if (configIdByItemUid == -1)
		{
			return $"{itemUid}";
		}
		return $"{itemUid}(cfg={configIdByItemUid})";
	}

	private string DescribeBuffUid(int buffUid)
	{
		if (!BuffManager.TryGetBuffBrief(buffUid, out var sourceItemUid, out var buffConfigId))
		{
			return "";
		}
		return $",srcItem={DescribeItemUid(sourceItemUid)},buffConfigId={buffConfigId}";
	}

	private void ReportSimpleDamageAction(IDangoBrawlBattleAction action, int segmentIndex)
	{
		DangoBrawlDamageReporter dangoBrawlDamageReporter = DangoBrawlModel.Instance.GetBattleManager()?.Damage;
		if (dangoBrawlDamageReporter == null)
		{
			return;
		}
		if (action.Heal != null)
		{
			RepeatedField<int> healValues = action.Heal.HealValues;
			if (healValues != null && segmentIndex >= 0 && segmentIndex < healValues.Count)
			{
				dangoBrawlDamageReporter.Report(new DangoBrawlDamageEvent
				{
					Source = EDangoBrawlDamageSource.Heal,
					SourceConfigId = action.Heal.ItemConfigId,
					TargetFighterUid = action.Heal.TargetFighterUId,
					Value = healValues[segmentIndex],
					SourceItemUid = action.Heal.ItemUId
				});
			}
		}
		if (action.ShieldAdd != null)
		{
			dangoBrawlDamageReporter.Report(new DangoBrawlDamageEvent
			{
				Source = EDangoBrawlDamageSource.Shield,
				TargetFighterUid = action.ShieldAdd.TargetFighterUId,
				Value = action.ShieldAdd.ShieldValue,
				SourceItemUid = action.ShieldAdd.ItemUId
			});
		}
		if (action.ReflectDamage != null)
		{
			RepeatedField<int> damages = action.ReflectDamage.Damages;
			if (damages != null && segmentIndex >= 0 && segmentIndex < damages.Count)
			{
				DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
				dangoBrawlDamageReporter.Report(new DangoBrawlDamageEvent
				{
					Source = EDangoBrawlDamageSource.Reflect,
					SourceConfigId = -1001,
					SourceFighterUid = (battleManager?.GetOppositeFighterUid(action.ReflectDamage.TargetFighterUId) ?? 0),
					TargetFighterUid = action.ReflectDamage.TargetFighterUId,
					Value = damages[segmentIndex]
				});
			}
		}
		if (action.Lifesteal != null)
		{
			RepeatedField<int> healValues2 = action.Lifesteal.HealValues;
			if (healValues2 != null && segmentIndex >= 0 && segmentIndex < healValues2.Count)
			{
				dangoBrawlDamageReporter.Report(new DangoBrawlDamageEvent
				{
					Source = EDangoBrawlDamageSource.Lifesteal,
					SourceConfigId = -1002,
					TargetFighterUid = action.Lifesteal.TargetFighterUId,
					Value = healValues2[segmentIndex]
				});
			}
		}
	}

	private int GetSegmentHitDelay(int skillConfigId, int segmentIndex)
	{
		return SkillManager.GetSegmentHitDelayMs(skillConfigId, segmentIndex);
	}

	private void ForceFlushStateTrack()
	{
		while (NextStateIdx < StateTrack.Count)
		{
			ApplyStateEntry(StateTrack[NextStateIdx]);
			NextStateIdx++;
		}
	}

	private static int ExtractTargetFighterUId(IDangoBrawlBattleAction action)
	{
		if (action.AttrChange != null)
		{
			return action.AttrChange.TargetFighterUId;
		}
		if (action.BuffChange != null)
		{
			return action.BuffChange.TargetFighterUId;
		}
		if (action.BuffRemove != null)
		{
			return action.BuffRemove.TargetFighterUId;
		}
		if (action.Death != null)
		{
			return action.Death.TargetFighterUId;
		}
		if (action.SkillCast != null)
		{
			return action.SkillCast.TargetFighterUId;
		}
		if (action.FatigueDamage != null)
		{
			return action.FatigueDamage.TargetFighterUId;
		}
		return 0;
	}

	private static DangoAttributeComponent? GetAttrComp(int fighterUid)
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			return null;
		}
		bool isSelfByFighterUid = battleManager.GetIsSelfByFighterUid(fighterUid);
		return battleManager.GetEntity(isSelfByFighterUid)?.GetComponent<DangoAttributeComponent>();
	}

	private static bool IsHpLikeAttr(int attrKey)
	{
		if (attrKey != 1)
		{
			return attrKey == 7;
		}
		return true;
	}
}
