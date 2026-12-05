using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeActivityData : ActivityBaseData
{
	private readonly HashSet<int> UnlockRoleTypeSetInternal = new HashSet<int>();

	private readonly HashSet<int> UnlockBlessRoleIdSetInternal = new HashSet<int>();

	private readonly HashSet<int> UnlockLootIdSetInternal = new HashSet<int>();

	private int EquippedLootIdInternal;

	private readonly HashSet<int> UnlockBlessIdSetInternal = new HashSet<int>();

	private readonly HashSet<int> UnlockItemIdSetInternal = new HashSet<int>();

	private RoverRogueHistoryInsInfo? HistoryInsInfoInternal;

	private RoverlikeTalentTreeData? TalentTreeDataInternal;

	private RoverlikeLevelSelectData? LevelSelectDataInternal;

	private bool HasNewLevelUnlockRedDotInternal;

	private bool HasNewBlessUnlockRedDotInternal;

	private readonly HashSet<int> NewUnlockedBlessIdSetInternal = new HashSet<int>();

	private bool HasNewLootUnlockRedDotInternal;

	private readonly HashSet<int> NewUnlockedLootIdSetInternal = new HashSet<int>();

	private RoverlikeQuestData? QuestDataInternal;

	public RoverRogueHistoryInsInfo? HistoryInsInfo => HistoryInsInfoInternal;

	public RoverlikeTalentTreeData TalentTreeData => TalentTreeDataInternal;

	public RoverlikeLevelSelectData LevelSelectData => LevelSelectDataInternal;

	public RoverlikeQuestData QuestData => QuestDataInternal ?? (QuestDataInternal = new RoverlikeQuestData());

	protected override void PhraseEx(ActivityData data)
	{
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		RoverRogueActivityData roverRogueActivityData = data.RoverRogueActivityData;
		if (roverRogueActivityData == null)
		{
			return;
		}
		HistoryInsInfoInternal = roverRogueActivityData.HistoryInsInfo;
		UnlockRoleTypeSetInternal.Clear();
		if (roverRogueActivityData.UnlockRoleType != null)
		{
			foreach (int item in roverRogueActivityData.UnlockRoleType)
			{
				UnlockRoleTypeSetInternal.Add(item);
			}
		}
		UnlockLootIdSetInternal.Clear();
		if (roverRogueActivityData.UnlockLootIdList != null)
		{
			foreach (int unlockLootId in roverRogueActivityData.UnlockLootIdList)
			{
				UnlockLootIdSetInternal.Add(unlockLootId);
			}
		}
		UnlockBlessRoleIdSetInternal.Clear();
		if (roverRogueActivityData.UnlockBlessRoleIdList != null)
		{
			foreach (int unlockBlessRoleId in roverRogueActivityData.UnlockBlessRoleIdList)
			{
				UnlockBlessRoleIdSetInternal.Add(unlockBlessRoleId);
			}
		}
		SetEquippedLoot(roverRogueActivityData.EquippedLoot);
		UnlockBlessIdSetInternal.Clear();
		if (roverRogueActivityData.UnlockBlessIdList != null)
		{
			foreach (int unlockBlessId in roverRogueActivityData.UnlockBlessIdList)
			{
				UnlockBlessIdSetInternal.Add(unlockBlessId);
			}
		}
		UnlockItemIdSetInternal.Clear();
		if (roverRogueActivityData.UnlockItemIdList != null)
		{
			foreach (int unlockItemId in roverRogueActivityData.UnlockItemIdList)
			{
				UnlockItemIdSetInternal.Add(unlockItemId);
			}
		}
		RoverRogueActivity value = GetParamConfig().Value;
		if (TalentTreeDataInternal == null)
		{
			TalentTreeDataInternal = new RoverlikeTalentTreeData();
		}
		TalentTreeDataInternal.PhraseEx(Id, value.TalentPointItemId, roverRogueActivityData);
		if (LevelSelectDataInternal == null)
		{
			LevelSelectDataInternal = new RoverlikeLevelSelectData();
		}
		LevelSelectDataInternal.PhraseEx(Id, roverRogueActivityData);
		SyncLevelSelectLootFromEquipped();
		if (QuestDataInternal == null)
		{
			QuestDataInternal = new RoverlikeQuestData();
		}
		QuestDataInternal.PhraseEx(Id, roverRogueActivityData);
		if (value.TalentPointItemId > 0)
		{
			RoverlikeModel.Instance?.UpdateCurrencyByItemId(value.TalentPointItemId, roverRogueActivityData.TalentItem);
		}
		if (value.TokenItemId > 0)
		{
			RoverlikeModel.Instance?.UpdateCurrencyByItemId(value.TokenItemId, roverRogueActivityData.TokenItem);
		}
		RefreshNewLevelUnlockRedDot();
		RefreshNewBlessUnlockRedDot();
		RefreshNewLootUnlockRedDot();
	}

	private void SyncLevelSelectLootFromEquipped()
	{
		RoverlikeLevelSelectData levelSelectDataInternal = LevelSelectDataInternal;
		if (levelSelectDataInternal != null)
		{
			levelSelectDataInternal.SelectedLootId = EquippedLootIdInternal;
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		if (QuestData.IsAllTaken())
		{
			return IsAllShopGoodsBought();
		}
		return false;
	}

	public bool IsAllShopGoodsBought()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Nullable paramConfig = GetParamConfig();
		if (!paramConfig.HasValue)
		{
			return false;
		}
		RoverRogueActivity value = paramConfig.Value;
		int shopId = value.ShopId;
		value = paramConfig.Value;
		int tokenItemId = value.TokenItemId;
		if (shopId <= 0 || tokenItemId <= 0)
		{
			return false;
		}
		PayShopModel instance = PayShopModel.Instance;
		if (instance == null)
		{
			return false;
		}
		bool result = false;
		foreach (PayShopGoods item in instance.GetPayShopGoodsByTabType((PayShopDefine.EPayShopTabType)shopId))
		{
			PayShopGoodsData goodsData = item.GetGoodsData();
			if (goodsData != null && goodsData.Price.Id == tokenItemId && goodsData.BuyLimit > 0)
			{
				result = true;
				if (!item.IsSoldOut())
				{
					return false;
				}
			}
		}
		return result;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!QuestData.HasRedDot() && !HasShopRedDot())
		{
			return HasNewLevelUnlockRedDot();
		}
		return true;
	}

	public bool HasShopRedDot()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Nullable paramConfig = GetParamConfig();
		if (!paramConfig.HasValue)
		{
			return false;
		}
		RoverRogueActivity value = paramConfig.Value;
		int shopId = value.ShopId;
		value = paramConfig.Value;
		int tokenItemId = value.TokenItemId;
		if (shopId <= 0 || tokenItemId <= 0)
		{
			return false;
		}
		PayShopModel instance = PayShopModel.Instance;
		if (instance == null)
		{
			return false;
		}
		value = paramConfig.Value;
		int shopRedDotPrice = value.ShopRedDotPrice;
		foreach (PayShopGoods item in instance.GetPayShopGoodsByTabType((PayShopDefine.EPayShopTabType)shopId))
		{
			PayShopGoodsData goodsData = item.GetGoodsData();
			if (goodsData != null && goodsData.Price.Id == tokenItemId && !item.IsSoldOut() && !item.IsLocked() && item.IfCanBuy() && goodsData.GetNowPrice() > shopRedDotPrice && item.GetPriceData().Enough)
			{
				return true;
			}
		}
		return false;
	}

	public Nullable GetParamConfig()
	{
		return RoverlikeConfig.Instance.GetActivityParamConfig(Id);
	}

	public bool IsRoleTypeUnlocked(int roleTypeId)
	{
		return UnlockRoleTypeSetInternal.Contains(roleTypeId);
	}

	public void AddUnlockRoleType(int roleTypeId)
	{
		UnlockRoleTypeSetInternal.Add(roleTypeId);
	}

	public bool IsBlessRoleUnlocked(int blessRoleId)
	{
		return UnlockBlessRoleIdSetInternal.Contains(blessRoleId);
	}

	public void AddUnlockBlessRole(int blessRoleId)
	{
		UnlockBlessRoleIdSetInternal.Add(blessRoleId);
	}

	public bool IsLootUnlocked(int lootId)
	{
		return UnlockLootIdSetInternal.Contains(lootId);
	}

	public void AddUnlockLoot(int lootId)
	{
		UnlockLootIdSetInternal.Add(lootId);
	}

	public bool IsLootFeatureUnlocked()
	{
		return EquippedLootIdInternal > 0;
	}

	public int GetEquippedLootId()
	{
		return EquippedLootIdInternal;
	}

	public void SetEquippedLoot(int lootId)
	{
		int num = ((lootId > 0) ? lootId : 0);
		bool flag = EquippedLootIdInternal != num;
		EquippedLootIdInternal = num;
		SyncLevelSelectLootFromEquipped();
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.RoverlikeEquippedLootChange, num);
		}
	}

	public bool IsBlessUnlocked(int blessId)
	{
		return UnlockBlessIdSetInternal.Contains(blessId);
	}

	public bool IsItemUnlocked(int itemId)
	{
		return UnlockItemIdSetInternal.Contains(itemId);
	}

	public (int Unlocked, int Total) GetItemUnlockProgress()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (RoverRogueItem itemConfig in RoverlikeConfig.Instance.GetItemConfigList())
		{
			RoverRogueItem current = itemConfig;
			if (current.Classify == 2)
			{
				num++;
				if (UnlockItemIdSetInternal.Contains(current.Id))
				{
					num2++;
				}
			}
		}
		return (Unlocked: num2, Total: num);
	}

	public bool HasSaveProgress()
	{
		RoverRogueHistoryInsInfo? historyInsInfoInternal = HistoryInsInfoInternal;
		return ((historyInsInfoInternal != null && historyInsInfoInternal.CurInsId != 0) ? 1 : 0) > (false ? 1 : 0);
	}

	public bool HasNewLevelUnlockRedDot()
	{
		return HasNewLevelUnlockRedDotInternal;
	}

	public void RefreshNewLevelUnlockRedDot()
	{
		RoverlikeLevelSelectData levelSelectDataInternal = LevelSelectDataInternal;
		if (levelSelectDataInternal == null)
		{
			return;
		}
		List<int> unlockedInsIdList = levelSelectDataInternal.GetUnlockedInsIdList();
		HashSet<int> seenUnlockedInsIds = GetSeenUnlockedInsIds();
		if (seenUnlockedInsIds == null)
		{
			SaveSeenUnlockedInsIds(new HashSet<int>(unlockedInsIdList));
			SetNewLevelUnlockRedDot(value: false);
			return;
		}
		bool newLevelUnlockRedDot = false;
		foreach (int item in unlockedInsIdList)
		{
			if (!seenUnlockedInsIds.Contains(item))
			{
				newLevelUnlockRedDot = true;
				break;
			}
		}
		SetNewLevelUnlockRedDot(newLevelUnlockRedDot);
	}

	public void MarkLevelUnlockRedDotRead()
	{
		RoverlikeLevelSelectData levelSelectDataInternal = LevelSelectDataInternal;
		if (levelSelectDataInternal != null)
		{
			SaveSeenUnlockedInsIds(new HashSet<int>(levelSelectDataInternal.GetUnlockedInsIdList()));
			SetNewLevelUnlockRedDot(value: false);
		}
	}

	private void SetNewLevelUnlockRedDot(bool value)
	{
		if (HasNewLevelUnlockRedDotInternal != value)
		{
			HasNewLevelUnlockRedDotInternal = value;
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	private HashSet<int>? GetSeenUnlockedInsIds()
	{
		return LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RoverRogueSeenUnlockedInsIds);
	}

	private void SaveSeenUnlockedInsIds(HashSet<int> ids)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoverRogueSeenUnlockedInsIds, ids);
	}

	public bool HasNewBlessUnlockRedDot()
	{
		return HasNewBlessUnlockRedDotInternal;
	}

	public IReadOnlySet<int> GetNewUnlockedBlessIds()
	{
		return NewUnlockedBlessIdSetInternal;
	}

	public bool IsBlessNewUnlocked(int blessId)
	{
		return NewUnlockedBlessIdSetInternal.Contains(blessId);
	}

	public void RefreshNewBlessUnlockRedDot()
	{
		List<int> list = new List<int>(UnlockBlessIdSetInternal);
		HashSet<int> seenUnlockedBlessIds = GetSeenUnlockedBlessIds();
		if (seenUnlockedBlessIds == null)
		{
			SaveSeenUnlockedBlessIds(new HashSet<int>(list));
			NewUnlockedBlessIdSetInternal.Clear();
			SetNewBlessUnlockRedDot(value: false);
			return;
		}
		NewUnlockedBlessIdSetInternal.Clear();
		foreach (int item in list)
		{
			if (!seenUnlockedBlessIds.Contains(item))
			{
				NewUnlockedBlessIdSetInternal.Add(item);
			}
		}
		SetNewBlessUnlockRedDot(NewUnlockedBlessIdSetInternal.Count > 0);
	}

	public void MarkBlessUnlockRedDotRead()
	{
		SaveSeenUnlockedBlessIds(new HashSet<int>(UnlockBlessIdSetInternal));
		SetNewBlessUnlockRedDot(value: false);
	}

	public void ClearNewUnlockedBlessIds()
	{
		NewUnlockedBlessIdSetInternal.Clear();
	}

	public void MarkBlessNewUnlockedRead(int blessId)
	{
		NewUnlockedBlessIdSetInternal.Remove(blessId);
	}

	private void SetNewBlessUnlockRedDot(bool value)
	{
		if (HasNewBlessUnlockRedDotInternal != value)
		{
			HasNewBlessUnlockRedDotInternal = value;
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	private HashSet<int>? GetSeenUnlockedBlessIds()
	{
		return LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RoverRogueSeenUnlockedBlessIds);
	}

	private void SaveSeenUnlockedBlessIds(HashSet<int> ids)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoverRogueSeenUnlockedBlessIds, ids);
	}

	public bool HasNewLootUnlockRedDot()
	{
		if (IsLootFeatureUnlocked())
		{
			return HasNewLootUnlockRedDotInternal;
		}
		return false;
	}

	public IReadOnlySet<int> GetNewUnlockedLootIds()
	{
		return NewUnlockedLootIdSetInternal;
	}

	public bool IsLootNewUnlocked(int lootId)
	{
		return NewUnlockedLootIdSetInternal.Contains(lootId);
	}

	public void RefreshNewLootUnlockRedDot()
	{
		List<int> list = new List<int>(UnlockLootIdSetInternal);
		HashSet<int> seenUnlockedLootIds = GetSeenUnlockedLootIds();
		if (seenUnlockedLootIds == null)
		{
			SaveSeenUnlockedLootIds(new HashSet<int>(list));
			NewUnlockedLootIdSetInternal.Clear();
			SetNewLootUnlockRedDot(value: false);
			return;
		}
		NewUnlockedLootIdSetInternal.Clear();
		foreach (int item in list)
		{
			if (!seenUnlockedLootIds.Contains(item))
			{
				NewUnlockedLootIdSetInternal.Add(item);
			}
		}
		SetNewLootUnlockRedDot(NewUnlockedLootIdSetInternal.Count > 0);
	}

	public void MarkLootUnlockRedDotRead()
	{
		SaveSeenUnlockedLootIds(new HashSet<int>(UnlockLootIdSetInternal));
		SetNewLootUnlockRedDot(value: false);
	}

	public void ClearNewUnlockedLootIds()
	{
		NewUnlockedLootIdSetInternal.Clear();
	}

	public void MarkLootNewUnlockedRead(int lootId)
	{
		NewUnlockedLootIdSetInternal.Remove(lootId);
	}

	private void SetNewLootUnlockRedDot(bool value)
	{
		if (HasNewLootUnlockRedDotInternal != value)
		{
			HasNewLootUnlockRedDotInternal = value;
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	private HashSet<int>? GetSeenUnlockedLootIds()
	{
		return LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RoverRogueSeenUnlockedLootIds);
	}

	private void SaveSeenUnlockedLootIds(HashSet<int> ids)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoverRogueSeenUnlockedLootIds, ids);
	}

	public (int Finished, int Total) GetQuestProgress()
	{
		RoverlikeQuestData questData = QuestData;
		return (Finished: questData.GetTakenCount(), Total: questData.GetTotalCount());
	}

	public (int Spent, int Total) GetShopProgress()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Nullable paramConfig = GetParamConfig();
		if (!paramConfig.HasValue)
		{
			return (Spent: 0, Total: 0);
		}
		RoverRogueActivity value = paramConfig.Value;
		int shopId = value.ShopId;
		value = paramConfig.Value;
		int tokenItemId = value.TokenItemId;
		if (shopId <= 0 || tokenItemId <= 0)
		{
			return (Spent: 0, Total: 0);
		}
		PayShopModel instance = PayShopModel.Instance;
		if (instance == null)
		{
			return (Spent: 0, Total: 0);
		}
		int num = 0;
		int num2 = 0;
		foreach (PayShopGoods item in instance.GetPayShopGoodsByTabType((PayShopDefine.EPayShopTabType)shopId))
		{
			PayShopGoodsData goodsData = item.GetGoodsData();
			if (goodsData != null && goodsData.Price.Id == tokenItemId)
			{
				int buyLimit = goodsData.BuyLimit;
				if (buyLimit > 0)
				{
					int nowPrice = goodsData.GetNowPrice();
					num += nowPrice * goodsData.BoughtCount;
					num2 += nowPrice * buyLimit;
				}
			}
		}
		return (Spent: num, Total: num2);
	}
}
