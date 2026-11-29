using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;

public class DangoBrawlBattleBuffManager
{
	private readonly Dictionary<int, BuffInfo> SelfBuffs = new Dictionary<int, BuffInfo>();

	private readonly Dictionary<int, BuffInfo> OpponentBuffs = new Dictionary<int, BuffInfo>();

	private readonly Dictionary<IDangoBrawlBattleAction, BuffVisualDelta> PendingVisualDelta = new Dictionary<IDangoBrawlBattleAction, BuffVisualDelta>();

	private readonly List<(int TargetFighterUId, int BuffUId)> PendingRemovals = new List<(int, int)>();

	private readonly DangoBrawlBattleBuffEffectManager EffectManager = new DangoBrawlBattleBuffEffectManager();

	public void Init()
	{
		EffectManager.Init();
	}

	public bool ApplyStateForAction(IDangoBrawlBattleAction action)
	{
		bool result = false;
		if (action.BuffChange != null)
		{
			BuffVisualDelta value = ComputeBuffChangeDelta(action.BuffChange);
			ApplyBuffChange(action.BuffChange);
			result = true;
			PendingVisualDelta[action] = value;
		}
		if (action.BuffRemove != null)
		{
			BuffVisualDelta buffVisualDelta = ComputeBuffRemoveDelta(action.BuffRemove);
			if (buffVisualDelta != null)
			{
				PendingVisualDelta[action] = buffVisualDelta;
			}
			if (ApplyBuffRemove(action.BuffRemove))
			{
				result = true;
			}
		}
		return result;
	}

