using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class PhantomArenaOwnData
{
	public int RoleId;

	public int FightId;

	public int CardLibraryNum;

	private readonly Dictionary<PhantomBattleRoleStatus, int> BattleStatusMap = new Dictionary<PhantomBattleRoleStatus, int>();

	private readonly Dictionary<PhantomBattleCardAttr, int> BattleAttrMap = new Dictionary<PhantomBattleCardAttr, int>();

	private readonly Dictionary<int, PhantomCardData> HandCardMap = new Dictionary<int, PhantomCardData>();

	private readonly List<int> HandCardIdList = new List<int>();

	private readonly Dictionary<int, PhantomCardData> BattleCardMap = new Dictionary<int, PhantomCardData>();

	private readonly Dictionary<int, PhantomCardData> SlotCardMap = new Dictionary<int, PhantomCardData>();

	public PhantomArenaCardTaskData TaskData;

	public PhantomArenaFieldData FieldData;

	public PhantomArenaRecycleData RecycleData;

	public int CanEvolveNum;

	public bool CanShowFourCostView;

	public int CoreCardId;

	public int DiscardCardNum;

	public int RequestCardId;

	public bool IsFieldActive;

	protected int PrevShowLifeInternal;

	public int MonsterCardLength
	{
		get
		{
			int num = 0;
			foreach (PhantomCardData value in BattleCardMap.Values)
			{
				if (value.IsNormal)
				{
					num++;
				}
			}
			return num;
		}
	}

	public bool RecycleIsInSeal => RecycleData?.IsSeal ?? false;

	public int PrevShowLife => PrevShowLifeInternal;

	private void SetBattleCardData(PhantomCardData cardData)
	{
		BattleCardMap[cardData.CardId] = cardData;
		SlotCardMap[cardData.Index] = cardData;
		EventSystem.Instance.Emit(EEventName.RefreshBattleCardNum);
	}

	private bool RemoveBattleCardData(PhantomCardData cardData)
	{
		bool flag = BattleCardMap.Remove(cardData.CardId);
		bool flag2 = false;
		if (SlotCardMap.ContainsKey(cardData.Index))
		{
			PhantomCardData phantomCardData = SlotCardMap[cardData.Index];
			if (phantomCardData != null && phantomCardData.CardId == cardData.CardId)
			{
				SlotCardMap.Remove(cardData.Index);
			}
			flag2 = true;
		}
		EventSystem.Instance.Emit(EEventName.RefreshBattleCardNum);
		return flag & flag2;
	}

	private void AddHandCardData(PhantomBattleHandCardInfo dataInfo)
	{
		PhantomCardData phantomCardData = new PhantomCardData();
		phantomCardData.InitData(dataInfo);
		HandCardMap[phantomCardData.CardId] = phantomCardData;
		HandCardIdList.Add(phantomCardData.CardId);
	}

	public void InitHandData(PhantomBattleHandCardInfo[] dataInfoList)
	{
		ClearHandData();
		foreach (PhantomBattleHandCardInfo dataInfo in dataInfoList)
		{
			AddHandCardData(dataInfo);
		}
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "初始化手牌数据", new ReadOnlySpan<(string, object)>(("Id", (object)HandCardIdList)));
	}

	public void RefreshHandData(PhantomBattleHandCardInfo[] dataInfoList)
	{
		foreach (PhantomBattleHandCardInfo val in dataInfoList)
		{
			if (HandCardMap.ContainsKey(val.CardUid))
			{
				PhantomCardData phantomCardData = HandCardMap[val.CardUid];
				if (phantomCardData != null)
				{
					phantomCardData.InitData(val);
					continue;
				}
			}
			AddHandCardData(val);
		}
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "刷新手牌数据", new ReadOnlySpan<(string, object)>(("Id", (object)HandCardIdList)));
	}

	public void AddHandDataList(PhantomBattleHandCardInfo[] dataInfoList, bool fire = true)
	{
		List<int> list = new List<int>();
		foreach (PhantomBattleHandCardInfo val in dataInfoList)
		{
			if (!HandCardMap.ContainsKey(val.CardUid))
			{
				AddHandCardData(val);
			}
			list.Add(val.CardUid);
		}
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "新增手牌数据", new ReadOnlySpan<(string, object)>(("数据", (object)list)));
		if (fire)
		{
			EventSystem.Instance.Emit(EEventName.OwnHandCardAdd, (IReadOnlyList<int>)list);
		}
	}

	public void RemoveHandDataList(List<int> discardIdList)
	{
		foreach (int discardId in discardIdList)
		{
			RemoveHandCardByCardId(discardId);
		}
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "移除手牌数据", new ReadOnlySpan<(string, object)>(("数据", (object)discardIdList)));
		EventSystem.Instance.Emit(EEventName.OwnHandCardRemove, (IReadOnlyList<int>)discardIdList);
	}

	public void RemoveHandCardByCardId(int cardId)
	{
		HandCardMap.Remove(cardId);
		int num = HandCardIdList.IndexOf(cardId);
		if (num >= 0)
		{
			HandCardIdList.RemoveAt(num);
		}
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "移除手牌数据", new ReadOnlySpan<(string, object)>(("CardId", (object)cardId)));
	}

	public void AddFourCostCard(PhantomBattleHandCardInfo dataInfo)
	{
		AddHandCardData(dataInfo);
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "新增4Cost手牌", new ReadOnlySpan<(string, object)>(("CardId", (object)dataInfo.CardUid)));
		CanShowFourCostView = true;
		CoreCardId = dataInfo.CardUid;
		EventSystem.Instance.Emit(EEventName.OwnHandCardAddFourCost, dataInfo.CardUid);
	}

	public void InitPlayerData(PhantomBattleGamerFighterInfoCtx data)
	{
		BattleStatusMap.Clear();
		BattleAttrMap.Clear();
		RoleId = data.CardRoleId;
		RefreshCardLibraryNum(data.CardLibraryNum);
		RefreshCanEvolveNum(data.CanEvolveNum);
		InitBattleStatus(new Dictionary<int, int>((IDictionary<int, int>)data.BattleStatus));
		InitBattleAttr(new Dictionary<int, int>((IDictionary<int, int>)data.BattleAttr));
	}

	private void InitBattleAttr(Dictionary<int, int> battleAttrMap)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomBattleCardAttr> list = new List<PhantomBattleCardAttr>();
		if (battleAttrMap == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in battleAttrMap)
		{
			PhantomBattleCardAttr val = (PhantomBattleCardAttr)item.Key;
			BattleAttrMap[val] = item.Value;
			list.Add(val);
		}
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
		EventSystem.Instance.Emit(EEventName.OwnBattleStatusChange, (IReadOnlyList<PhantomBattleRoleStatus>)list);
	}

	public void RefreshBattleHpStatus(int hpNum, bool fire)
	{
		BattleStatusMap[(PhantomBattleRoleStatus)0] = hpNum;
		if (fire)
		{
			EventSystem.Instance.Emit(EEventName.OwnBattleStatusChange, (IReadOnlyList<PhantomBattleRoleStatus>)new List<PhantomBattleRoleStatus> { (PhantomBattleRoleStatus)0 });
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
		EventSystem.Instance.Emit(EEventName.OwnBattleAttrChange, (IReadOnlyList<PhantomBattleCardAttr>)list);
	}

	public void RefreshCanEvolveNum(int canEvolveNum)
	{
		CanEvolveNum = canEvolveNum;
	}

	public void RefreshCardAttr(int fightId, Dictionary<int, int> battleAttrMap)
	{
		foreach (PhantomCardData value in BattleCardMap.Values)
		{
			if (value.FightId == fightId)
			{
				value.RefreshFightAttr(battleAttrMap);
			}
		}
		if (fightId == FieldData?.CardData?.FightId)
		{
			FieldData?.CardData?.RefreshFightAttr(battleAttrMap);
		}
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

	public void HandCardToFightCard(PhantomCardData cardData, PhantomBattleFighterInfo data)
	{
		RemoveHandCardByCardId(cardData.CardId);
		cardData.RefreshFightData(data);
		SetBattleCardData(cardData);
	}

	public void FightCardToHandCard(PhantomBattleHandCardInfo data)
	{
		if (BattleCardMap.ContainsKey(data.CardUid))
		{
			PhantomCardData phantomCardData = BattleCardMap[data.CardUid];
			RemoveBattleCardData(phantomCardData);
			phantomCardData.InitData(data);
			HandCardMap[phantomCardData.CardId] = phantomCardData;
			HandCardIdList.Add(phantomCardData.CardId);
		}
	}

	public void FightCardToRecycle(PhantomBattleBackSlotCardLibraryResponse data)
	{
		if (BattleCardMap.ContainsKey(data.CardUid))
		{
			PhantomCardData cardData = BattleCardMap[data.CardUid];
			RemoveBattleCardData(cardData);
			RefreshCardLibraryNum(data.CurCardLibraryNum);
		}
	}

	public void FightCardToFunctional(int cardId)
	{
		if (BattleCardMap.ContainsKey(cardId))
		{
			PhantomCardData phantomCardData = BattleCardMap[cardId];
			if (phantomCardData != null)
			{
				RemoveBattleCardData(phantomCardData);
			}
		}
	}

	public void DestroyFightCard(int cardId)
	{
		if (BattleCardMap.ContainsKey(cardId))
		{
			PhantomCardData cardData = BattleCardMap[cardId];
			RemoveBattleCardData(cardData);
		}
	}

	public void RemoveCardToLibrary(int cardId, int cardHeapSize)
	{
		if (BattleCardMap.ContainsKey(cardId))
		{
			PhantomCardData cardData = BattleCardMap[cardId];
			RemoveBattleCardData(cardData);
			RefreshCardLibraryNum(cardHeapSize);
		}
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

	public void RemoveHandCardListToRecycle(IEnumerable<int> cardIdList)
	{
		foreach (int cardId in cardIdList)
		{
			RemoveHandCardByCardId(cardId);
		}
	}

	public List<int> GetHandCardIdList()
	{
		return HandCardIdList;
	}

	public PhantomCardData GetHandCardDataByCardId(int cardId)
	{
		if (!HandCardMap.ContainsKey(cardId))
		{
			return null;
		}
		return HandCardMap[cardId];
	}

	public PhantomCardData GetBattleCardByCardId(int cardId)
	{
		if (!BattleCardMap.ContainsKey(cardId))
		{
			return null;
		}
		return BattleCardMap[cardId];
	}

	public bool HasBattleCardByCardId(int cardId)
	{
		return BattleCardMap.ContainsKey(cardId);
	}

	public List<PhantomCardData> GetBattleCardDataList()
	{
		return new List<PhantomCardData>(BattleCardMap.Values);
	}

	public List<PhantomCardData> GetHandCardDataList()
	{
		List<PhantomCardData> list = new List<PhantomCardData>();
		foreach (int handCardId in HandCardIdList)
		{
			if (HandCardMap.ContainsKey(handCardId))
			{
				PhantomCardData phantomCardData = HandCardMap[handCardId];
				if (phantomCardData != null)
				{
					list.Add(phantomCardData);
				}
			}
		}
		return list;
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
			instance.Error((ELogModule)272, (ELogAuthor)10, "卡牌A位置不正确,不满足交换条件", (ReadOnlySpan<(string, object)>)buffer);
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
				instance2.Error((ELogModule)272, (ELogAuthor)10, "卡牌B位置不正确,不满足交换条件", (ReadOnlySpan<(string, object)>)buffer2);
				return;
			}
		}
		ExchangeBattleCardData(changeInfos[0].AfterPos, cardDataByFightId.Index);
		if (changeInfos.Length > 1 && changeInfos[1] != null)
		{
			EventSystem.Instance.Emit(EEventName.NotifyBattleCardChange, p1: false, cardDataByFightId.Index, changeInfos[1].AfterPos);
		}
	}

	public void ExchangeBattleCardData(int targetIndex, int startIndex)
	{
		PhantomCardData phantomCardData = null;
		PhantomCardData phantomCardData2 = null;
		if (SlotCardMap.ContainsKey(startIndex))
		{
			phantomCardData = SlotCardMap[startIndex];
		}
		if (SlotCardMap.ContainsKey(targetIndex))
		{
			phantomCardData2 = SlotCardMap[targetIndex];
		}
		SlotCardMap.Remove(startIndex);
		SlotCardMap.Remove(targetIndex);
		if (phantomCardData != null)
		{
			phantomCardData.Index = targetIndex;
			SlotCardMap[phantomCardData.Index] = phantomCardData;
		}
		if (phantomCardData2 != null)
		{
			phantomCardData2.Index = startIndex;
			SlotCardMap[phantomCardData2.Index] = phantomCardData2;
		}
	}

	public void EvolveBattleCardData(PhantomCardData cardData, PhantomBattleEvolveResponse response)
	{
		RefreshCanEvolveNum(response.CanEvolveNum);
		RefreshCardLibraryNum(response.CardLibraryNum);
		PhantomBattleFighterInfo phantomBattleFighterInfo = response.PhantomBattleFighterInfo;
		if (phantomBattleFighterInfo == null)
		{
			return;
		}
		PhantomBattleCardFighterInfoCtx phantomBattleCardFighterInfoCtx = phantomBattleFighterInfo.PhantomBattleCardFighterInfoCtx;
		if (phantomBattleCardFighterInfoCtx != null)
		{
			int slotIndex = phantomBattleCardFighterInfoCtx.SlotIndex;
			if (SlotCardMap.ContainsKey(slotIndex))
			{
				PhantomCardData cardData2 = SlotCardMap[slotIndex];
				RemoveBattleCardData(cardData2);
				HandCardToFightCard(cardData, phantomBattleFighterInfo);
			}
		}
	}

	public void HandCardToRecycle(int cardId)
	{
		RemoveHandCardByCardId(cardId);
	}

	private void CallHandCardListToFight(PhantomBattleFighterInfo[] cardInfoList)
	{
		foreach (PhantomBattleFighterInfo val in cardInfoList)
		{
			PhantomCardData handCardDataByCardId = GetHandCardDataByCardId(val.UId);
			if (handCardDataByCardId != null)
			{
				HandCardToFightCard(handCardDataByCardId, val);
			}
		}
	}

	public void AddCardListToFight(PhantomBattleFighterInfo[] cardInfoList)
	{
		foreach (PhantomBattleFighterInfo data in cardInfoList)
		{
			PhantomCardData phantomCardData = new PhantomCardData();
			phantomCardData.RefreshFightData(data);
			SetBattleCardData(phantomCardData);
		}
	}

	public void CallCardListToFight(PhantomBattleFighterInfo[] cardInfoList, PhantomBattleSelectedCardFromType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)type == 1)
		{
			AddCardListToFight(cardInfoList);
		}
		else
		{
			CallHandCardListToFight(cardInfoList);
		}
	}

	public void HandleFunctionalAreaCard(PhantomBattleCardSkillResponse response)
	{
		if (HandCardMap.ContainsKey(response.CardUId))
		{
			PhantomCardData phantomCardData = HandCardMap[response.CardUId];
			if (phantomCardData != null)
			{
				RemoveHandCardByCardId(response.CardUId);
				if (phantomCardData.IsField && FieldData != null)
				{
					FieldData.SetCardData(phantomCardData);
				}
			}
		}
		RefreshCardLibraryNum(response.LibraryCount);
	}

	public void RefreshCardLibraryNum(int num)
	{
		CardLibraryNum = num;
		EventSystem.Instance.Emit(EEventName.OwnCardLibraryChange);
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

	public void ClearHandData()
	{
		HandCardMap.Clear();
		HandCardIdList.Clear();
	}

	public void InitTaskData(PhantomBattleGamerFourCTaskInfo data)
	{
		TaskData = new PhantomArenaCardTaskData(isOwn: true);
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
			Log.Instance.Error((ELogModule)272, (ELogAuthor)10, "任务数据为空", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void InitFieldData()
	{
		FieldData = new PhantomArenaFieldData();
	}

	public void RefreshFieldLockData(int remainRound)
	{
		if (FieldData != null)
		{
			FieldData.SetSealRemainRound(remainRound);
		}
	}

	public void InitRecycleData()
	{
		RecycleData = new PhantomArenaRecycleData();
	}

	public void RefreshRecycleLockData(int remainRound, bool fire = true)
	{
		if (RecycleData != null)
		{
			RecycleData.SealRemainRound = remainRound;
			if (fire)
			{
				EventSystem.Instance.Emit(EEventName.OwnSealRecycleChange, remainRound);
			}
		}
	}

	public int GetHandIndexByCardId(int cardId)
	{
		return HandCardIdList.IndexOf(cardId);
	}

	public bool HasFourCostInHand()
	{
		foreach (PhantomCardData value in HandCardMap.Values)
		{
			if (value.IsFourCost)
			{
				return true;
			}
		}
		return false;
	}

	public void SetPrevShowLife(int value)
	{
		PrevShowLifeInternal = value;
	}
}
