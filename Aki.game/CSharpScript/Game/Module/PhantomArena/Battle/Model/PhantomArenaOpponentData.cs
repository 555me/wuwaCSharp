using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Battle.Ai;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class PhantomArenaOpponentData
{
	public int RoleId;

	public int FightId;

	public int CardLibraryNum;

	public int LastHandCardNum;

	public int HandCardNum;

	private readonly Dictionary<PhantomBattleRoleStatus, int> BattleStatusMap = new Dictionary<PhantomBattleRoleStatus, int>();

	private readonly Dictionary<PhantomBattleCardAttr, int> BattleAttrMap = new Dictionary<PhantomBattleCardAttr, int>();

	public int CanEvolveNum;

	public PhantomArenaCardTaskData TaskData;

	public PhantomArenaFieldData FieldData;

	public PhantomArenaRecycleData RecycleData;

	public CustomPromise? InitPromise;

	private readonly Dictionary<int, PhantomCardData> BattleCardMap = new Dictionary<int, PhantomCardData>();

	private readonly Dictionary<int, PhantomCardData> SlotCardMap = new Dictionary<int, PhantomCardData>();

	private List<NpcAiOperation> NpcAiOperationList = new List<NpcAiOperation>();

	public bool IsFieldActive;

	protected int PrevShowLifeInternal;

	public int PrevShowLife => PrevShowLifeInternal;

	public void CreateInitPromise()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		InitPromise = new CustomPromise();
	}

	public void InitPlayerData(PhantomBattleGamerFighterInfoCtx data)
	{
		BattleStatusMap.Clear();
		BattleAttrMap.Clear();
		RoleId = data.CardRoleId;
		HandCardNum = data.HandCardNum;
		RefreshCardLibraryNum(data.CardLibraryNum);
		RefreshCanEvolveNum(data.CanEvolveNum);
		InitBattleStatus(new Dictionary<int, int>((IDictionary<int, int>)data.BattleStatus));
	}

	public void InitNpcAiOperationData(NpcPhantomBattleFightInfo[] fightInfoList)
	{
		NpcAiOperationList = new List<NpcAiOperation>();
		foreach (NpcPhantomBattleFightInfo val in fightInfoList)
		{
			NpcBattleEvolve(val.PhantomBattleEvolveInfo);
			NpcBattleSlotInstead(val.PhantomBattleSlotInsteadInfo);
			NpcBattleSkillTrigger(val.PhantomBattleSkillTriggerInfo);
			NpcBattleBuffTrigger(val.PhantomBattleBuffTriggerInfo);
			NpcBattleCardSkill(val.NpcPhantomBattleCardSkillInfo);
			NpcBattleCardRoleSkill(val.NpcPhantomBattleCardRoleSkillInfo);
			NpcBattleGamerStatus(val.NpcPhantomBattleGamerStatusInfo);
			NpcBattleCardAttr(val.NpcPhantomBattleCardAttrInfo);
			NpcBattleEnterSlot(val.NpcPhantomBattleEnterSlotInfo);
			NpcPhantomBattleBackCardLibrary(val.NpcPhantomBattleBackCardLibrary);
			NpcPhantomBattleDiscardCard(val.NpcPhantomBattleDiscardInfo);
			NpcPhantomFourCostTaskDealCard(val.NpcPhantomFourCTaskDealCardInfo);
			NpcPhantomLeaveSlot(val.NpcPhantomLeaveSlot);
			NpcPhantomBattleBackSlotCardLibrary(val.NpcPhantomBattleBackSlotCardLibrary);
			NpcPhantomBattleReserveCardInfo(val.NpcPhantomBattleReserveCardInfo);
			PhantomBattleNpcCardUpdateInfo(val.PhantomBattleNpcCardUpdateInfo);
			PhantomBattleNpcClickCardSkillInfo(val.NpcPhantomBattleCardDurableSkillInfo);
		}
		CustomPromise? initPromise = InitPromise;
		if (initPromise != null)
		{
			initPromise.SetResult();
		}
		InitPromise = null;
	}

	public List<NpcAiOperation> GetNpcAiOperationList()
	{
		return NpcAiOperationList;
	}

	public void RefreshHandCardNum(int num, bool fire = true)
	{
		LastHandCardNum = HandCardNum;
		HandCardNum = num;
		if (fire)
		{
			EventSystem.Instance.Emit(EEventName.OpponentHandCardChange);
		}
	}

	public void RefreshCardLibraryNum(int num)
	{
		CardLibraryNum = num;
		EventSystem.Instance.Emit(EEventName.OpponentCardLibraryChange);
	}

	public void RefreshCanEvolveNum(int canEvolveNum)
	{
		CanEvolveNum = canEvolveNum;
	}

	private void InitBattleStatus(Dictionary<int, int> battleStatusMap)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomBattleRoleStatus> list = new List<PhantomBattleRoleStatus>();
		if (battleStatusMap == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in battleStatusMap)
		{
			PhantomBattleRoleStatus val = (PhantomBattleRoleStatus)item.Key;
			BattleStatusMap[val] = item.Value;
			list.Add(val);
		}
	}

	public void RefreshBattleStatus(Dictionary<int, int> battleStatusMap)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomBattleRoleStatus> list = new List<PhantomBattleRoleStatus>();
		if (battleStatusMap != null)
		{
			foreach (KeyValuePair<int, int> item in battleStatusMap)
			{
				PhantomBattleRoleStatus val = (PhantomBattleRoleStatus)item.Key;
				BattleStatusMap[val] = item.Value;
				list.Add(val);
			}
		}
		EventSystem.Instance.Emit(EEventName.OpponentBattleStatusChange, (IReadOnlyList<PhantomBattleRoleStatus>)list);
	}

	public void RefreshBattleHpStatus(int hpNum, bool fire)
	{
		BattleStatusMap[(PhantomBattleRoleStatus)0] = hpNum;
		if (fire)
		{
			EventSystem.Instance.Emit(EEventName.OpponentBattleStatusChange, (IReadOnlyList<PhantomBattleRoleStatus>)new List<PhantomBattleRoleStatus> { (PhantomBattleRoleStatus)0 });
		}
	}

	public void RefreshBattleAttr(Dictionary<int, int> battleAttrMap)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomBattleCardAttr> list = new List<PhantomBattleCardAttr>();
		if (battleAttrMap != null)
		{
			foreach (KeyValuePair<int, int> item in battleAttrMap)
			{
				PhantomBattleCardAttr val = (PhantomBattleCardAttr)item.Key;
				BattleAttrMap[val] = item.Value;
				list.Add(val);
			}
		}
		EventSystem.Instance.Emit(EEventName.OpponentBattleAttrChange, (IReadOnlyList<PhantomBattleCardAttr>)list);
	}

	public int GetBattleStatusValue(PhantomBattleRoleStatus status)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!BattleStatusMap.ContainsKey(status))
		{
			return 0;
		}
		return BattleStatusMap[status];
	}

	public int GetBattleBattleAttr(PhantomBattleCardAttr attr)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!BattleAttrMap.ContainsKey(attr))
		{
			return 0;
		}
		return BattleAttrMap[attr];
	}

	public void RefreshCardAttr(int fightId, Dictionary<int, int> battleStatusMap)
	{
		foreach (PhantomCardData value in BattleCardMap.Values)
		{
			if (value.FightId == fightId)
			{
				value.RefreshFightAttr(battleStatusMap);
			}
		}
		if (fightId == FieldData?.CardData?.FightId)
		{
			FieldData?.CardData?.RefreshFightAttr(battleStatusMap);
		}
	}

	public bool RemoveBattleCardDataByIndex(int index)
	{
		if (!SlotCardMap.ContainsKey(index))
		{
			return false;
		}
		PhantomCardData cardData = SlotCardMap[index];
		return RemoveBattleCardData(cardData);
	}

	private bool RemoveBattleCardData(PhantomCardData cardData)
	{
		bool flag = BattleCardMap.Remove(cardData.CardId);
		bool flag2 = SlotCardMap.Remove(cardData.Index);
		return flag & flag2;
	}

	public void SetBattleCardData(PhantomBattleFighterInfo data)
	{
		PhantomCardData phantomCardData = new PhantomCardData(isNpcCard: true);
		phantomCardData.RefreshFightData(data);
		RemoveBattleCardDataByIndex(phantomCardData.Index);
		BattleCardMap[phantomCardData.CardId] = phantomCardData;
		SlotCardMap[phantomCardData.Index] = phantomCardData;
	}

	public void SetBattleCardDataList(PhantomBattleFighterInfo[] dataList)
	{
		foreach (PhantomBattleFighterInfo battleCardData in dataList)
		{
			SetBattleCardData(battleCardData);
		}
	}

	public void NotifyExchangeBattleCard(PhantomBattleCardPosChangeInfo[] changeInfos)
	{
		PhantomCardData cardDataByFightId = GetCardDataByFightId(changeInfos[0].FighterUid);
		if (cardDataByFightId == null)
		{
			return;
		}
		if (cardDataByFightId != null && changeInfos.Length > 1 && changeInfos[1] != null && cardDataByFightId.Index != changeInfos[1].AfterPos)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AfterPos", changeInfos[0].AfterPos);
			buffer[1] = ("Index", cardDataByFightId.Index);
			instance.Error((ELogModule)269, (ELogAuthor)10, "卡牌A位置不正确,不满足交换条件", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (SlotCardMap.ContainsKey(changeInfos[0].AfterPos))
		{
			PhantomCardData phantomCardData = SlotCardMap[changeInfos[0].AfterPos];
			if (phantomCardData != null && changeInfos.Length > 1 && changeInfos[1] != null && phantomCardData.FightId != changeInfos[1].FighterUid)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("AfterPos", changeInfos[1].AfterPos);
				buffer2[1] = ("Index", phantomCardData.Index);
				instance2.Error((ELogModule)269, (ELogAuthor)10, "卡牌B位置不正确,不满足交换条件", (ReadOnlySpan<(string, object)>)buffer2);
				return;
			}
		}
		ExchangeBattleCard(cardDataByFightId.Index, changeInfos[0].AfterPos);
		if (changeInfos.Length > 1 && changeInfos[1] != null)
		{
			EventSystem.Instance.Emit(EEventName.NotifyBattleCardChange, p1: false, cardDataByFightId.Index, changeInfos[1].AfterPos);
		}
	}

	public void ExchangeBattleCard(int slotIndexA, int slotIndexB)
	{
		PhantomCardData phantomCardData = null;
		PhantomCardData phantomCardData2 = null;
		if (SlotCardMap.ContainsKey(slotIndexA))
		{
			phantomCardData = SlotCardMap[slotIndexA];
		}
		if (SlotCardMap.ContainsKey(slotIndexB))
		{
			phantomCardData2 = SlotCardMap[slotIndexB];
		}
		SlotCardMap.Remove(slotIndexA);
		SlotCardMap.Remove(slotIndexB);
		if (phantomCardData != null)
		{
			phantomCardData.Index = slotIndexB;
			SlotCardMap[phantomCardData.Index] = phantomCardData;
		}
		if (phantomCardData2 != null)
		{
			phantomCardData2.Index = slotIndexA;
			SlotCardMap[phantomCardData2.Index] = phantomCardData2;
		}
	}

	public void BackToLibrary(NpcPhantomBattleBackCardLibrary info)
	{
		RefreshCardLibraryNum(info.CurCardLibraryNum);
		RefreshHandCardNum(info.HandCardNum, fire: false);
	}

	public void BackSlotCardToLibrary(int index, int cardLibraryNum)
	{
		RemoveBattleCardDataByIndex(index);
		RefreshCardLibraryNum(cardLibraryNum);
	}

	public void ReverseCard(NpcPhantomBattleReserveCardInfo info)
	{
		RefreshCardLibraryNum(info.CurCardLibraryNum);
		RefreshHandCardNum(info.HandCardNum);
	}

	public int GetBattleCardIndexByCardId(int cardId)
	{
		if (BattleCardMap.ContainsKey(cardId))
		{
			return BattleCardMap[cardId]?.Index ?? (-1);
		}
		return -1;
	}

	public List<int> GetBattleCardIndexList(List<int> fightIdList)
	{
		List<int> list = new List<int>();
		foreach (PhantomCardData value in BattleCardMap.Values)
		{
			if (fightIdList.Contains(value.FightId))
			{
				list.Add(value.Index);
			}
		}
		return list;
	}

	public PhantomCardData GetBattleCardByCardId(int cardId)
	{
		if (!BattleCardMap.ContainsKey(cardId))
		{
			return null;
		}
		return BattleCardMap[cardId];
	}

	public List<int> GetFightIdList(List<int> cardIdList)
	{
		List<int> list = new List<int>();
		foreach (int cardId in cardIdList)
		{
			if (BattleCardMap.ContainsKey(cardId))
			{
				PhantomCardData phantomCardData = BattleCardMap[cardId];
				if (phantomCardData != null)
				{
					list.Add(phantomCardData.FightId);
				}
			}
		}
		return list;
	}

	public PhantomCardData GetCardDataByFightId(int fightId)
	{
		foreach (PhantomCardData value in BattleCardMap.Values)
		{
			if (value.FightId == fightId)
			{
				return value;
			}
		}
		return null;
	}

	public PhantomCardData GetCardDataByIndex(int index)
	{
		if (!SlotCardMap.ContainsKey(index))
		{
			return null;
		}
		return SlotCardMap[index];
	}

	public List<PhantomCardData> GetCardDataList()
	{
		return new List<PhantomCardData>(BattleCardMap.Values);
	}

	public void ClearHandData()
	{
		HandCardNum = 0;
	}

	public void InitTaskData(PhantomBattleGamerFourCTaskInfo data)
	{
		TaskData = new PhantomArenaCardTaskData(isOwn: false);
		TaskData.SetTaskData(data);
	}

	public void RefreshTaskData(PhantomBattleGamerFourCTaskInfo data)
	{
		if (TaskData != null)
		{
			TaskData.SetTaskData(data);
		}
		else
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)10, "任务数据为空", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void InitFieldData()
	{
		FieldData = new PhantomArenaFieldData();
	}

	public void RefreshFieldLockData(int remainRound, bool fire = true)
	{
		if (FieldData != null)
		{
			FieldData.SetSealRemainRound(remainRound);
			if (fire)
			{
				EventSystem.Instance.Emit(EEventName.OpponentSealFieldChange, remainRound);
			}
		}
	}

	public void InitRecycleData()
	{
		RecycleData = new PhantomArenaRecycleData();
	}

	public void RefreshRecycleLockData(int remainRound)
	{
		if (RecycleData != null)
		{
			RecycleData.SealRemainRound = remainRound;
		}
	}

	public PhantomCardData CreatePhantomCardData(int cardId, int configId)
	{
		PhantomCardData phantomCardData = new PhantomCardData(isNpcCard: true);
		phantomCardData.InitDataByNpc(cardId, configId);
		return phantomCardData;
	}

	public bool HasFourCostInHand()
	{
		if (TaskData == null || !TaskData.IsAllFinish || !TaskData.IsExecuteFourCostLogic)
		{
			return false;
		}
		foreach (PhantomCardData value in BattleCardMap.Values)
		{
			if (value.IsFourCost)
			{
				return false;
			}
		}
		return true;
	}

	public void RemoveFightCardListToRecycle(IEnumerable<int> cardIdList)
	{
		foreach (int cardId in cardIdList)
		{
			if (BattleCardMap.ContainsKey(cardId))
			{
				PhantomCardData cardData = BattleCardMap[cardId];
				RemoveBattleCardData(cardData);
			}
		}
	}

	private void NpcBattleEvolve(NpcPhantomBattleEvolveInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.EvolveCard, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcBattleSlotInstead(NpcPhantomBattleSlotInsteadInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.ChangeCard, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcBattleSkillTrigger(PhantomBattleSkillTriggerInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.SkillTrigger, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcBattleBuffTrigger(PhantomBattleBuffTriggerInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.AddBuff, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcBattleCardSkill(NpcPhantomBattleCardSkillInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.UseCardSkill, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcBattleCardRoleSkill(NpcPhantomBattleCardRoleSkillInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.UseRoleSkill, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcBattleGamerStatus(NpcPhantomBattleGamerStatusInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.GamerStatus, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcBattleCardAttr(NpcPhantomBattleCardAttrInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.CardAttr, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcBattleEnterSlot(NpcPhantomBattleEnterSlotInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.SettingCard, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcPhantomBattleBackCardLibrary(NpcPhantomBattleBackCardLibrary info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.BackToLibrary, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcPhantomBattleDiscardCard(NpcPhantomBattleDiscardInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.DiscardCard, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcPhantomFourCostTaskDealCard(NpcPhantomFourCTaskDealCardInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.FourCostTask, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcPhantomLeaveSlot(NpcPhantomLeaveSlot info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.LeaveSlot, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcPhantomBattleBackSlotCardLibrary(NpcPhantomBattleBackSlotCardLibrary info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.BackSlotCardLibrary, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void NpcPhantomBattleReserveCardInfo(NpcPhantomBattleReserveCardInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.ReserveCard, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void PhantomBattleNpcCardUpdateInfo(PhantomBattleNpcCardUpdateInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.NpcCardUpdate, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	private void PhantomBattleNpcClickCardSkillInfo(NpcPhantomBattleCardDurableSkillInfo info)
	{
		if (info != null)
		{
			NpcAiOperation aiOperation = PhantomArenaAiOperationFactory.GetAiOperation(EPhantomArenaAiOperationType.ClickCardSkill, info);
			NpcAiOperationList.Add(aiOperation);
		}
	}

	public void SetPrevShowLife(int value)
	{
		PrevShowLifeInternal = value;
	}
}
