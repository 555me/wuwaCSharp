using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckInfo
{
	private int DeckServerId = -1;

	private int DeckConfigId = -1;

	private string DeckName = string.Empty;

	private bool CanUse;

	private int CoreCost;

	private PhantomBattleCardSkillUnlockInfo? FieldCardSkillUnlockInfo;

	private readonly List<DeckCardSlotInfo> CardSlotList = new List<DeckCardSlotInfo>();

	private readonly Dictionary<int, DeckCardSlotInfo> CardSlotMap = new Dictionary<int, DeckCardSlotInfo>();

	private readonly Dictionary<ECardElement, List<DeckCardSlotInfo>> ElementToSlotsMap = new Dictionary<ECardElement, List<DeckCardSlotInfo>>();

	private readonly Dictionary<int, int> CostToCardCountMap = new Dictionary<int, int>();

	private readonly List<DeckCardSlotInfo> NormalCardSlotList = new List<DeckCardSlotInfo>();

	private DeckCardSlotInfo? CoreCardSlot;

	private DeckCardSlotInfo? FieldCardSlot;

	private readonly Dictionary<int, int> CostToMaxCardLimitMap = new Dictionary<int, int>();

	private int CoreCardCount;

	private int FieldCardCount;

	private int ItemCardCount;

	private int NormalCardCount;

	private int TotalCardCount;

	private int NormalCardCountLimit;

	private int CoreCardCountLimit;

	private int FieldCardCountLimit;

	private int ItemCardCountLimit;

	private int ElementCountLimit;

	private bool CoreCardSlotLocked;

	private int FieldCardConditionCurNum;

	private int FieldCardConditionTargetNum;

	public DeckInfo DeepCopy()
	{
		DeckInfo deckInfo = new DeckInfo();
		deckInfo.DeckServerId = DeckServerId;
		deckInfo.DeckConfigId = DeckConfigId;
		deckInfo.DeckName = DeckName;
		deckInfo.CanUse = CanUse;
		deckInfo.FieldCardSkillUnlockInfo = FieldCardSkillUnlockInfo;
		deckInfo.NormalCardCountLimit = NormalCardCountLimit;
		deckInfo.CoreCardCountLimit = CoreCardCountLimit;
		deckInfo.FieldCardCountLimit = FieldCardCountLimit;
		deckInfo.ItemCardCountLimit = ItemCardCountLimit;
		deckInfo.ElementCountLimit = ElementCountLimit;
		deckInfo.CoreCardSlotLocked = CoreCardSlotLocked;
		deckInfo.CoreCost = CoreCost;
		foreach (KeyValuePair<int, int> item in CostToMaxCardLimitMap)
		{
			deckInfo.CostToMaxCardLimitMap[item.Key] = item.Value;
		}
		foreach (DeckCardSlotInfo cardSlot in CardSlotList)
		{
			EAddCardResult eAddCardResult = deckInfo.AddCard(new AddCardContext
			{
				CardId = cardSlot.CardId,
				Cost = cardSlot.Cost,
				Element = cardSlot.Element,
				MaxCount = cardSlot.Count,
				AddCount = cardSlot.Count,
				CardType = cardSlot.CardType
			});
			if (eAddCardResult != EAddCardResult.Success)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Result", eAddCardResult);
				buffer[1] = ("CardId", cardSlot.CardId);
				instance.Error((ELogModule)269, (ELogAuthor)44, "卡组信息深拷贝失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		return deckInfo;
	}

	public EAddCardResult CheckCanAddCard(AddCardContext context)
	{
		int addCount = context.AddCount;
		if (addCount == 0)
		{
			return EAddCardResult.AddCountZero;
		}
		bool flag = context.Cost == CoreCost;
		if (flag && CoreCardSlotLocked)
		{
			return EAddCardResult.CoreSlotLocked;
		}
		if (flag && addCount + CoreCardCount > CoreCardCountLimit)
		{
			return EAddCardResult.TotalCoreCardCountLimit;
		}
		bool flag2 = context.CardType == ECardType.Field;
		if (flag2 && addCount + FieldCardCount > FieldCardCountLimit)
		{
			return EAddCardResult.TotalFieldCardCountLimit;
		}
		if (context.CardType == ECardType.Item && addCount + ItemCardCount > ItemCardCountLimit)
		{
			return EAddCardResult.TotalItemCardCountLimit;
		}
		if (!flag && !flag2 && addCount + NormalCardCount > NormalCardCountLimit)
		{
			return EAddCardResult.TotalNormalCardCountLimit;
		}
		if (!CheckCanAddElement((ECardElement)context.Element))
		{
			return EAddCardResult.ElementLimit;
		}
		CardSlotMap.TryGetValue(context.CardId, out DeckCardSlotInfo value);
		int num = value?.Count ?? 0;
		int maxCount = context.MaxCount;
		if (num + addCount > maxCount)
		{
			if (!flag)
			{
				return EAddCardResult.NormalCardSlotLimit;
			}
			return EAddCardResult.CoreCardSlotLimit;
		}
		int cardMaxLimitByCost = GetCardMaxLimitByCost(context.Cost);
		int cardCountByCost = GetCardCountByCost(context.Cost);
		if (cardMaxLimitByCost > 0 && cardCountByCost + addCount > cardMaxLimitByCost)
		{
			if (context.Cost != 3)
			{
				return EAddCardResult.CardMaxLimitByCost1;
			}
			return EAddCardResult.CardMaxLimitByCost3;
		}
		return EAddCardResult.Success;
	}

	public EAddCardResult AddCard(AddCardContext context)
	{
		EAddCardResult eAddCardResult = CheckCanAddCard(context);
		if (eAddCardResult != EAddCardResult.Success)
		{
			return eAddCardResult;
		}
		int addCount = context.AddCount;
		bool flag = context.Cost == CoreCost;
		bool flag2 = context.CardType == ECardType.Field;
		bool flag3 = context.CardType == ECardType.Item;
		CardSlotMap.TryGetValue(context.CardId, out DeckCardSlotInfo value);
		if (value != null)
		{
			value.Count += addCount;
		}
		else
		{
			int cardId = context.CardId;
			value = new DeckCardSlotInfo
			{
				CardId = cardId,
				Cost = context.Cost,
				Count = addCount,
				Element = context.Element,
				CardType = context.CardType
			};
			CardSlotMap[cardId] = value;
			CardSlotList.Add(value);
			if (flag)
			{
				CoreCardSlot = value;
			}
			else if (flag2)
			{
				FieldCardSlot = value;
			}
			else
			{
				NormalCardSlotList.Add(value);
			}
			if (context.Element != 0)
			{
				if (!ElementToSlotsMap.TryGetValue((ECardElement)context.Element, out List<DeckCardSlotInfo> value2))
				{
					value2 = new List<DeckCardSlotInfo>();
					ElementToSlotsMap[(ECardElement)context.Element] = value2;
				}
				value2.Add(value);
			}
		}
		if (flag)
		{
			CoreCardCount += addCount;
		}
		else if (flag2)
		{
			FieldCardCount += addCount;
		}
		else if (flag3)
		{
			ItemCardCount += addCount;
			NormalCardCount += addCount;
		}
		else
		{
			NormalCardCount += addCount;
		}
		CostToCardCountMap.TryGetValue(context.Cost, out var value3);
		CostToCardCountMap[context.Cost] = value3 + addCount;
		TotalCardCount += addCount;
		return eAddCardResult;
	}

	public bool RemoveCard(RemoveCardContext context)
	{
		int cardId = context.CardId;
		int removeCount = context.RemoveCount;
		CardSlotMap.TryGetValue(cardId, out DeckCardSlotInfo value);
		if (value == null || value.Count < removeCount)
		{
			return false;
		}
		bool flag = value.Cost == CoreCost;
		bool flag2 = value.CardType == ECardType.Field;
		bool flag3 = value.CardType == ECardType.Item;
		value.Count -= removeCount;
		if (value.Count == 0)
		{
			CardSlotMap.Remove(cardId);
			CardSlotList.Remove(value);
			if (flag)
			{
				CoreCardSlot = null;
			}
			else if (flag2)
			{
				FieldCardSlot = null;
			}
			else
			{
				NormalCardSlotList.Remove(value);
			}
			ECardElement element = (ECardElement)value.Element;
			if (ElementToSlotsMap.TryGetValue(element, out List<DeckCardSlotInfo> value2))
			{
				value2.Remove(value);
				if (value2.Count == 0)
				{
					ElementToSlotsMap.Remove(element);
				}
			}
		}
		if (flag)
		{
			CoreCardCount -= removeCount;
		}
		else if (flag2)
		{
			FieldCardCount -= removeCount;
		}
		else if (flag3)
		{
			ItemCardCount -= removeCount;
			NormalCardCount -= removeCount;
		}
		else
		{
			NormalCardCount -= removeCount;
		}
		CostToCardCountMap.TryGetValue(value.Cost, out var value3);
		CostToCardCountMap[value.Cost] = value3 - removeCount;
		TotalCardCount -= removeCount;
		return true;
	}

	public bool RemoveAllCard()
	{
		if (TotalCardCount == 0)
		{
			return false;
		}
		CardSlotMap.Clear();
		CardSlotList.Clear();
		ElementToSlotsMap.Clear();
		NormalCardSlotList.Clear();
		CoreCardSlot = null;
		FieldCardSlot = null;
		CoreCardCount = 0;
		FieldCardCount = 0;
		ItemCardCount = 0;
		NormalCardCount = 0;
		TotalCardCount = 0;
		CostToCardCountMap.Clear();
		return true;
	}

	public bool RemoveCardByElements(HashSet<ECardElement> elements)
	{
		List<RemoveCardContext> list = new List<RemoveCardContext>();
		foreach (DeckCardSlotInfo cardSlot in CardSlotList)
		{
			if (elements.Contains((ECardElement)cardSlot.Element))
			{
				RemoveCardContext item = new RemoveCardContext
				{
					CardId = cardSlot.CardId,
					RemoveCount = cardSlot.Count
				};
				list.Add(item);
			}
		}
		bool flag = list.Count > 0;
		foreach (RemoveCardContext item2 in list)
		{
			flag = flag && RemoveCard(item2);
		}
		return flag;
	}

	public int GetCardCount(int cardId)
	{
		CardSlotMap.TryGetValue(cardId, out DeckCardSlotInfo value);
		return value?.Count ?? 0;
	}

	public DeckCardSlotInfo? GetCoreCardSlot()
	{
		return CoreCardSlot;
	}

	public DeckCardSlotInfo? GetFieldCardSlot()
	{
		return FieldCardSlot;
	}

	public IReadOnlyList<DeckCardSlotInfo> GetNormalCardSlotList()
	{
		return NormalCardSlotList;
	}

	public void SetName(string newName)
	{
		DeckName = newName;
	}

	public string GetName()
	{
		return DeckName;
	}

	public int GetTotalCardCountLimit()
	{
		return NormalCardCountLimit + CoreCardCountLimit + FieldCardCountLimit;
	}

	public void SetNormalCardCountLimit(int newLimit)
	{
		if (newLimit >= NormalCardCount)
		{
			NormalCardCountLimit = newLimit;
		}
	}

	public int GetNormalCardCountLimit()
	{
		return NormalCardCountLimit;
	}

	public void SetCoreCardCountLimit(int newLimit)
	{
		if (newLimit >= CoreCardCount)
		{
			CoreCardCountLimit = newLimit;
		}
	}

	public int GetCoreCardCountLimit()
	{
		return CoreCardCountLimit;
	}

	public void SetFieldCardCountLimit(int newLimit)
	{
		if (newLimit >= FieldCardCount)
		{
			FieldCardCountLimit = newLimit;
		}
	}

	public int GetFieldCardCountLimit()
	{
		return FieldCardCountLimit;
	}

	public void SetItemCardCountLimit(int newLimit)
	{
		if (newLimit >= ItemCardCount)
		{
			ItemCardCountLimit = newLimit;
		}
	}

	public int GetItemCardCountLimit()
	{
		return ItemCardCountLimit;
	}

	public void SetElementCountLimit(int newLimit)
	{
		if (newLimit >= ElementCountLimit)
		{
			ElementCountLimit = newLimit;
		}
	}

	public int GetElementCountLimit()
	{
		return ElementCountLimit;
	}

	public void SetIsCoreCardSlotLocked(bool isLocked)
	{
		CoreCardSlotLocked = isLocked;
	}

	public bool IsCoreCardSlotLocked()
	{
		return CoreCardSlotLocked;
	}

	public void SetCostToMaxCardLimitMap(Dictionary<int, int> costToMaxCardLimitMap)
	{
		foreach (KeyValuePair<int, int> item in costToMaxCardLimitMap)
		{
			CostToMaxCardLimitMap[item.Key] = item.Value;
		}
	}

	public Dictionary<int, int> GetCostToMaxCardLimitMap()
	{
		return CostToMaxCardLimitMap;
	}

	public int GetCardMaxLimitByCost(int cost)
	{
		CostToMaxCardLimitMap.TryGetValue(cost, out var value);
		return value;
	}

	public List<DeckCardSlotInfo> GetCardSlotList()
	{
		return CardSlotList;
	}

	public int GetTotalCardCount()
	{
		return TotalCardCount;
	}

	public int GetCoreCardCount()
	{
		return CoreCardCount;
	}

	public int GetFieldCardCount()
	{
		return FieldCardCount;
	}

	public int GetNormalCardCount()
	{
		return NormalCardCount;
	}

	public List<ECardElement> GetElementList()
	{
		List<ECardElement> list = new List<ECardElement>();
		foreach (KeyValuePair<ECardElement, List<DeckCardSlotInfo>> item in ElementToSlotsMap)
		{
			if (item.Value.Count > 0)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public HashSet<ECardElement> GetElementSetWithPhysical()
	{
		HashSet<ECardElement> hashSet = new HashSet<ECardElement>();
		foreach (DeckCardSlotInfo cardSlot in CardSlotList)
		{
			hashSet.Add((ECardElement)cardSlot.Element);
		}
		return hashSet;
	}

	public List<ECardElement> GetCoreElementList()
	{
		List<ECardElement> list = new List<ECardElement>();
		if (CoreCardSlot != null && CoreCardSlot.Element != 0)
		{
			list.Add((ECardElement)CoreCardSlot.Element);
		}
		return list;
	}

	public bool CanDeckBeUsed()
	{
		if (IsDeckFull())
		{
			return CanUse;
		}
		return false;
	}

	public bool IsDeckFull()
	{
		if (!CoreCardSlotLocked || NormalCardCount != NormalCardCountLimit)
		{
			if (!CoreCardSlotLocked)
			{
				return TotalCardCount == GetTotalCardCountLimit();
			}
			return false;
		}
		return true;
	}

	public string GetDeckName()
	{
		return DeckName;
	}

	public void SetDeckName(string newName)
	{
		DeckName = newName;
	}

	public bool GetCanUse()
	{
		return CanUse;
	}

	public void SetCanUse(bool canUse)
	{
		CanUse = canUse;
	}

	public int GetCoreCost()
	{
		return CoreCost;
	}

	public void SetCoreCost(int coreCost)
	{
		CoreCost = coreCost;
	}

	public void SetDeckServerId(int newDeckServerId)
	{
		DeckServerId = newDeckServerId;
	}

	public int GetDeckServerId()
	{
		return DeckServerId;
	}

	public void SetDeckConfigId(int newDeckConfigId)
	{
		DeckConfigId = newDeckConfigId;
	}

	public int GetDeckConfigId()
	{
		return DeckConfigId;
	}

	public void SetFieldCardSkillUnlockInfo(PhantomBattleCardSkillUnlockInfo info)
	{
		FieldCardSkillUnlockInfo = info;
	}

	public PhantomBattleCardSkillUnlockInfo? GetFieldCardSkillUnlockInfo()
	{
		return FieldCardSkillUnlockInfo;
	}

	public List<int> CoverToCardIdList()
	{
		List<int> list = new List<int>();
		foreach (DeckCardSlotInfo cardSlot in CardSlotList)
		{
			for (int i = 0; i < cardSlot.Count; i++)
			{
				list.Add(cardSlot.CardId);
			}
		}
		return list;
	}

	public int GetDeckFaceCardId()
	{
		if (CoreCardSlot != null)
		{
			return CoreCardSlot.CardId;
		}
		if (NormalCardSlotList.Count > 0)
		{
			List<DeckCardSlotInfo> list = new List<DeckCardSlotInfo>(NormalCardSlotList);
			list.Sort((DeckCardSlotInfo a, DeckCardSlotInfo b) => PhantomArenaDefine.deckCardSlotDefaultSortFunc(a, b));
			return list[0].CardId;
		}
		return 0;
	}

	public DeckRecordInfo Record()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (DeckCardSlotInfo cardSlot in CardSlotList)
		{
			dictionary[cardSlot.CardId] = cardSlot.Count;
		}
		return new DeckRecordInfo
		{
			CardMap = dictionary
		};
	}

	public bool CheckDeckDifferent(DeckRecordInfo deckInfo)
	{
		if (CardSlotList.Count != deckInfo.CardMap.Count)
		{
			return true;
		}
		foreach (DeckCardSlotInfo cardSlot in CardSlotList)
		{
			deckInfo.CardMap.TryGetValue(cardSlot.CardId, out var value);
			if (value != cardSlot.Count)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCanAddElement(ECardElement element)
	{
		if (element == ECardElement.Physical)
		{
			return true;
		}
		if (ElementToSlotsMap.ContainsKey(element))
		{
			return true;
		}
		if (ElementToSlotsMap.Count < ElementCountLimit)
		{
			return true;
		}
		return false;
	}

	public bool IsElementFull()
	{
		return ElementToSlotsMap.Count >= ElementCountLimit;
	}

	public int GetCardCountByCost(int cost)
	{
		CostToCardCountMap.TryGetValue(cost, out var value);
		return value;
	}

	public List<int> GetCardIdList()
	{
		List<int> list = new List<int>();
		foreach (DeckCardSlotInfo value in CardSlotMap.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				list.Add(value.CardId);
			}
		}
		return list;
	}

	public void SetFieldCardConditionProgress(int curNum, int targetNum)
	{
		FieldCardConditionCurNum = curNum;
		FieldCardConditionTargetNum = targetNum;
	}

	public int GetFieldCardConditionCurNum()
	{
		return FieldCardConditionCurNum;
	}

	public int GetFieldCardConditionTargetNum()
	{
		return FieldCardConditionTargetNum;
	}
}