	public void PlayVisualForAction(IDangoBrawlBattleAction action)
	{
		if (PendingVisualDelta.Remove(action, out BuffVisualDelta value) && value.Op != EDangoBrawlBuffVisualOp.None)
		{
			LogBuffVisualDelta(value);
			EffectManager.PlayEffectByDelta(value);
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBattleBuffVisualCue, value);
			ReportBuffGainText(value);
		}
	}

	private void ReportBuffGainText(BuffVisualDelta delta)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (delta.Op != EDangoBrawlBuffVisualOp.Add && delta.Op != EDangoBrawlBuffVisualOp.StackChange)
		{
			return;
		}
		int num = delta.NewStack - delta.OldStack;
		if (num <= 0)
		{
			return;
		}
		Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(delta.BuffConfigId);
		if (buffConfigById.HasValue)
		{
			DangoBrawlBuff value = buffConfigById.Value;
			int damageTxtBuffId = value.DamageTxtBuffId;
			if (damageTxtBuffId != 0)
			{
				(DangoBrawlModel.Instance.GetBattleManager()?.Damage)?.Report(new DangoBrawlDamageEvent
				{
					Source = EDangoBrawlDamageSource.BuffGain,
					SourceConfigId = delta.BuffConfigId,
					SourceFighterUid = delta.SourceFighterUId,
					TargetFighterUid = delta.TargetFighterUId,
					Value = num,
					ShowType = damageTxtBuffId,
					SourceItemUid = delta.SourceItemUId
				});
			}
		}
	}

	private BuffVisualDelta ComputeBuffChangeDelta(DangoBrawlFightActionBuffChangeInfo info)
	{
		GetDictByFighter(info.TargetFighterUId).TryGetValue(info.BuffUId, out BuffInfo value);
		BuffVisualDelta buffVisualDelta = new BuffVisualDelta
		{
			SourceFighterUId = info.SourceFighterUId,
			TargetFighterUId = info.TargetFighterUId,
			BuffUId = info.BuffUId,
			BuffConfigId = info.BuffConfigId,
			OldStack = (value?.Stack ?? 0),
			NewStack = info.Stack,
			OldRemainingMs = (value?.RemainingMs ?? 0),
			NewRemainingMs = info.RemainingMs,
			SourceItemUId = info.SourceItemUId
		};
		if (value == null)
		{
			buffVisualDelta.Op = EDangoBrawlBuffVisualOp.Add;
		}
		else if (value.Stack != info.Stack)
		{
			buffVisualDelta.Op = EDangoBrawlBuffVisualOp.StackChange;
		}
		return buffVisualDelta;
	}

	private BuffVisualDelta? ComputeBuffRemoveDelta(DangoBrawlFightActionBuffRemoveInfo info)
	{
		if (!GetDictByFighter(info.TargetFighterUId).TryGetValue(info.BuffUId, out BuffInfo value))
		{
			return null;
		}
		return new BuffVisualDelta
		{
			Op = EDangoBrawlBuffVisualOp.Remove,
			TargetFighterUId = info.TargetFighterUId,
			BuffUId = info.BuffUId,
			BuffConfigId = value.BuffConfigId,
			OldStack = value.Stack,
			NewStack = 0,
			OldRemainingMs = value.RemainingMs,
			NewRemainingMs = 0,
			SourceItemUId = value.SourceItemUId
		};
	}

	private static void LogBuffVisualDelta(BuffVisualDelta delta)
	{
	}

	private void ApplyBuffChange(DangoBrawlFightActionBuffChangeInfo info)
	{
		Dictionary<int, BuffInfo> dictByFighter = GetDictByFighter(info.TargetFighterUId);
		if (dictByFighter.TryGetValue(info.BuffUId, out var value))
		{
			value.CopyFromChangeInfo(info);
			return;
		}
		BuffInfo buffInfo = new BuffInfo();
		buffInfo.CopyFromChangeInfo(info);
		dictByFighter[info.BuffUId] = buffInfo;
	}

	private bool ApplyBuffRemove(DangoBrawlFightActionBuffRemoveInfo info)
	{
		if (!GetDictByFighter(info.TargetFighterUId).ContainsKey(info.BuffUId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BuffUId", info.BuffUId);
			buffer[1] = ("TargetFighterUId", info.TargetFighterUId);
			instance.Warn((ELogModule)348, (ELogAuthor)78, "[BuffManager] ApplyBuffRemove 找不到对应 Buff", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		PendingRemovals.Add((info.TargetFighterUId, info.BuffUId));
		return true;
	}

	public void FlushPendingRemovals()
	{
		if (PendingRemovals.Count == 0)
		{
			return;
		}
		foreach (var (fighterUid, key) in PendingRemovals)
		{
			GetDictByFighter(fighterUid).Remove(key);
		}
		PendingRemovals.Clear();
	}

	private Dictionary<int, BuffInfo> GetDictByFighter(int fighterUid)
	{
		DangoBrawlBattleManager? battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null || !battleManager.GetIsSelfByFighterUid(fighterUid))
		{
			return OpponentBuffs;
		}
		return SelfBuffs;
	}

	public void ReportBuffTick(DangoBrawlFightActionBuffTickInfo buffTick)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		BuffInfo buffInfo = FindBuffByUid(buffTick.BuffUId);
		if (buffInfo == null)
		{
			Log.Instance.Warn((ELogModule)348, (ELogAuthor)78, "[ReportBuffTick] 找不到对应 Buff，跳过飘字", new ReadOnlySpan<(string, object)>(("BuffUId", (object)buffTick.BuffUId)));
			return;
		}
		if (buffTick.NextReadyMs > 0 && DangoBrawlUtil.ShouldTriggerItemUIEffect(buffInfo.SourceItemUId, EDangoBrawlUIEffectSource.BuffTick))
		{
			Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(buffInfo.BuffConfigId);
			DangoBrawlBuff valueOrDefault;
			if (buffConfigById.HasValue)
			{
				valueOrDefault = buffConfigById.GetValueOrDefault();
				if (valueOrDefault.NeedBuffTickUICD && !DangoBrawlUtil.IsBagItemByUid(buffInfo.SourceItemUId))
				{
					EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemCdUpdate, buffInfo.SourceItemUId, buffTick.NextReadyMs);
				}
			}
			if (buffConfigById.HasValue)
			{
				valueOrDefault = buffConfigById.GetValueOrDefault();
				if (valueOrDefault.NeedBuffTickUIEffect)
				{
					EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemUIEffectShow, new DangoBrawlItemUIEffectData
					{
						ItemUId = buffInfo.SourceItemUId,
						IsTriggerLimit = false
					});
				}
			}
		}
		DangoBrawlDamageInfo damageInfo = buffTick.DamageInfo;
		if (((damageInfo != null) ? damageInfo.Damages : null) == null || damageInfo.Damages.Count == 0)
		{
			return;
		}
		DangoBrawlDamageReporter dangoBrawlDamageReporter = DangoBrawlModel.Instance.GetBattleManager()?.Damage;
		if (dangoBrawlDamageReporter == null)
		{
			return;
		}
		bool isCrit = damageInfo.IsCrit;
		foreach (DangoBrawlDamageSegment damage in damageInfo.Damages)
		{
			dangoBrawlDamageReporter.Report(new DangoBrawlDamageEvent
			{
				Source = EDangoBrawlDamageSource.BuffTick,
				SourceConfigId = buffInfo.BuffConfigId,
				SourceFighterUid = buffInfo.SourceFighterUId,
				TargetFighterUid = buffInfo.TargetFighterUId,
				Value = damage.Damage,
				IsCrit = isCrit,
				ShowType = damage.ShowType,
				SourceItemUid = damage.ItemUId
			});
		}
	}

	public List<BuffInfo> GetCurrentBuffs(bool isSelf)
	{
		return new List<BuffInfo>((isSelf ? SelfBuffs : OpponentBuffs).Values);
	}

	public bool TryGetBuffBrief(int buffUid, out int sourceItemUid, out int buffConfigId)
	{
		BuffInfo buffInfo = FindBuffByUid(buffUid);
		if (buffInfo == null)
		{
			sourceItemUid = 0;
			buffConfigId = 0;
			return false;
		}
		sourceItemUid = buffInfo.SourceItemUId;
		buffConfigId = buffInfo.BuffConfigId;
		return true;
	}

	private BuffInfo? FindBuffByUid(int buffUid)
	{
		if (SelfBuffs.TryGetValue(buffUid, out BuffInfo value))
		{
			return value;
		}
		if (OpponentBuffs.TryGetValue(buffUid, out BuffInfo value2))
		{
			return value2;
		}
		return null;
	}

	public void Destroy()
	{
		EffectManager.Destroy();
		PendingVisualDelta.Clear();
		PendingRemovals.Clear();
		SelfBuffs.Clear();
		OpponentBuffs.Clear();
	}
}
