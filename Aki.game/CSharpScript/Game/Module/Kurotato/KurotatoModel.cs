using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato.Data;

namespace CSharpScript.Game.Module.Kurotato;

[Model(0)]
public class KurotatoModel : ModelBase
{
	private class ComposeBucket
	{
		public int Quality;

		public List<int> BagIncIds = new List<int>();

		public List<int> RecommendSelectionIds = new List<int>();
	}

	private EKurotatoStep StepInternal = EKurotatoStep.None;

	private EKurotatoStep PrevStepInternal = EKurotatoStep.None;

	private bool IsStepStartInternal;

	private int CurLevelIdInternal;

	private int CurWaveStartLevelInternal;

	public KurotatoBattleData BattleData = KurotatoBattleData.Create();

	private int WaveDurationInternal;

	private bool HasEndlessModeSelectionInternal;

	private List<KurotatoItemRewardPbData> UpgradeRewardData = new List<KurotatoItemRewardPbData>();

	private int UpgradeRewardIndexInternal;

	private int UpgradeRewardCountInternal;

	private int ChestItemIdInternal;

	private int ChestSoldPriceInternal;

	private int ChestRewardIndexInternal;

	private int ChestRewardCount;

	private List<KurotatoShopProductPbData> ShopData = new List<KurotatoShopProductPbData>();

	private readonly Dictionary<int, int> HoldItemData = new Dictionary<int, int>();

	private List<IKurotatoWeaponData> HoldWeaponData = new List<IKurotatoWeaponData>();

	private readonly Dictionary<int, int> SystemPropertyValueMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> LockedPropertyValueMap = new Dictionary<int, int>();

	private int RefreshCostInner;

	private int RoleId = 10001;

	private KurotatoNextWaveType NextWaveTypeInternal;

	private int NextWaveNumInternal;

	public bool HideShopNotBuyConfirmBox;

	public bool HideSellWeaponConfirmBox;

	private bool BattleMusicStartedInternal;

	private IKurotatoSettlementData? SettlementDataInternal;

	private KurotatoRoleSaveState RoleSaveStateInternal;

	private bool RoleSaveIsPopViewInternal;

	private List<KurotatoInstInfo> RoleSaveInstInfosInternal = new List<KurotatoInstInfo>();

	private bool NeedShowSaveTipInternal;

	private int MaxReChallengeCountInternal;

	private int UsedReChallengeCountInternal;

	private static KurotatoModel? _Instance;

	public int CurWaveNum => BattleData.GetBatch();

	public static KurotatoModel Instance => _Instance;

	protected override bool OnClear()
	{
		ClearInGameData();
		return true;
	}

