using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Datas;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM;
using Cysharp.Threading.Tasks;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class ActivityDangoBrawlData : ActivityBaseData
{
	private enum EDangoBrawlStorageKey
	{
		FirstOpenPage,
		NewLevelRead,
		NewRoleRead,
		NewItemRead,
		UnlockReadInitialized,
		FirstOpenShop
	}

	private DangoBrawlOutGameData? OutGameData;

	private const int CacheUnread = 0;

	private const int CacheRead = 1;

	private const int UnlockCacheIdMod = 10000;

	private const int UnlockCacheIdMulti = 10;

	private readonly HashSet<int> NewItemUnlockAnimCache = new HashSet<int>();

	public DangoBrawlInstBaseNotify? InstBase;

	private readonly Dictionary<int, int> SettleRewardedItems = new Dictionary<int, int>();

	private readonly Dictionary<int, int> RoundGiveCoinDelta = new Dictionary<int, int>();

	private DangoBrawlBackPackServerData BackPackServerData = new DangoBrawlBackPackServerData();

	private DangoBrawlBenchServerData BenchServerData = new DangoBrawlBenchServerData();

	public DangoBrawlShopServerData ShopServerData = new DangoBrawlShopServerData();

	public DangoBrawlBackPackServerData OpponentBackPackServerData = new DangoBrawlBackPackServerData();

	public DangoBrawlFightersServerData FightersServerData = new DangoBrawlFightersServerData();

	public DangoBrawlEventSelectServerData EventSelectServerData = new DangoBrawlEventSelectServerData();

	public DangoBrawlBackpackData? BagpackData;

	public DangoBrawlBenchData? BenchData;

	public DangoBrawlBackpackViewData? BackpackViewData;

	public int ShopCoin
	{
		get
		{
			DangoBrawlInstBaseNotify? instBase = InstBase;
			if (instBase == null)
			{
				return 0;
			}
			return instBase.Coin;
		}
	}

	public int ShopRefreshCost
	{
		get
		{
			DangoBrawlShopInfo? myShopInfo = ShopServerData.MyShopInfo;
			if (myShopInfo == null)
			{
				return 0;
			}
			return myShopInfo.NextRefreshCost;
		}
	}

	public RepeatedField<DangoBrawlShopSlotInfo> ShopSlots
	{
		get
		{
			DangoBrawlShopInfo? myShopInfo = ShopServerData.MyShopInfo;
			return ((myShopInfo != null) ? myShopInfo.Slots : null) ?? new RepeatedField<DangoBrawlShopSlotInfo>();
		}
	}

	public int MyFighterMaxHp => FightersServerData.GetSelfFighter()?.MaxHp ?? 0;

	protected override void OnInit(ActivityData data)
	{
		OutGameData = new DangoBrawlOutGameData();
	}

	protected override void PhraseEx(ActivityData data)
	{
		DangoBrawlActivityInfo dangoBrawlActivityInfo = data.DangoBrawlActivityInfo;
		if (dangoBrawlActivityInfo != null)
		{
			OutGameData?.PhraseEx(Id, dangoBrawlActivityInfo);
			EnsureUnlockReadInitialized();
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		if (OutGameData == null)
		{
			return false;
		}
		if (OutGameData.IsAllLimitRewardClaimed())
		{
			return OutGameData.IsAllShopGoodsSoldOut();
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		return CheckAllFunctionRedDot();
	}

	public bool CheckAllFunctionRedDot()
	{
		if (!IsUnLock())
		{
			return false;
		}
		if (!HasFirstOpenPageRedDot() && !HasNewLevelRedDot() && !HasShopRedDot())
		{
			return HasLimitRewardRedDot();
		}
		return true;
	}

	public DangoBrawlOutGameData? GetOutGameData()
	{
		return OutGameData;
	}

	private int ToUnlockCacheId(int entityId)
	{
		if (entityId < 10000)
		{
			return entityId * 10;
		}
		return entityId % 10000;
	}

	private bool IsUnlockUnread(EDangoBrawlStorageKey key, int entityId)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, (int)key, 0, ToUnlockCacheId(entityId)) == 0;
	}

	private void SaveUnlockRead(EDangoBrawlStorageKey key, int entityId)
	{
		ActivityModel.Instance.SaveActivityData(Id, (int)key, 0, ToUnlockCacheId(entityId), 1);
	}

	private void SaveUnlockUnread(EDangoBrawlStorageKey key, int entityId)
	{
		ActivityModel.Instance.SaveActivityData(Id, (int)key, 0, ToUnlockCacheId(entityId), 0);
	}

	private bool IsUnlockReadInitialized()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 4, 0, 0) == 1;
	}

	public void EnsureUnlockReadInitialized()
	{
		if (OutGameData == null || IsUnlockReadInitialized())
		{
			return;
		}
		foreach (DangoBrawlLevelData allLevelData in OutGameData.GetAllLevelDataList())
		{
			if (!allLevelData.IsLocked && !allLevelData.IsPassed)
			{
				SaveUnlockRead(EDangoBrawlStorageKey.NewLevelRead, allLevelData.Id);
			}
		}
		foreach (int unlockedRoleId in OutGameData.GetUnlockedRoleIds())
		{
			SaveUnlockRead(EDangoBrawlStorageKey.NewRoleRead, unlockedRoleId);
		}
		foreach (int unlockedItemId in OutGameData.GetUnlockedItemIds())
		{
			SaveUnlockRead(EDangoBrawlStorageKey.NewItemRead, unlockedItemId);
		}
		ActivityModel.Instance.SaveActivityData(Id, 4, 0, 0, 1);
	}

	public void OnNewRolesUnlocked(IReadOnlyList<int> newRoleIds)
	{
		EnsureUnlockReadInitialized();
		foreach (int newRoleId in newRoleIds)
		{
			SaveUnlockUnread(EDangoBrawlStorageKey.NewRoleRead, newRoleId);
		}
	}

	public void OnNewItemsUnlocked(IReadOnlyList<int> newItemIds)
	{
		EnsureUnlockReadInitialized();
		foreach (int newItemId in newItemIds)
		{
			SaveUnlockUnread(EDangoBrawlStorageKey.NewItemRead, newItemId);
		}
	}

	public void OnNewLevelsUnlocked(IReadOnlyList<int> newLevelIds)
	{
		EnsureUnlockReadInitialized();
		foreach (int newLevelId in newLevelIds)
		{
			SaveUnlockUnread(EDangoBrawlStorageKey.NewLevelRead, newLevelId);
		}
	}

	public bool HasFirstOpenPageRedDot()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 0, 0, 0) == 0;
	}

	public void SetFirstOpenPageRedDot(bool hasRedDot)
	{
		ActivityModel.Instance.SaveActivityData(Id, 0, 0, 0, (!hasRedDot) ? 1 : 0);
		if (!hasRedDot)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public bool HasNewLevelRedDot(bool? isNormalMode = null)
	{
		if (OutGameData == null)
		{
			return false;
		}
		foreach (DangoBrawlLevelData item in isNormalMode.HasValue ? OutGameData.GetLevelDataList(isNormalMode.Value) : OutGameData.GetAllLevelDataList())
		{
			if (!item.IsLocked && !item.IsPassed && IsUnlockUnread(EDangoBrawlStorageKey.NewLevelRead, item.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasNewLevelRedDot(int levelId)
	{
		DangoBrawlLevelData dangoBrawlLevelData = OutGameData?.GetLevelData(levelId);
		if (dangoBrawlLevelData == null || dangoBrawlLevelData.IsLocked || dangoBrawlLevelData.IsPassed)
		{
			return false;
		}
		return IsUnlockUnread(EDangoBrawlStorageKey.NewLevelRead, levelId);
	}

	public void MarkNewLevelRead(int? levelId = null, bool? isNormalMode = null)
	{
		if (OutGameData == null)
		{
			return;
		}
		if (levelId.HasValue)
		{
			SaveUnlockRead(EDangoBrawlStorageKey.NewLevelRead, levelId.Value);
		}
		else
		{
			foreach (DangoBrawlLevelData item in isNormalMode.HasValue ? OutGameData.GetLevelDataList(isNormalMode.Value) : OutGameData.GetAllLevelDataList())
			{
				if (!item.IsLocked && !item.IsPassed)
				{
					SaveUnlockRead(EDangoBrawlStorageKey.NewLevelRead, item.Id);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasNewRoleRedDot()
	{
		if (OutGameData == null)
		{
			return false;
		}
		foreach (int unlockedRoleId in OutGameData.GetUnlockedRoleIds())
		{
			if (IsUnlockUnread(EDangoBrawlStorageKey.NewRoleRead, unlockedRoleId))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasNewRoleRedDot(int roleId)
	{
		if (OutGameData == null || !OutGameData.IsRoleUnlocked(roleId))
		{
			return false;
		}
		return IsUnlockUnread(EDangoBrawlStorageKey.NewRoleRead, roleId);
	}

	public void MarkNewRoleRead(int? roleId = null)
	{
		if (OutGameData == null)
		{
			return;
		}
		if (roleId.HasValue)
		{
			SaveUnlockRead(EDangoBrawlStorageKey.NewRoleRead, roleId.Value);
			int oppositePlayerRoleId = OutGameData.GetOppositePlayerRoleId(roleId.Value);
			if (oppositePlayerRoleId > 0)
			{
				SaveUnlockRead(EDangoBrawlStorageKey.NewRoleRead, oppositePlayerRoleId);
			}
		}
		else
		{
			foreach (int unlockedRoleId in OutGameData.GetUnlockedRoleIds())
			{
				SaveUnlockRead(EDangoBrawlStorageKey.NewRoleRead, unlockedRoleId);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasNewItemRedDot(int? itemType = null)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (OutGameData == null)
		{
			return false;
		}
		bool flag = ((!itemType.HasValue || itemType.GetValueOrDefault() == 0) ? true : false);
		int? num = (flag ? ((int?)null) : itemType);
		foreach (int unlockedItemId in OutGameData.GetUnlockedItemIds())
		{
			if (!IsUnlockUnread(EDangoBrawlStorageKey.NewItemRead, unlockedItemId))
			{
				continue;
			}
			if (!num.HasValue)
			{
				flag = true;
			}
			else
			{
				Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(unlockedItemId);
				int? num2;
				if (!dangoBrawlItemById.HasValue)
				{
					num2 = null;
				}
				else
				{
					DangoBrawlItem valueOrDefault = dangoBrawlItemById.GetValueOrDefault();
					num2 = valueOrDefault.Type;
				}
				if (num2 != num.Value)
				{
					continue;
				}
				flag = true;
			}
			goto IL_00d9;
		}
		return false;
		IL_00d9:
		return flag;
	}

	public bool HasNewItemUnlockAnim(int itemId)
	{
		return NewItemUnlockAnimCache.Contains(itemId);
	}

	public bool RemoveNewItemUnlockAnim(int itemId)
	{
		return NewItemUnlockAnimCache.Remove(itemId);
	}

	public void CollectNewItemRedDotOnTabOpen(int? itemType = null)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		NewItemUnlockAnimCache.Clear();
		if (OutGameData == null)
		{
			return;
		}
		bool flag = ((!itemType.HasValue || itemType.GetValueOrDefault() == 0) ? true : false);
		int? num = (flag ? ((int?)null) : itemType);
		foreach (int unlockedItemId in OutGameData.GetUnlockedItemIds())
		{
			if (!IsUnlockUnread(EDangoBrawlStorageKey.NewItemRead, unlockedItemId))
			{
				continue;
			}
			if (num.HasValue)
			{
				Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(unlockedItemId);
				int? num2;
				if (!dangoBrawlItemById.HasValue)
				{
					num2 = null;
				}
				else
				{
					DangoBrawlItem valueOrDefault = dangoBrawlItemById.GetValueOrDefault();
					num2 = valueOrDefault.Type;
				}
				if (num2 != num.Value)
				{
					continue;
				}
			}
			NewItemUnlockAnimCache.Add(unlockedItemId);
			SaveUnlockRead(EDangoBrawlStorageKey.NewItemRead, unlockedItemId);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void MarkNewItemRead(int? itemType = null)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (OutGameData == null)
		{
			return;
		}
		bool flag = ((!itemType.HasValue || itemType.GetValueOrDefault() == 0) ? true : false);
		int? num = (flag ? ((int?)null) : itemType);
		foreach (int unlockedItemId in OutGameData.GetUnlockedItemIds())
		{
			if (num.HasValue)
			{
				Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(unlockedItemId);
				int? num2;
				if (!dangoBrawlItemById.HasValue)
				{
					num2 = null;
				}
				else
				{
					DangoBrawlItem valueOrDefault = dangoBrawlItemById.GetValueOrDefault();
					num2 = valueOrDefault.Type;
				}
				if (num2 != num.Value)
				{
					continue;
				}
			}
			SaveUnlockRead(EDangoBrawlStorageKey.NewItemRead, unlockedItemId);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasShopRedDot()
	{
		if (!HasFirstOpenShopRedDot())
		{
			return HasShopNewGoodsRedDot();
		}
		return true;
	}

	private bool HasFirstOpenShopRedDot()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 5, 0, 0) == 0;
	}

	private bool HasShopNewGoodsRedDot()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfigById = DangoBrawlConfig.Instance.GetActivityConfigById(Id);
		if (!activityConfigById.HasValue)
		{
			return false;
		}
		DangoBrawlActivity value = activityConfigById.Value;
		int shopId = value.ShopId;
		if (shopId <= 0)
		{
			return false;
		}
		return PayShopModel.Instance.CheckShopItemCheckFlag((PayShopDefine.EPayShopTabType)shopId);
	}

	public void SetShopRedDot(bool hasRedDot)
	{
		ActivityModel.Instance.SaveActivityData(Id, 5, 0, 0, (!hasRedDot) ? 1 : 0);
		if (!hasRedDot)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void MarkShopRead()
	{
		if (HasFirstOpenShopRedDot())
		{
			SetShopRedDot(hasRedDot: false);
		}
	}

	public bool HasLimitRewardRedDot()
	{
		DangoBrawlOutGameData? outGameData = OutGameData;
		if (outGameData == null || !outGameData.IsTaskHasRedDot())
		{
			return OutGameData?.IsScoreRewardHasRedDot() ?? false;
		}
		return true;
	}

	public IReadOnlyDictionary<int, int> GetSettleRewardedItems()
	{
		return SettleRewardedItems;
	}

	public void ProtoInstBaseNotify(DangoBrawlInstBaseNotify resp)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlModel.Instance.InitBattleManager();
		InstBase = resp;
		ShopServerData.Init(resp.Shop);
		FightersServerData.Init((IReadOnlyList<DangoBrawlFighterInfo>)resp.Fighters);
		DangoBrawlNormalBagItemInfo[] array = new DangoBrawlNormalBagItemInfo[resp.Bag.NormalItems.Count];
		resp.Bag.NormalItems.CopyTo(array, 0);
		BackPackServerData.MyInfoList = array;
		DangoBrawlNormalBagItemInfo[] array2 = new DangoBrawlNormalBagItemInfo[resp.OpponentBagItems.Count];
		resp.OpponentBagItems.CopyTo(array2, 0);
		OpponentBackPackServerData.MyInfoList = array2;
		DangoBrawlBenchItemInfo[] array3 = new DangoBrawlBenchItemInfo[resp.Bag.BenchItems.Count];
		resp.Bag.BenchItems.CopyTo(array3, 0);
		BenchServerData.MyInfoList = array3;
		if ((int)resp.Phase == 0)
		{
			EventSelectServerData.CurrentEventSelectInfo = resp.Event;
		}
		BagpackData = new DangoBrawlBackpackData();
		BagpackData.Init(Id, BackPackServerData);
		BenchData = new DangoBrawlBenchData();
		BenchData.Init(Id, BenchServerData);
		BackpackViewData = new DangoBrawlBackpackViewData();
		DangoBrawlModel.Instance.GetBattleManager()?.OnBaseNotify(resp);
	}

	public void ProtoInstPrepareNotify(DangoBrawlInstPrepareNotify resp)
	{
	}

	public void ProtoInstEventSelectNotify(DangoBrawlInstEventSelectNotify resp)
	{
	}

	public void ProtoRoundSwitchNotify(DangoBrawlRoundSwitchNotify resp)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		RoundGiveCoinDelta.Clear();
		if (InstBase != null)
		{
			InstBase.WinCount = resp.WinCount;
			InstBase.LoseCount = resp.LoseCount;
			InstBase.RoundNum = resp.RoundNum;
			InstBase.Coin = resp.Coin;
			InstBase.ActiveEventIds.Clear();
			InstBase.ActiveEventIds.AddRange((IEnumerable<int>)resp.ActiveEventIds);
		}
		ShopServerData.UpdateShopInfo(resp.Shop);
		FightersServerData.UpdateFighters((IReadOnlyList<DangoBrawlFighterInfo>)resp.Fighters);
		DangoBrawlNormalBagItemInfo[] array = new DangoBrawlNormalBagItemInfo[resp.OpponentBagItems.Count];
		resp.OpponentBagItems.CopyTo(array, 0);
		OpponentBackPackServerData.MyInfoList = array;
		if (resp.Event != null)
		{
			EventSelectServerData.CurrentEventSelectInfo = resp.Event;
		}
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			return;
		}
		battleManager.CacheRoundSwitch(resp);
		if (battleManager.GetBattleFsm()?.GetCurrentStateType() == EDangoBrawlFsmState.ShopState)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[ProtoRoundSwitchNotify] Shipping 包出现 ShopState→ShopState 非法流程", default(ReadOnlySpan<(string, object)>));
		}
		else if (battleManager.IsForceEnterFinalState)
		{
			DangoBrawlFsm? battleFsm = battleManager.GetBattleFsm();
			if (battleFsm != null)
			{
				UniTaskExtensions.Forget(battleFsm.ChangeState(EDangoBrawlFsmState.FinalSettle));
			}
		}
		else
		{
			DangoBrawlFsm? battleFsm2 = battleManager.GetBattleFsm();
			if (battleFsm2 != null)
			{
				UniTaskExtensions.Forget(battleFsm2.ChangeState(EDangoBrawlFsmState.ShopState));
			}
		}
	}

	public void ProtoCoinUpdateNotify(DangoBrawlCoinUpdateNotify resp)
	{
		if (InstBase != null)
		{
			InstBase.Coin = resp.Coin;
		}
	}

	public void ProtoBagUpdateNotify(DangoBrawlBagUpdateNotify resp)
	{
		DangoBrawlBagInfo bag = resp.Bag;
		if (bag != null)
		{
			DangoBrawlNormalBagItemInfo[] array = new DangoBrawlNormalBagItemInfo[bag.NormalItems.Count];
			bag.NormalItems.CopyTo(array, 0);
			BackPackServerData.MyInfoList = array;
			DangoBrawlBenchItemInfo[] array2 = new DangoBrawlBenchItemInfo[bag.BenchItems.Count];
			bag.BenchItems.CopyTo(array2, 0);
			BenchServerData.MyInfoList = array2;
			BagpackData = new DangoBrawlBackpackData();
			BagpackData.Init(Id, BackPackServerData);
			Dictionary<int, (Nullable, EDangoBrawlRotate)> dictionary = new Dictionary<int, (Nullable, EDangoBrawlRotate)>();
			if (BenchData != null)
			{
				foreach (DangoBrawlBenchItemData item in BenchData.GetItemList())
				{
					dictionary[item.MyUid] = (item.MyDropLguiPos, item.MyRotation);
				}
			}
			BenchData = new DangoBrawlBenchData();
			BenchData.Init(Id, BenchServerData);
			foreach (var (uid, tuple2) in dictionary)
			{
				if (BenchData.GetItem(uid) != null)
				{
					BenchData.MoveItem(uid, tuple2.Item1, tuple2.Item2);
				}
			}
		}
		if (resp.Shop != null)
		{
			ShopServerData.UpdateShopInfo(resp.Shop);
		}
		if (BackpackViewData != null)
		{
			BackpackViewData.PendingBenchDropLguiPos = null;
		}
	}

	public void ProtoSettleNotify(DangoBrawlSettleNotify resp)
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager(needCheck: false);
		if (battleManager != null)
		{
			battleManager.FinalWin = resp.IsWin;
		}
		if (InstBase != null)
		{
			InstBase.WinCount = resp.WinCount;
			InstBase.LoseCount = resp.LoseCount;
		}
		SettleRewardedItems.Clear();
		foreach (KeyValuePair<int, int> rewardedItem in resp.RewardedItems)
		{
			SettleRewardedItems[rewardedItem.Key] = rewardedItem.Value;
		}
	}

	public void OnDangoBrawlItemGiveCoinNotify(DangoBrawlItemGiveCoinNotify message)
	{
		if (InstBase != null)
		{
			InstBase.Coin = message.Coin;
		}
		foreach (DangoBrawlItemGiveCoinInfo info in message.Infos)
		{
			if (info.ItemUId > 0)
			{
				RoundGiveCoinDelta[info.ItemUId] = (RoundGiveCoinDelta.TryGetValue(info.ItemUId, out var value) ? (value + info.Delta) : info.Delta);
			}
		}
	}

	public void OnDangoBrawlLoseCountChange(DangoBrawlLoseCountUpdateNotify message)
	{
		if (InstBase != null)
		{
			InstBase.LoseCount = message.LoseCount;
		}
	}

	public void OnDangoBrawlFighterAttrChange(DangoBrawlFighterAttrChangeNotify message)
	{
		FightersServerData.GetFighter(message.FighterUId)?.SetFinalAttrs(message.FinalAttrs);
		SyncAttrToEntity(message.FighterUId, message.FinalAttrs);
	}

	private void SyncAttrToEntity(int fighterUid, MapField<int, int> finalAttrs)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		DangoBrawlFighterServerData fighter = FightersServerData.GetFighter(fighterUid);
		if (fighter == null)
		{
			return;
		}
		bool isSelf = (int)fighter.Camp == 0;
		DangoAttributeComponent dangoAttributeComponent = DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.GetEntity(isSelf)?.GetComponent<DangoAttributeComponent>();
		if (dangoAttributeComponent == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> finalAttr in finalAttrs)
		{
			dangoAttributeComponent.SetAttribute(finalAttr.Key, finalAttr.Value);
		}
	}

	public void OnStartFightFighters(IReadOnlyList<DangoBrawlFighterInfo> fighters)
	{
		FightersServerData.UpdateFighters(fighters);
	}

	public void OnShopRefreshed(DangoBrawlShopInfo? shop)
	{
		if (shop != null)
		{
			ShopServerData.UpdateShopInfo(shop);
		}
	}

	public bool OnShopSlotLocked(int uid, bool locked)
	{
		return ShopServerData.SetSlotLocked(uid, locked);
	}

	public int OnShopBought(int slotUid, int configId, bool toBench, DangoBrawlBagSlotInfo? bagSlot)
	{
		if (configId <= 0)
		{
			return -1;
		}
		int result = ShopServerData.RemoveSlot(slotUid);
		if (!toBench && bagSlot != null)
		{
			DangoBrawlBackPackItemServerData serverData = DangoBrawlBackPackItemServerData.MakeData(slotUid, configId, new PanelPos(bagSlot.Y, bagSlot.X), (EDangoBrawlRotate)bagSlot.Rotation);
			DangoBrawlBackpackData? bagpackData = BagpackData;
			if (bagpackData != null)
			{
				bagpackData.AddItemData(new DangoBrawlBackpackItemData(serverData));
				return result;
			}
			return result;
		}
		if (toBench)
		{
			DangoBrawlBenchItemServerData serverData2 = DangoBrawlBenchServerData.MakeData(slotUid, configId);
			DangoBrawlBackpackViewData backpackViewData = BackpackViewData;
			DragTargetBench? dragTargetBench = backpackViewData?.PendingBenchDropLguiPos;
			if (backpackViewData != null)
			{
				backpackViewData.PendingBenchDropLguiPos = null;
			}
			DangoBrawlBenchData? benchData = BenchData;
			if (benchData == null)
			{
				return result;
			}
			benchData.AddItemDataToMap(serverData2, dragTargetBench?.LguiPos);
		}
		return result;
	}

	public void OnShopSold(int itemUid)
	{
		BagpackData?.RemoveItemData(itemUid);
		BenchData?.DelItemDataFromMap(itemUid);
	}

	public void OnShopComposed(int[] sourceUids, EDragSourceKind[] sourceKinds, int newItemUid, int resultItemId, bool toBench, DangoBrawlBagSlotInfo? bagSlot)
	{
		if (resultItemId <= 0)
		{
			return;
		}
		for (int i = 0; i < sourceUids.Length; i++)
		{
			int uid = sourceUids[i];
			if (i < sourceKinds.Length && sourceKinds[i] == EDragSourceKind.Bench)
			{
				BenchData?.DelItemDataFromMap(uid);
			}
			else
			{
				BagpackData?.RemoveItemData(uid);
			}
		}
		if (!toBench && bagSlot != null)
		{
			DangoBrawlBackPackItemServerData serverData = DangoBrawlBackPackItemServerData.MakeData(newItemUid, resultItemId, new PanelPos(bagSlot.Y, bagSlot.X), (EDangoBrawlRotate)bagSlot.Rotation);
			BagpackData?.AddItemData(new DangoBrawlBackpackItemData(serverData));
			return;
		}
		DangoBrawlBenchItemServerData serverData2 = DangoBrawlBenchServerData.MakeData(newItemUid, resultItemId);
		DangoBrawlBackpackViewData backpackViewData = BackpackViewData;
		DragTargetBench? dragTargetBench = backpackViewData?.PendingBenchDropLguiPos;
		if (backpackViewData != null)
		{
			backpackViewData.PendingBenchDropLguiPos = null;
		}
		BenchData?.AddItemDataToMap(serverData2, dragTargetBench?.LguiPos);
	}

	public int GetBagWeight()
	{
		return BagpackData?.GetCurrentWeight() ?? 0;
	}

	public int GetShopGoodsSlotIndex(int uid)
	{
		return ShopServerData.GetSlotIndex(uid);
	}

	public int GetShopRound()
	{
		DangoBrawlInstBaseNotify? instBase = InstBase;
		if (instBase == null)
		{
			return 1;
		}
		return instBase.RoundNum;
	}

	public int GetShopRoundConfigId()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlInstBaseNotify? instBase = InstBase;
		int id = ((instBase != null) ? instBase.ChallengeId : 0);
		Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById(id);
		if (challengeConfigById.HasValue)
		{
			DangoBrawlChallenge value = challengeConfigById.Value;
			if (value.RoundListLength > 0)
			{
				int value2 = GetShopRound() - 1;
				value = challengeConfigById.Value;
				int num = Math.Clamp(value2, 0, value.RoundListLength - 1);
				value = challengeConfigById.Value;
				return value.RoundList(num);
			}
		}
		return 0;
	}

	public int GetRoleId()
	{
		DangoBrawlInstBaseNotify? instBase = InstBase;
		if (instBase == null)
		{
			return 0;
		}
		return instBase.RoleId;
	}

	public List<int> GetTaskCanClaimableIdListByTabId(int tabId)
	{
		List<int> list = new List<int>();
		DangoBrawlOutGameData outGameData = GetOutGameData();
		if (outGameData == null)
		{
			return list;
		}
		foreach (DangoBrawlTaskData taskData in outGameData.GetTaskDataList(tabId))
		{
			if (taskData.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(taskData.ConfigId);
			}
		}
		return list;
	}

	public int ConsumeRoundGiveCoinDelta(int itemUid)
	{
		if (RoundGiveCoinDelta.TryGetValue(itemUid, out var value))
		{
			RoundGiveCoinDelta.Remove(itemUid);
			return value;
		}
		return 0;
	}
}
