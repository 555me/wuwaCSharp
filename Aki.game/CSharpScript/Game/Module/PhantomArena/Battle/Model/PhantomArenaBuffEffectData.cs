using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class PhantomArenaBuffEffectData
{
	private readonly List<IBuffEffectData> BuffEffectDataList = new List<IBuffEffectData>();

	public ISkillTriggerInfo CardSkillTriggerInfo;

	public ISkillTriggerInfo RoleSkillTriggerInfo;

	private void CreateBuffEffectData(PhantomBattleSkillTriggerInfo skillTriggerInfo, Nullable notifyId = null)
	{
		IBuffEffectData buffData = NewBuffEffectData(skillTriggerInfo, notifyId);
		PushBuffEffectData(buffData);
	}

	private void PushBuffEffectData(IBuffEffectData buffData)
	{
		BuffEffectDataList.Add(buffData);
		HandleReconstructCardEffect(buffData);
	}

	private void HandleReconstructCardEffect(IBuffEffectData buffData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		PhantomBattleEffectResultInfo effect = buffData.Effect;
		if (((effect != null) ? effect.PhantomBattleReconstruct : null) != null)
		{
			PhantomBattleReconstruct phantomBattleReconstruct = buffData.Effect.PhantomBattleReconstruct;
			if ((int)phantomBattleReconstruct.Camp == 1)
			{
				PhantomArenaBattleModel.Instance.AddWaitReconstructCardIdList((IEnumerable<int>)phantomBattleReconstruct.CardUid);
			}
		}
	}

	public void PushBuffEffectDataBySkillList(PhantomBattleSkillTriggerInfo[] skillTriggerInfoList, ENotifyMessageId notifyId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhantomBattleSkillTriggerInfo skillTriggerInfo in skillTriggerInfoList)
		{
			CreateBuffEffectData(skillTriggerInfo, notifyId);
		}
		EventSystem.Instance.Emit(EEventName.PhantomArenaTriggerSkillEffect);
	}

	public void PushBuffEffectDataBySkill(PhantomBattleSkillTriggerInfo skillTriggerInfo)
	{
		CreateBuffEffectData(skillTriggerInfo);
		EventSystem.Instance.Emit(EEventName.PhantomArenaTriggerSkillEffect);
	}

	private void PushBuffEffectDataByEffect(PhantomBattleBuffTriggerInfo buffTriggerInfo, ENotifyMessageId notifyId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		BuffEffectData buffData = new BuffEffectData
		{
			SourceFightId = buffTriggerInfo.SourceFighterUId,
			SkillId = buffTriggerInfo.PhantomBattleBuffId,
			SelectFightIdList = new List<int>((IEnumerable<int>)buffTriggerInfo.SelectFighterUId),
			Effect = buffTriggerInfo.PhantomBattleEffectResultInfo,
			NotifyId = notifyId
		};
		PushBuffEffectData(buffData);
	}

	public void PushBuffEffectDataByEffectList(PhantomBattleBuffTriggerInfo[] buffTriggerInfoList, ENotifyMessageId notifyId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhantomBattleBuffTriggerInfo buffTriggerInfo in buffTriggerInfoList)
		{
			PushBuffEffectDataByEffect(buffTriggerInfo, notifyId);
		}
		EventSystem.Instance.Emit(EEventName.PhantomArenaTriggerSkillEffect);
	}

	public void PushBuffEffectDataByNpc(int fightId, NpcPhantomBattleCardSkillInfo info, ENotifyMessageId notifyId, bool isWaitEffect)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		BuffEffectData buffData = new BuffEffectData
		{
			SourceFightId = fightId,
			SkillId = info.SkillId,
			SelectFightIdList = new List<int>((IEnumerable<int>)info.SelectFighterUId),
			Effect = info.PhantomBattleEffectResultInfo,
			NotifyId = notifyId
		};
		PushBuffEffectData(buffData);
		if (isWaitEffect)
		{
			EventSystem.Instance.Emit(EEventName.PhantomArenaTriggerSkillEffect);
		}
	}

	public void PushBuffEffectDataByNpc(int fightId, NpcPhantomBattleCardDurableSkillInfo info, ENotifyMessageId notifyId, bool isWaitEffect)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		BuffEffectData buffData = new BuffEffectData
		{
			SourceFightId = fightId,
			SkillId = info.SkillId,
			SelectFightIdList = new List<int>((IEnumerable<int>)info.SelectFighterUId),
			Effect = info.PhantomBattleEffectResultInfo,
			NotifyId = notifyId
		};
		PushBuffEffectData(buffData);
		if (isWaitEffect)
		{
			EventSystem.Instance.Emit(EEventName.PhantomArenaTriggerSkillEffect);
		}
	}

	public IBuffEffectData PopBuffEffectData()
	{
		if (BuffEffectDataList.Count > 0)
		{
			IBuffEffectData result = BuffEffectDataList[0];
			BuffEffectDataList.RemoveAt(0);
			return result;
		}
		return null;
	}

	public void SetCardSkillTriggerInfo(EPhantomArenaBuffEffectType effectType, List<int> fightIdList, int selectNum, int cardId, bool isFight, int skillId, bool isClickInteract)
	{
		CardSkillTriggerInfo = new SkillTriggerInfo
		{
			InteractType = effectType,
			SelectFightIdList = fightIdList,
			SelectNum = selectNum,
			SkillId = skillId,
			DataId = cardId,
			IsRole = false,
			IsPassive = false,
			IsFight = isFight,
			IsClickInteract = isClickInteract
		};
	}

	public void SetRoleSkillTriggerInfo(EPhantomArenaBuffEffectType effectType, List<int> fightIdList, int selectNum, int skillId)
	{
		RoleSkillTriggerInfo = new SkillTriggerInfo
		{
			InteractType = effectType,
			SelectFightIdList = fightIdList,
			SelectNum = selectNum,
			DataId = skillId,
			IsRole = true,
			IsPassive = false,
			IsFight = false,
			IsClickInteract = false
		};
	}

	public IBuffEffectData NewBuffEffectData(PhantomBattleSkillTriggerInfo skillTriggerInfo, Nullable notifyId = null)
	{
		return new BuffEffectData
		{
			SourceFightId = skillTriggerInfo.SourceFighterUId,
			SkillId = skillTriggerInfo.SkillId,
			SelectFightIdList = new List<int>((IEnumerable<int>)skillTriggerInfo.SelectFighterUId),
			Effect = skillTriggerInfo.PhantomBattleEffectResultInfo,
			NotifyId = notifyId
		};
	}
}