	public void ClearInGameData()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		StepInternal = EKurotatoStep.None;
		PrevStepInternal = EKurotatoStep.None;
		IsStepStartInternal = false;
		CurLevelIdInternal = 0;
		CurWaveStartLevelInternal = 0;
		SystemPropertyValueMap.Clear();
		LockedPropertyValueMap.Clear();
		BattleMusicStartedInternal = false;
		BattleData.Clear();
		WaveDurationInternal = 0;
		HasEndlessModeSelectionInternal = false;
		UpgradeRewardData = new List<KurotatoItemRewardPbData>();
		UpgradeRewardIndexInternal = 0;
		UpgradeRewardCountInternal = 0;
		ChestItemIdInternal = 0;
		ChestSoldPriceInternal = 0;
		ChestRewardIndexInternal = 0;
		ChestRewardCount = 0;
		ShopData = new List<KurotatoShopProductPbData>();
		HoldItemData.Clear();
		HoldWeaponData = new List<IKurotatoWeaponData>();
		RefreshCostInner = 0;
		RoleId = 10001;
		NextWaveTypeInternal = (KurotatoNextWaveType)0;
		NextWaveNumInternal = 0;
		SettlementDataInternal = null;
	}

	public bool GetBattleMusicStarted()
	{
		return BattleMusicStartedInternal;
	}

	public void SetBattleMusicStarted(bool value)
	{
		BattleMusicStartedInternal = value;
	}

	public void SetStepData(KurotatoStepUpdateNotify data)
	{
		IsStepStartInternal = data.IsStart;
		EKurotatoStep eKurotatoStep = StepInternal;
		if (data.CombatStepPbData != null)
		{
			eKurotatoStep = EKurotatoStep.Combat;
		}
		if (data.ChestRewardStepPbData != null)
		{
			eKurotatoStep = EKurotatoStep.ChestReward;
		}
		if (data.ShopStepPbData != null)
		{
			eKurotatoStep = EKurotatoStep.Shop;
		}
		if (data.UpdateWavePbData != null)
		{
			eKurotatoStep = EKurotatoStep.WaveUpdate;
		}
		if (data.UpgradeRewardStepPbData != null)
		{
			eKurotatoStep = EKurotatoStep.UpgradeReward;
		}
		if (data.PrepareStepPbData != null)
		{
			eKurotatoStep = EKurotatoStep.Prepare;
		}
		if (data.EndStepPbData != null)
		{
			eKurotatoStep = EKurotatoStep.End;
		}
		if (eKurotatoStep != StepInternal)
		{
			PrevStepInternal = StepInternal;
			StepInternal = eKurotatoStep;
		}
		switch (StepInternal)
		{
		case EKurotatoStep.Combat:
			WaveDurationInternal = data.CombatStepPbData.WaveDuration;
			CurWaveStartLevelInternal = BattleData.GetRoleLevel();
			ClearUpgradeRewardData();
			ClearChestRewardData();
			ClearShopData();
			break;
		case EKurotatoStep.Shop:
			HasEndlessModeSelectionInternal = data.ShopStepPbData.HasEndLessModeSelection;
			if (data.IsStart)
			{
				ClearShopData();
			}
			break;
		}
		EventSystem.Instance.Emit(EEventName.KurotatoOnStepChanged, StepInternal);
	}

	public EKurotatoStep GetStep()
	{
		return StepInternal;
	}

	public EKurotatoStep GetPrevStep()
	{
		return PrevStepInternal;
	}

	public bool GetIsStepStart()
	{
		return IsStepStartInternal;
	}

	public void SetCurLevelId(int levelId)
	{
		CurLevelIdInternal = levelId;
	}

	public int GetCurLevelId()
	{
		return CurLevelIdInternal;
	}

	public void SetCurWaveStartLevel(int level)
	{
		CurWaveStartLevelInternal = level;
	}

	public int GetCurWaveStartLevel()
	{
		return CurWaveStartLevelInternal;
	}

	public bool GetIsEndlessWave()
	{
		return BattleData.GetBatchType() == EKurotatoBatchType.Endless;
	}

	public bool GetIsSpecialWave()
	{
		return BattleData.GetBatchType() == EKurotatoBatchType.Special;
	}

	public bool GetIsCurWaveElite()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		List<KurotatoWave> obj = KurotatoConfig.Instance.GetWaveByLevelId(CurLevelIdInternal) ?? new List<KurotatoWave>();
		int batch = BattleData.GetBatch();
		foreach (KurotatoWave item in obj)
		{
			KurotatoWave current = item;
			if (current.Wave == batch)
			{
				return current.IsPowerWave;
			}
		}
		return false;
	}

	public bool GetIsCurWaveBoss()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		List<KurotatoWave> obj = instance.GetWaveByLevelId(CurLevelIdInternal) ?? new List<KurotatoWave>();
		int batch = BattleData.GetBatch();
		foreach (KurotatoWave item in obj)
		{
			KurotatoWave current = item;
			if (current.Wave == batch)
			{
				return instance.WaveHasRiskType(current, EKurotatoRiskType.BOSS);
			}
		}
		return false;
	}

	public void SetNextWaveType(KurotatoNextWaveType nextWaveType, int nextWaveNum)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		NextWaveTypeInternal = nextWaveType;
		NextWaveNumInternal = nextWaveNum;
	}

	public int GetNextWaveNum()
	{
		return NextWaveNumInternal;
	}

	public bool GetIsNextWaveSpecial()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)NextWaveTypeInternal == 1;
	}

	public int GetWaveDuration()
	{
		return WaveDurationInternal;
	}

	public bool GetHasEndlessModeSelection()
	{
		return HasEndlessModeSelectionInternal;
	}

	public int GetRefreshCost()
	{
		return RefreshCostInner;
	}

	public int GetRoleId()
	{
		return RoleId;
	}

	public List<KurotatoItemRewardPbData> GetUpgradeRewardData()
	{
		return UpgradeRewardData;
	}

	public int GetUpgradeRewardIndex()
	{
		return UpgradeRewardIndexInternal;
	}

	public int GetUpgradeRewardCount()
	{
		return UpgradeRewardCountInternal;
	}

	public int GetChestItemId()
	{
		return ChestItemIdInternal;
	}

	public int GetChestSoldPrice()
	{
		return ChestSoldPriceInternal;
	}

	public int GetChestRewardIndex()
	{
		return ChestRewardIndexInternal;
	}

	public int GetChestRewardCount()
	{
		return ChestRewardCount;
	}

	public List<KurotatoShopProductPbData> GetShopData()
	{
		return ShopData;
	}

	public bool IsRecommendWeapon(int weaponId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		Nullable characterById = instance.GetCharacterById(GetRoleId());
		if (!characterById.HasValue)
		{
			return false;
		}
		KurotatoCharacter value = characterById.Value;
		foreach (int item in value.ExcludedRecommendWeaponIdsIter())
		{
			if (item == weaponId)
			{
				return false;
			}
		}
		Nullable weaponConfigByWeaponId = instance.GetWeaponConfigByWeaponId(weaponId);
		Nullable val;
		if (!weaponConfigByWeaponId.HasValue)
		{
			val = null;
		}
		else
		{
			KurotatoWeapon value2 = weaponConfigByWeaponId.Value;
			val = instance.GetWeaponGroupById(value2.GroupId);
		}
		Nullable val2 = val;
		List<string> list;
		if (!val2.HasValue)
		{
			list = new List<string>();
		}
		else
		{
			KurotatoWeaponGroup value3 = val2.Value;
			list = new List<string>(value3.TagsIter());
		}
		List<string> list2 = list;
		value = characterById.Value;
		foreach (string item2 in value.RecommendedTagsIter())
		{
			if (list2.Contains(item2))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsRecommendItem(int itemId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		Nullable characterById = instance.GetCharacterById(GetRoleId());
		if (!characterById.HasValue)
		{
			return false;
		}
		KurotatoCharacter value = characterById.Value;
		foreach (int item in value.ExcludedRecommendItemIdsIter())
		{
			if (item == itemId)
			{
				return false;
			}
		}
		Nullable itemConfigByItemId = instance.GetItemConfigByItemId(itemId);
		List<string> list;
		if (!itemConfigByItemId.HasValue)
		{
			list = new List<string>();
		}
		else
		{
			KurotatoItem value2 = itemConfigByItemId.Value;
			list = new List<string>(value2.TagsIter());
		}
		List<string> list2 = list;
		value = characterById.Value;
		foreach (string item2 in value.RecommendedTagsIter())
		{
			if (list2.Contains(item2))
			{
				return true;
			}
		}
		return false;
	}

	public void ClearShopData()
	{
		ShopData = new List<KurotatoShopProductPbData>();
		RefreshCostInner = 0;
		EventSystem.Instance.Emit(EEventName.KurotatoOnShopDataChanged);
	}

	public void ClearUpgradeRewardData()
	{
		UpgradeRewardData = new List<KurotatoItemRewardPbData>();
		UpgradeRewardIndexInternal = 0;
		UpgradeRewardCountInternal = 0;
		EventSystem.Instance.Emit(EEventName.KurotatoOnUpgradeRewardDataChanged);
	}

	public void ClearChestRewardData()
	{
		ChestItemIdInternal = 0;
		ChestSoldPriceInternal = 0;
		ChestRewardIndexInternal = 0;
		ChestRewardCount = 0;
		EventSystem.Instance.Emit(EEventName.KurotatoOnChestRewardDataChanged);
	}

	public bool CanComposeWeapon(int weaponId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		Nullable weaponConfigByWeaponId = instance.GetWeaponConfigByWeaponId(weaponId);
		if (!weaponConfigByWeaponId.HasValue)
		{
			return false;
		}
		KurotatoWeapon value = weaponConfigByWeaponId.Value;
		int maxQualityByGroupId = instance.GetMaxQualityByGroupId(value.GroupId);
		value = weaponConfigByWeaponId.Value;
		if (value.Quality >= maxQualityByGroupId)
		{
			return false;
		}
		foreach (IKurotatoWeaponData holdWeaponDatum in HoldWeaponData)
		{
			Nullable weaponConfigByWeaponId2 = instance.GetWeaponConfigByWeaponId(holdWeaponDatum.WeaponId);
			if (!weaponConfigByWeaponId2.HasValue)
			{
				continue;
			}
			value = weaponConfigByWeaponId2.Value;
			int groupId = value.GroupId;
			value = weaponConfigByWeaponId.Value;
			if (groupId == value.GroupId)
			{
				value = weaponConfigByWeaponId2.Value;
				int quality = value.Quality;
				value = weaponConfigByWeaponId.Value;
				if (quality == value.Quality)
				{
					return true;
				}
			}
		}
		return false;
	}

	public IKurotatoComposeHighlight GetComposeHighlight()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		HashSet<int> hashSet3 = new HashSet<int>();
		KurotatoComposeHighlight result = new KurotatoComposeHighlight
		{
			UpgradeSelectionIds = hashSet,
			ArrowIncIds = hashSet2,
			BagPairArrowIncIds = hashSet3
		};
		KurotatoConfig instance = KurotatoConfig.Instance;
		List<KurotatoShopProductPbData> shopData = GetShopData();
		bool flag = false;
		foreach (KurotatoShopProductPbData item in shopData)
		{
			if (item.WeaponData != null && !item.IsBought && IsRecommendWeapon(item.WeaponData.WeaponId))
			{
				flag = true;
				break;
			}
		}
		if (!IsWeaponBagFull() || !flag)
		{
			return result;
		}
		Dictionary<string, ComposeBucket> dictionary = new Dictionary<string, ComposeBucket>();
		KurotatoWeapon value;
		foreach (IKurotatoWeaponData holdWeaponDatum in GetHoldWeaponData())
		{
			Nullable weaponConfigByWeaponId = instance.GetWeaponConfigByWeaponId(holdWeaponDatum.WeaponId);
			if (!weaponConfigByWeaponId.HasValue)
			{
				continue;
			}
			value = weaponConfigByWeaponId.Value;
			int quality = value.Quality;
			value = weaponConfigByWeaponId.Value;
			if (quality < instance.GetMaxQualityByGroupId(value.GroupId))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				value = weaponConfigByWeaponId.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.GroupId);
				defaultInterpolatedStringHandler.AppendLiteral("_");
				value = weaponConfigByWeaponId.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.Quality);
				string key = defaultInterpolatedStringHandler.ToStringAndClear();
				if (!dictionary.TryGetValue(key, out var value2))
				{
					ComposeBucket composeBucket = new ComposeBucket();
					value = weaponConfigByWeaponId.Value;
					composeBucket.Quality = value.Quality;
					value2 = (dictionary[key] = composeBucket);
				}
				value2.BagIncIds.Add(holdWeaponDatum.IncId);
			}
		}
		foreach (KurotatoShopProductPbData item2 in shopData)
		{
			if (item2.WeaponData == null || item2.IsBought)
			{
				continue;
			}
			int weaponId = item2.WeaponData.WeaponId;
			if (!IsRecommendWeapon(weaponId))
			{
				continue;
			}
			Nullable weaponConfigByWeaponId2 = instance.GetWeaponConfigByWeaponId(weaponId);
			if (weaponConfigByWeaponId2.HasValue)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				value = weaponConfigByWeaponId2.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.GroupId);
				defaultInterpolatedStringHandler.AppendLiteral("_");
				value = weaponConfigByWeaponId2.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.Quality);
				string key2 = defaultInterpolatedStringHandler.ToStringAndClear();
				if (dictionary.TryGetValue(key2, out var value3))
				{
					value3.RecommendSelectionIds.Add(item2.SelectionId);
				}
			}
		}
		List<ComposeBucket> list = NoLinq.WhereSortToList<ComposeBucket>((IEnumerable<ComposeBucket>)dictionary.Values, (Func<ComposeBucket, bool>)((ComposeBucket bucket) => bucket.RecommendSelectionIds.Count > 0), (Comparison<ComposeBucket>)((ComposeBucket left, ComposeBucket right) => left.Quality.CompareTo(right.Quality)));
		List<ComposeBucket> list2 = NoLinq.WhereSortToList<ComposeBucket>((IEnumerable<ComposeBucket>)dictionary.Values, (Func<ComposeBucket, bool>)((ComposeBucket bucket) => bucket.RecommendSelectionIds.Count == 0 && bucket.BagIncIds.Count >= 2), (Comparison<ComposeBucket>)((ComposeBucket left, ComposeBucket right) => left.Quality.CompareTo(right.Quality)));
		foreach (ComposeBucket item3 in list)
		{
			if (hashSet2.Count >= 2)
			{
				break;
			}
			hashSet2.Add(item3.BagIncIds[0]);
			foreach (int recommendSelectionId in item3.RecommendSelectionIds)
			{
				hashSet.Add(recommendSelectionId);
			}
		}
		if (hashSet2.Count > 0)
		{
			return result;
		}
		foreach (ComposeBucket item4 in list2)
		{
			if (2 - hashSet2.Count >= 2)
			{
				hashSet2.Add(item4.BagIncIds[0]);
				hashSet2.Add(item4.BagIncIds[1]);
				hashSet3.Add(item4.BagIncIds[0]);
				hashSet3.Add(item4.BagIncIds[1]);
			}
		}
		return result;
	}

	public List<IKurotatoItemData> GetHoldItemData()
	{
		List<IKurotatoItemData> list = new List<IKurotatoItemData>();
		foreach (int key in HoldItemData.Keys)
		{
			int num = HoldItemData[key];
			if (num > 0)
			{
				list.Add(new KurotatoItemData
				{
					ItemId = key,
					Count = num
				});
			}
		}
		return list;
	}

	public int GetHoldItemCount(int itemId)
	{
		if (!HoldItemData.TryGetValue(itemId, out var value))
		{
			return 0;
		}
		return value;
	}

	public List<IKurotatoWeaponData> GetHoldWeaponData()
	{
		return HoldWeaponData;
	}

	public bool IsWeaponBagFull()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = GetActivityConfig();
		int num;
		if (!activityConfig.HasValue)
		{
			num = HoldWeaponData.Count;
		}
		else
		{
			KurotatoActivityConfig valueOrDefault = activityConfig.GetValueOrDefault();
			num = valueOrDefault.WeaponCount;
		}
		int num2 = num;
		return HoldWeaponData.Count >= num2;
	}

	public IKurotatoWeaponData? GetWeaponDataByIncId(int incId)
	{
		foreach (IKurotatoWeaponData holdWeaponDatum in HoldWeaponData)
		{
			if (holdWeaponDatum.IncId == incId)
			{
				return holdWeaponDatum;
			}
		}
		return null;
	}

	public int GetWeaponBuildLevelByBuildId(int weaponBuildId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		int num = 0;
		foreach (IKurotatoWeaponData holdWeaponDatum in HoldWeaponData)
		{
			KurotatoWeapon value = instance.GetWeaponConfigByWeaponId(holdWeaponDatum.WeaponId).Value;
			int groupId = value.GroupId;
			KurotatoWeaponGroup value2 = instance.GetWeaponGroupById(groupId).Value;
			foreach (int item in value2.WeaponBuildIdsIter())
			{
				if (item == weaponBuildId)
				{
					num++;
					break;
				}
			}
		}
		return num;
	}

	public void SetRoleId(int roleId)
	{
		RoleId = roleId;
	}

	public void SetSystemPropertyValues(IDictionary<int, int> propertyValues, IDictionary<int, int> lockedPropertyValues)
	{
		SystemPropertyValueMap.Clear();
		UpdateSystemPropertyValues(propertyValues, lockedPropertyValues);
	}

	public void UpdateSystemPropertyValues(IDictionary<int, int> propertyValues, IDictionary<int, int> lockedPropertyValues)
	{
		foreach (KeyValuePair<int, int> propertyValue in propertyValues)
		{
			SystemPropertyValueMap[propertyValue.Key] = propertyValue.Value;
		}
		LockedPropertyValueMap.Clear();
		foreach (KeyValuePair<int, int> lockedPropertyValue in lockedPropertyValues)
		{
			LockedPropertyValueMap[lockedPropertyValue.Key] = lockedPropertyValue.Value;
		}
	}

	public int GetSystemPropertyValue(int propertyId)
	{
		if (!SystemPropertyValueMap.TryGetValue(propertyId, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool IsSystemPropertyLocked(int propertyId)
	{
		return LockedPropertyValueMap.ContainsKey(propertyId);
	}

	public int GetSystemPropertyLockedValue(int propertyId)
	{
		if (!LockedPropertyValueMap.TryGetValue(propertyId, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetPropertyValue(int propertyId)
	{
		if (!KurotatoConfig.Instance.IsServerCtrlProperty(propertyId))
		{
			return BattleData.GetPlayerPropertyValue(propertyId);
		}
		return GetSystemPropertyValue(propertyId);
	}

	public bool IsPropertyLocked(int propertyId)
	{
		if (!KurotatoConfig.Instance.IsServerCtrlProperty(propertyId))
		{
			return BattleData.IsPlayerPropertyLocked(propertyId);
		}
		return IsSystemPropertyLocked(propertyId);
	}

	public int GetPropertyLockedValue(int propertyId)
	{
		if (!KurotatoConfig.Instance.IsServerCtrlProperty(propertyId))
		{
			return BattleData.GetPlayerPropertyLockedValue(propertyId);
		}
		return GetSystemPropertyLockedValue(propertyId);
	}

	public void SetUpgradeRewardData(KurotatoItemRewardPanelPbData rewardData)
	{
		UpgradeRewardData = new List<KurotatoItemRewardPbData>((IEnumerable<KurotatoItemRewardPbData>)rewardData.RewardItemDatas);
		RefreshCostInner = rewardData.RefreshCost;
		UpgradeRewardIndexInternal = rewardData.RewardIndex;
		UpgradeRewardCountInternal = rewardData.TotalRewardCount;
		EventSystem.Instance.Emit(EEventName.KurotatoOnUpgradeRewardDataChanged);
	}

	public void SetChestRewardData(int itemId, int soldPrice, int rewardIndex, int rewardCount)
	{
		ChestItemIdInternal = itemId;
		ChestSoldPriceInternal = soldPrice;
		ChestRewardIndexInternal = rewardIndex;
		ChestRewardCount = rewardCount;
		EventSystem.Instance.Emit(EEventName.KurotatoOnChestRewardDataChanged);
	}

	public void SetShopData(KurotatoShopPanelPbData shopData)
	{
		ShopData = new List<KurotatoShopProductPbData>((IEnumerable<KurotatoShopProductPbData>)shopData.ItemPbDatas);
		RefreshCostInner = shopData.RefreshCost;
		EventSystem.Instance.Emit(EEventName.KurotatoOnShopDataChanged);
	}

	public void UpdateItem(IKurotatoItemData itemData, bool bIsAdd)
	{
		if (itemData.Count == 0)
		{
			HoldItemData.Remove(itemData.ItemId);
		}
		else
		{
			HoldItemData[itemData.ItemId] = itemData.Count;
		}
		EventSystem.Instance.Emit(EEventName.KurotatoOnItemUpdate, itemData.ItemId, bIsAdd);
	}

	public void UpdateItemPanel(KurotatoItemPanelPbData? itemPanelData)
	{
		HoldItemData.Clear();
		if (itemPanelData != null)
		{
			foreach (KurotatoItemPbData itemPbData in itemPanelData.ItemPbDatas)
			{
				if (itemPbData.Count > 0)
				{
					HoldItemData[itemPbData.ItemId] = itemPbData.Count;
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.KurotatoOnItemUpdate, 0, p2: true);
	}

	public void UpdateWeapon(KurotatoWeaponPanelPbData? weaponData)
	{
		HoldWeaponData = new List<IKurotatoWeaponData>();
		if (weaponData != null)
		{
			foreach (KurotatoWeaponPbData weaponPbData in weaponData.WeaponPbDatas)
			{
				HoldWeaponData.Add(new KurotatoWeaponData
				{
					WeaponId = weaponPbData.WeaponId,
					IncId = weaponPbData.IncId,
					SellPrice = weaponPbData.SellPrice,
					PreWaveDealtDamage = weaponPbData.PreWaveDealtDamage
				});
			}
		}
		EventSystem.Instance.Emit(EEventName.KurotatoOnWeaponUpdate);
	}

	public void SetSettlementData(KurotatoSettlementNotify notify)
	{
		KurotatoSettlementInfo kurotatoSettlementInfo = notify.KurotatoSettlementInfo;
		List<KurotatoItemData> list = new List<KurotatoItemData>();
		if (kurotatoSettlementInfo.ItemPanelPbData != null)
		{
			foreach (KurotatoItemPbData itemPbData in kurotatoSettlementInfo.ItemPanelPbData.ItemPbDatas)
			{
				list.Add(new KurotatoItemData
				{
					ItemId = itemPbData.ItemId,
					Count = itemPbData.Count
				});
			}
		}
		List<KurotatoWeaponData> list2 = new List<KurotatoWeaponData>();
		if (kurotatoSettlementInfo.WeaponPanelPbData != null)
		{
			foreach (KurotatoWeaponPbData weaponPbData in kurotatoSettlementInfo.WeaponPanelPbData.WeaponPbDatas)
			{
				list2.Add(new KurotatoWeaponData
				{
					WeaponId = weaponPbData.WeaponId,
					IncId = weaponPbData.IncId,
					SellPrice = weaponPbData.SellPrice,
					PreWaveDealtDamage = weaponPbData.PreWaveDealtDamage
				});
			}
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (kurotatoSettlementInfo.PropertyMap != null)
		{
			foreach (KeyValuePair<int, int> item in kurotatoSettlementInfo.PropertyMap)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		SettlementDataInternal = new KurotatoSettlementData
		{
			IsPass = kurotatoSettlementInfo.IsPass,
			CompletionTime = kurotatoSettlementInfo.CompletionTime,
			ItemPanelData = list,
			WeaponPanelData = list2,
			PassWaveCount = kurotatoSettlementInfo.PassWaveCount,
			CumulativeKills = kurotatoSettlementInfo.CumulativeKills,
			PropertyMap = dictionary,
			UnlockWeapons = new List<int>((IEnumerable<int>)kurotatoSettlementInfo.UnlockWeapons),
			UnlockItems = new List<int>((IEnumerable<int>)kurotatoSettlementInfo.UnlockItems),
			UnlockRoles = new List<int>((IEnumerable<int>)kurotatoSettlementInfo.UnlockRoles)
		};
	}

	public IKurotatoSettlementData? GetSettlementData()
	{
		return SettlementDataInternal;
	}

	public void ClearSettlementData()
	{
		SettlementDataInternal = null;
	}

	public void SetRoleSaveState(KurotatoRoleSaveState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		RoleSaveStateInternal = state;
	}

	public KurotatoRoleSaveState GetRoleSaveState()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return RoleSaveStateInternal;
	}

	public void SetRoleSaveIsPopView(bool isPopView)
	{
		RoleSaveIsPopViewInternal = isPopView;
	}

	public bool GetRoleSaveIsPopView()
	{
		return RoleSaveIsPopViewInternal;
	}

	public void SetRoleSaveInstInfos(List<KurotatoInstInfo> instInfos)
	{
		RoleSaveInstInfosInternal = instInfos;
	}

	public List<KurotatoInstInfo> GetRoleSaveInstInfos()
	{
		return RoleSaveInstInfosInternal;
	}

	public void MarkNeedShowSaveTip()
	{
		NeedShowSaveTipInternal = true;
	}

	public bool ConsumeNeedShowSaveTip()
	{
		if (!NeedShowSaveTipInternal)
		{
			return false;
		}
		NeedShowSaveTipInternal = false;
		return true;
	}

	public void SetReChallengeCount(int maxCount, int usedCount)
	{
		MaxReChallengeCountInternal = maxCount;
		UsedReChallengeCountInternal = usedCount;
	}

	public int GetMaxReChallengeCount()
	{
		return MaxReChallengeCountInternal;
	}

	public int GetUsedReChallengeCount()
	{
		return UsedReChallengeCountInternal;
	}

	public int GetRemainReChallengeCount()
	{
		return Math.Max(0, MaxReChallengeCountInternal - UsedReChallengeCountInternal);
	}

	public bool IsReChallengeCountUnlimited()
	{
		return MaxReChallengeCountInternal == -1;
	}

	public RoleDataBase GetRoleDataByKurotatoRoleId(int kurotatoRoleId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		KurotatoCharacter value = KurotatoConfig.Instance.GetCharacterById(kurotatoRoleId).Value;
		int trialRole = value.TrialRole;
		KurotatoRoleData kurotatoRoleData = KurotatoActivityController.Instance?.GetActivityData()?.GetKurotatoRoleData(kurotatoRoleId);
		if (kurotatoRoleData == null || !kurotatoRoleData.IsUnLock)
		{
			return RoleModel.Instance.GetRoleRobotData(trialRole);
		}
		return RoleModel.Instance.GetRoleDataByTrialRoleId(trialRole);
	}

	public int GetActivityId()
	{
		return (KurotatoActivityController.Instance?.GetActivityData()?.Id).GetValueOrDefault();
	}

	public bool IsActivityOn()
	{
		return GetActivityId() != 0;
	}

	public int GetRogueCurrencyItemId()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = GetActivityConfig();
		if (!activityConfig.HasValue)
		{
			return 0;
		}
		KurotatoActivityConfig valueOrDefault = activityConfig.GetValueOrDefault();
		return valueOrDefault.CurrencyItemId;
	}

	public Nullable GetActivityConfig()
	{
		if (!IsActivityOn())
		{
			return null;
		}
		return KurotatoConfig.Instance.GetActivityConfig(GetActivityId());
	}

	public static KurotatoModel GetOrCreateInstance()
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
		_Instance = new KurotatoModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KurotatoModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
