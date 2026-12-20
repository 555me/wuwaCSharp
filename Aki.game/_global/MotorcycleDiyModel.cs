using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LinkedItem;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Google.Protobuf.Collections;

[Model(0)]
public class MotorcycleDiyModel : ModelBase
{
	private List<int> CurCanUseStickerIds = new List<int>();

	private List<int> CurCanUseFrameIds = new List<int>();

	private List<int> CurCanUseDecorationsIds = new List<int>();

	private readonly Dictionary<int, long> CanUseIdsTimeStamp = new Dictionary<int, long>();

	private List<int> OwnedSkinIds = new List<int>();

	private List<int> OwnedStickerIds = new List<int>();

	private List<int> OwnedFrameIds = new List<int>();

	private List<int> OwnedDecorationsIds = new List<int>();

	private int CurSkinId;

	private int CurFrameId;

	private readonly Dictionary<EStickerParts, int> CurUsingStickerDict = new Dictionary<EStickerParts, int>();

	private readonly Dictionary<EDecorationParts, int> CurUsingDecorationDict = new Dictionary<EDecorationParts, int>();

	private readonly Dictionary<int, MotorcycleDiySkinEquipRecord> SkinSuitDict = new Dictionary<int, MotorcycleDiySkinEquipRecord>();

	private List<MotorcycleDiyPresetData> CustomPresetDataList = new List<MotorcycleDiyPresetData>();

	private int SelectedFrameId;

	private readonly Dictionary<EStickerParts, int> SelectedStickerDict = new Dictionary<EStickerParts, int>();

	private readonly Dictionary<EDecorationParts, int> SelectedDecorationDict = new Dictionary<EDecorationParts, int>();

	private int DefaultFrameId;

	private readonly HashSet<int> ProcessedItemIds = new HashSet<int>();

	private ServerStorageSet? RedDotCache;

	private bool HasInitSelectedInfo;

	private readonly HashSet<int> RedDotOnViewOpenCache = new HashSet<int>();

	private int CurSceneId;

	private int DefaultSceneId;

	private readonly List<int> SceneIdList = new List<int>();

	private readonly HashSet<int> SceneItemIdSet = new HashSet<int>();

	private ServerStorageSet? SceneRedDotCache;

	private static MotorcycleDiyModel? _Instance;

	public static MotorcycleDiyModel Instance => _Instance;

	protected override bool OnInit()
	{
		CurUsingStickerDict[EStickerParts.AleftPart] = 0;
		CurUsingStickerDict[EStickerParts.ArightPart] = 0;
		CurUsingStickerDict[EStickerParts.BPart] = 0;
		CurUsingDecorationDict[EDecorationParts.HeadPart] = 0;
		InitSceneData();
		return true;
	}

	private void InitSceneData()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorScene allMotorScene in MotorDiyConfig.Instance.GetAllMotorSceneList())
		{
			MotorScene current = allMotorScene;
			SceneIdList.Add(current.Id);
			if (current.DefaultFlag)
			{
				DefaultSceneId = current.Id;
			}
			else
			{
				SceneItemIdSet.Add(current.UnlockItem);
			}
		}
		CurSceneId = DefaultSceneId;
	}

	private void AddMotorOutlookItemList(Dictionary<int, int> dataMap)
	{
		List<AddCountItemInfo> list = new List<AddCountItemInfo>();
		foreach (KeyValuePair<int, int> item in dataMap)
		{
			AddCountItemInfo val = AddCountItemInfo.Create();
			val.Id = item.Key;
			val.Count = item.Value;
			val.IncrId = 0;
			list.Add(val);
		}
		ItemHintModel.Instance.MainInterfaceInsertItemRewardInfo(list.ToArray());
	}

	private void InitRedDotInfo()
	{
		if (RedDotCache == null)
		{
			RedDotCache = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)24) as ServerStorageSet;
		}
	}

	private void TryInitSceneRedDotInfo()
	{
		if (SceneRedDotCache == null)
		{
			SceneRedDotCache = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)57) as ServerStorageSet;
		}
	}

	private void CheckLocalSaveItemIds(EOutlookType outlookType, List<int> itemIds, bool isSkin = false)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		object obj = null;
		bool? flag = null;
		foreach (int itemId in itemIds)
		{
			if (ProcessedItemIds.Contains(itemId) || itemId == 0)
			{
				continue;
			}
			switch (outlookType)
			{
			case EOutlookType.Frame:
			{
				Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(itemId);
				obj = motorFrameConfig;
				int value8;
				if (motorFrameConfig.HasValue)
				{
					MotorFrame value7 = motorFrameConfig.Value;
					value8 = (value7.DefaultFlag ? 1 : 0);
				}
				else
				{
					value8 = 0;
				}
				flag = (byte)value8 != 0;
				break;
			}
			case EOutlookType.Sticker:
			{
				Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(itemId);
				obj = motorStickerConfig;
				int value6;
				if (motorStickerConfig.HasValue)
				{
					MotorSticker value5 = motorStickerConfig.Value;
					value6 = (value5.FreeFlag ? 1 : 0);
				}
				else
				{
					value6 = 0;
				}
				flag = (byte)value6 != 0;
				break;
			}
			case EOutlookType.Decoration:
			{
				Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(itemId);
				obj = motorDecorationConfig;
				int value4;
				if (motorDecorationConfig.HasValue)
				{
					MotorDecorations value3 = motorDecorationConfig.Value;
					value4 = (value3.FreeFlag ? 1 : 0);
				}
				else
				{
					value4 = 0;
				}
				flag = (byte)value4 != 0;
				break;
			}
			default:
				if (isSkin)
				{
					Nullable motorSkinConfig = MotorDiyConfig.Instance.GetMotorSkinConfig(itemId);
					obj = motorSkinConfig;
					int value2;
					if (motorSkinConfig.HasValue)
					{
						MotorSkin value = motorSkinConfig.Value;
						value2 = (value.DefaultFlag ? 1 : 0);
					}
					else
					{
						value2 = 0;
					}
					flag = (byte)value2 != 0;
				}
				break;
			}
			if (obj == null)
			{
				continue;
			}
			ProcessedItemIds.Add(itemId);
			bool flag2 = RedDotCache.Has(itemId);
			if (flag == true)
			{
				if (flag2)
				{
					RedDotCache.Remove(itemId);
				}
			}
			else if (!flag2)
			{
				RedDotCache.Add(itemId);
			}
		}
	}

	private void UpdateOwnedOutlookInfo(MotorOutlookOwnedPb ownedOutlookData)
	{
		if (ownedOutlookData.SkinOwned != null)
		{
			OwnedSkinIds = new List<int>((IEnumerable<int>)ownedOutlookData.SkinOwned);
		}
		if (ownedOutlookData.StickerOwned != null)
		{
			OwnedStickerIds = new List<int>((IEnumerable<int>)ownedOutlookData.StickerOwned);
		}
		if (ownedOutlookData.FrameOwned != null)
		{
			OwnedFrameIds = new List<int>((IEnumerable<int>)ownedOutlookData.FrameOwned);
		}
		if (ownedOutlookData.DecorationsOwned != null)
		{
			OwnedDecorationsIds = new List<int>((IEnumerable<int>)ownedOutlookData.DecorationsOwned);
		}
	}

	private void UpdateRedDotInfo(IList<int>? skinOwned, IList<int>? stickerOwned, IList<int>? frameOwned, IList<int>? decorationsOwned)
	{
		if (skinOwned != null && skinOwned.Count > 0)
		{
			CheckLocalSaveItemIds(EOutlookType.None, new List<int>(skinOwned), isSkin: true);
		}
		if (stickerOwned != null && stickerOwned.Count > 0)
		{
			CheckLocalSaveItemIds(EOutlookType.Sticker, new List<int>(stickerOwned));
		}
		if (frameOwned != null && frameOwned.Count > 0)
		{
			CheckLocalSaveItemIds(EOutlookType.Frame, new List<int>(frameOwned));
		}
		if (decorationsOwned != null && decorationsOwned.Count > 0)
		{
			CheckLocalSaveItemIds(EOutlookType.Decoration, new List<int>(decorationsOwned));
		}
	}

	private void UpdateEquippedOutlookInfo(MotorOutlookEquippedPb equippedOutlookData)
	{
		int curSkinId = CurSkinId;
		CurSkinId = equippedOutlookData.SkinEquipped;
		RepeatedField<int> stickerEquipped = equippedOutlookData.StickerEquipped;
		if (stickerEquipped != null)
		{
			for (int i = 0; i < stickerEquipped.Count; i++)
			{
				int value = stickerEquipped[i];
				EStickerParts key = (EStickerParts)(i + 1);
				CurUsingStickerDict[key] = value;
			}
		}
		CurFrameId = equippedOutlookData.FrameEquipped;
		RepeatedField<int> decorationsEquipped = equippedOutlookData.DecorationsEquipped;
		if (decorationsEquipped != null)
		{
			for (int j = 0; j < decorationsEquipped.Count; j++)
			{
				int value2 = decorationsEquipped[j];
				EDecorationParts key2 = (EDecorationParts)(j + 1);
				CurUsingDecorationDict[key2] = value2;
			}
		}
		if (!HasInitSelectedInfo || curSkinId != CurSkinId)
		{
			ResetSelectedItemInfo();
			HasInitSelectedInfo = true;
		}
	}

	public void UpdateSkinSuitInfo(IList<MotorOutlookEquippedPb> skinSuitDataList)
	{
		foreach (MotorOutlookEquippedPb skinSuitData in skinSuitDataList)
		{
			if (skinSuitData != null)
			{
				int skinEquipped = skinSuitData.SkinEquipped;
				MotorcycleDiySkinEquipRecord value = new MotorcycleDiySkinEquipRecord
				{
					FrameId = skinSuitData.FrameEquipped,
					StickerIds = ToIntArrayOrEmpty(skinSuitData.StickerEquipped),
					DecorateIds = ToIntArrayOrEmpty(skinSuitData.DecorationsEquipped)
				};
				SkinSuitDict[skinEquipped] = value;
			}
		}
	}

	public void InitCustomPresetInfo(MotorOutlookPlayerPresetPb playerPreset)
	{
		CustomPresetDataList.Clear();
		UpdateCustomPresetInfo(playerPreset);
	}

	public void UpdateCustomPresetInfo(MotorOutlookPlayerPresetPb playerPreset)
	{
		RepeatedField<MotorOutlookPresetPlanPb> plan = playerPreset.Plan;
		if (plan == null)
		{
			return;
		}
		foreach (MotorOutlookPresetPlanPb item in plan)
		{
			UpdateSingleCustomPresetInfo(item);
		}
	}

	public void RemoveSingleCustomPresetInfo(int presetId)
	{
		CustomPresetDataList.RemoveAll((MotorcycleDiyPresetData preset) => preset.CustomId == presetId);
	}

	public void UpdateSingleCustomPresetInfo(MotorOutlookPresetPlanPb presetPlan)
	{
		int customPresetId = presetPlan.Id;
		MotorcycleDiyPresetData motorcycleDiyPresetData = CustomPresetDataList.Find((MotorcycleDiyPresetData motorcycleDiyPresetData2) => motorcycleDiyPresetData2.CustomId == customPresetId);
		if (motorcycleDiyPresetData == null)
		{
			motorcycleDiyPresetData = new MotorcycleDiyPresetData
			{
				CustomId = customPresetId
			};
			CustomPresetDataList.Add(motorcycleDiyPresetData);
		}
		motorcycleDiyPresetData.Name = presetPlan.Name ?? string.Empty;
		MotorOutlookEquippedPb preset = presetPlan.Preset;
		if (preset != null)
		{
			motorcycleDiyPresetData.SkinId = preset.SkinEquipped;
			motorcycleDiyPresetData.StickerIds = ToIntArrayOrEmpty(preset.StickerEquipped);
			motorcycleDiyPresetData.DecorateIds = ToIntArrayOrEmpty(preset.DecorationsEquipped);
			motorcycleDiyPresetData.FrameId = preset.FrameEquipped;
		}
	}

	public void UpdateMotorCanUseOutlookInfo(MotorOutlookRegionInfoNotify message)
	{
		if (message == null || message.MotorOutlookRegion == null)
		{
			return;
		}
		MotorOutlookRegionPb motorOutlookRegion = message.MotorOutlookRegion;
		CurCanUseFrameIds = new List<int>();
		CurCanUseStickerIds = new List<int>();
		CurCanUseDecorationsIds = new List<int>();
		if (motorOutlookRegion.MotorFrame != null)
		{
			foreach (MotorOutlookIdTimePairPb item in motorOutlookRegion.MotorFrame)
			{
				CurCanUseFrameIds.Add(item.Id);
				CanUseIdsTimeStamp[item.Id] = item.OpenTime;
			}
		}
		if (motorOutlookRegion.MotorSticker != null)
		{
			foreach (MotorOutlookIdTimePairPb item2 in motorOutlookRegion.MotorSticker)
			{
				CurCanUseStickerIds.Add(item2.Id);
				CanUseIdsTimeStamp[item2.Id] = item2.OpenTime;
			}
		}
		if (motorOutlookRegion.MotorDecoration == null)
		{
			return;
		}
		foreach (MotorOutlookIdTimePairPb item3 in motorOutlookRegion.MotorDecoration)
		{
			CurCanUseDecorationsIds.Add(item3.Id);
			CanUseIdsTimeStamp[item3.Id] = item3.OpenTime;
		}
	}

	private void UpdateSceneInUse(int? sceneInUse)
	{
		if (sceneInUse.HasValue && sceneInUse.Value > 0)
		{
			CurSceneId = sceneInUse.Value;
		}
	}

	public void UpdateMotorOutlookInfo(MotorOutlookInfoResponse message)
	{
		if (message != null && message.MotorOutlook != null)
		{
			MotorOutlookPb motorOutlook = message.MotorOutlook;
			MotorOutlookOwnedPb motorOutlookOwned = motorOutlook.MotorOutlookOwned;
			MotorOutlookEquippedPb motorOutlookEquipped = motorOutlook.MotorOutlookEquipped;
			MotorOutlookPlayerPresetPb motorOutlookPreset = motorOutlook.MotorOutlookPreset;
			RepeatedField<MotorOutlookEquippedPb> latestMotorSkinSuit = motorOutlook.LatestMotorSkinSuit;
			if (motorOutlookOwned != null)
			{
				InitRedDotInfo();
				UpdateOwnedOutlookInfo(motorOutlookOwned);
			}
			if (motorOutlookEquipped != null)
			{
				UpdateEquippedOutlookInfo(motorOutlookEquipped);
			}
			if (motorOutlookPreset != null)
			{
				InitCustomPresetInfo(motorOutlookPreset);
			}
			if (latestMotorSkinSuit != null)
			{
				UpdateSkinSuitInfo((IList<MotorOutlookEquippedPb>)latestMotorSkinSuit);
			}
			UpdateSceneInUse(motorOutlook.SceneInUse);
		}
	}

	public void AddMotorOutlookInfo(MotorOutlookAddNotify message)
	{
		if (message == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (message.MotorSkin != null)
		{
			foreach (int item in message.MotorSkin)
			{
				if (IsRegionItemInOpenTime(item))
				{
					dictionary[item] = 1;
				}
			}
		}
		if (message.MotorSticker != null)
		{
			foreach (int item2 in message.MotorSticker)
			{
				if (IsRegionItemInOpenTime(item2))
				{
					dictionary[item2] = 1;
				}
			}
		}
		if (message.MotorFrame != null)
		{
			foreach (int item3 in message.MotorFrame)
			{
				if (IsRegionItemInOpenTime(item3))
				{
					dictionary[item3] = 1;
				}
			}
		}
		if (message.MotorDecoration != null)
		{
			foreach (int item4 in message.MotorDecoration)
			{
				if (IsRegionItemInOpenTime(item4))
				{
					dictionary[item4] = 1;
				}
			}
		}
		AddMotorOutlookItemList(dictionary);
		InitRedDotInfo();
		UpdateRedDotInfo((IList<int>?)message.MotorSkin, (IList<int>?)message.MotorSticker, (IList<int>?)message.MotorFrame, (IList<int>?)message.MotorDecoration);
	}

	public void UpdateMotorOutlookOwnedChange(MotorOutlookOwnedChangeNotify message)
	{
		MotorOutlookOwnedPb motorOutlookOwned = message.MotorOutlookOwned;
		if (motorOutlookOwned != null)
		{
			UpdateOwnedOutlookInfo(motorOutlookOwned);
		}
	}

	public void UpdateMotorOutlookEquippedChange(MotorOutlookEquippedChangeNotify message)
	{
		MotorOutlookEquippedPb motorOutlookEquipped = message.MotorOutlookEquipped;
		if (motorOutlookEquipped != null)
		{
			UpdateEquippedOutlookInfo(motorOutlookEquipped);
		}
		RepeatedField<MotorOutlookEquippedPb> latestMotorSkinSuit = message.LatestMotorSkinSuit;
		if (latestMotorSkinSuit != null)
		{
			UpdateSkinSuitInfo((IList<MotorOutlookEquippedPb>)latestMotorSkinSuit);
		}
	}

	public void UpdateMotorOutlookFullChange(MotorOutlookFullChangeNotify message)
	{
		MotorOutlookPb motorOutlook = message.MotorOutlook;
		if (motorOutlook != null)
		{
			if (motorOutlook.MotorOutlookEquipped != null)
			{
				UpdateEquippedOutlookInfo(motorOutlook.MotorOutlookEquipped);
			}
			if (motorOutlook.MotorOutlookOwned != null)
			{
				UpdateOwnedOutlookInfo(motorOutlook.MotorOutlookOwned);
			}
			if (motorOutlook.MotorOutlookPreset != null)
			{
				InitCustomPresetInfo(motorOutlook.MotorOutlookPreset);
			}
			if (motorOutlook.LatestMotorSkinSuit != null)
			{
				UpdateSkinSuitInfo((IList<MotorOutlookEquippedPb>)motorOutlook.LatestMotorSkinSuit);
			}
			UpdateSceneInUse(motorOutlook.SceneInUse);
		}
	}

	public List<UiDynamicTab> GetMotorDiyTabList(EUiViewName viewName)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(viewName);
		int count = viewTabList.Count;
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		for (int i = 0; i < count; i++)
		{
			UiDynamicTab item = viewTabList[i];
			if (FunctionModel.Instance.IsOpen(item.FunctionId))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int GetDefaultFrameId()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (DefaultFrameId == 0)
		{
			foreach (int ownedFrameId in OwnedFrameIds)
			{
				Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(ownedFrameId);
				if (motorFrameConfig.HasValue)
				{
					MotorFrame value = motorFrameConfig.Value;
					if (value.DefaultFlag)
					{
						DefaultFrameId = ownedFrameId;
						break;
					}
				}
			}
		}
		return DefaultFrameId;
	}

	public List<int> GetDefaultStickerIdList()
	{
		List<int> list = new List<int>();
		int[] mOTORCYCLE_DIY_STICKER_PART = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART;
		for (int i = 0; i < mOTORCYCLE_DIY_STICKER_PART.Length; i++)
		{
			_ = mOTORCYCLE_DIY_STICKER_PART[i];
			list.Add(0);
		}
		return list;
	}

	public List<int> GetDefaultDecorationIdList()
	{
		List<int> list = new List<int>();
		int[] mOTORCYCLE_DIY_DECORATION_PART = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART;
		for (int i = 0; i < mOTORCYCLE_DIY_DECORATION_PART.Length; i++)
		{
			_ = mOTORCYCLE_DIY_DECORATION_PART[i];
			list.Add(0);
		}
		return list;
	}

	public List<MotorcycleDiyPresetData> GetAllPresetDataList(bool isCustom = false)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyPresetData> list = new List<MotorcycleDiyPresetData>();
		if (isCustom)
		{
			list.AddRange(CustomPresetDataList);
		}
		else
		{
			foreach (MotorLoadProject allMotorPreset in MotorDiyConfig.Instance.GetAllMotorPresetList())
			{
				MotorLoadProject current = allMotorPreset;
				if (!current.Show)
				{
					continue;
				}
				int frame = current.Frame;
				List<int> list2 = new List<int>(current.GetStickerArray() ?? Array.Empty<int>());
				List<int> list3 = new List<int>(current.GetDecorationsArray() ?? Array.Empty<int>());
				if (list2.Count == 0)
				{
					list2 = GetDefaultStickerIdList();
				}
				if (list3.Count == 0)
				{
					list3 = GetDefaultDecorationIdList();
				}
				if (!HasFrame(frame))
				{
					continue;
				}
				bool flag = true;
				foreach (int item in list2)
				{
					if (!HasSticker(item))
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
				bool flag2 = true;
				foreach (int item2 in list3)
				{
					if (!HasDecoration(item2))
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					MotorcycleDiyPresetData motorcycleDiyPresetData = new MotorcycleDiyPresetData();
					motorcycleDiyPresetData.OfficialId = current.Id;
					motorcycleDiyPresetData.CustomId = 0;
					motorcycleDiyPresetData.Name = ConfigMultiTextLang.GetLocalTextNew(current.Name, (string)null) ?? string.Empty;
					motorcycleDiyPresetData.StickerIds = list2.ToArray();
					motorcycleDiyPresetData.DecorateIds = list3.ToArray();
					motorcycleDiyPresetData.FrameId = frame;
					list.Add(motorcycleDiyPresetData);
				}
			}
		}
		return list;
	}

	public EOutLookState GetItemState(EOutlookType outlookType, int itemId)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		int num = 0;
		ICollection<int> collection = new List<int>();
		List<int> list2 = new List<int>();
		Func<int, bool> func = (int id) => false;
		switch (outlookType)
		{
		case EOutlookType.Sticker:
			list = CurCanUseStickerIds;
			collection = CurUsingStickerDict.Values;
			list2 = OwnedStickerIds;
			func = IsBanSticker;
			break;
		case EOutlookType.Decoration:
			list = CurCanUseDecorationsIds;
			collection = CurUsingDecorationDict.Values;
			list2 = OwnedDecorationsIds;
			func = IsBanDecoration;
			break;
		case EOutlookType.Frame:
			list = CurCanUseFrameIds;
			num = CurFrameId;
			list2 = OwnedFrameIds;
			func = IsBanFrame;
			break;
		}
		if (outlookType == EOutlookType.Frame)
		{
			Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(itemId);
			if (motorFrameConfig.HasValue)
			{
				MotorFrame value = motorFrameConfig.Value;
				if (!value.Show)
				{
					return EOutLookState.IsHide;
				}
			}
		}
		if (!list.Contains(itemId) || !IsRegionItemInOpenTime(itemId))
		{
			return EOutLookState.IsHide;
		}
		if (func(itemId))
		{
			return EOutLookState.IsBan;
		}
		if (collection.Contains(itemId) || num == itemId)
		{
			return EOutLookState.IsEquipped;
		}
		if (!list2.Contains(itemId))
		{
			return EOutLookState.IsLock;
		}
		return EOutLookState.CanEquipped;
	}

	public void CollectRedDotOnViewOpen(EOutlookType outlookType, int? part = null)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		RedDotOnViewOpenCache.Clear();
		List<int> list = new List<int>();
		switch (outlookType)
		{
		case EOutlookType.Frame:
			list = OwnedFrameIds;
			break;
		case EOutlookType.Sticker:
			foreach (int ownedStickerId in OwnedStickerIds)
			{
				Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(ownedStickerId);
				if (motorStickerConfig.HasValue)
				{
					MotorSticker value2 = motorStickerConfig.Value;
					if (value2.PartId == part)
					{
						list.Add(ownedStickerId);
					}
				}
			}
			break;
		case EOutlookType.Decoration:
			foreach (int ownedDecorationsId in OwnedDecorationsIds)
			{
				Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(ownedDecorationsId);
				if (motorDecorationConfig.HasValue)
				{
					MotorDecorations value = motorDecorationConfig.Value;
					if (value.PartId == part)
					{
						list.Add(ownedDecorationsId);
					}
				}
			}
			break;
		}
		foreach (int item in list)
		{
			if (RedDotCache.Has(item))
			{
				RedDotOnViewOpenCache.Add(item);
				RedDotCache.Remove(item);
			}
		}
		EventSystem.Instance.Emit(EEventName.MotorDiyInfoRedDotUpdate);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	public void CheckRedDotForAnyItem(int itemId)
	{
		if (RedDotCache.Has(itemId))
		{
			RedDotCache.Remove(itemId);
			EventSystem.Instance.Emit(EEventName.MotorDiyInfoRedDotUpdate);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
	}

	public bool CheckRedDotInViewOpenCache(int id)
	{
		return RedDotOnViewOpenCache.Contains(id);
	}

	public void RemoveRedDotInViewOpenCache(int id)
	{
		RedDotOnViewOpenCache.Remove(id);
	}

	private IMotorDiyItemGroupConfigInfo GetItemGroupConfigInfo(EOutlookType outlookType, int itemId)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		MotorDiyItemGroupConfigInfo motorDiyItemGroupConfigInfo = new MotorDiyItemGroupConfigInfo();
		if (itemId == 0)
		{
			return motorDiyItemGroupConfigInfo;
		}
		switch (outlookType)
		{
		case EOutlookType.Sticker:
		{
			Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(itemId);
			if (motorStickerConfig.HasValue)
			{
				MotorSticker value2 = motorStickerConfig.Value;
				motorDiyItemGroupConfigInfo.GroupId = value2.GroupId;
				value2 = motorStickerConfig.Value;
				motorDiyItemGroupConfigInfo.PartId = value2.PartId;
			}
			break;
		}
		case EOutlookType.Decoration:
		{
			Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(itemId);
			if (motorDecorationConfig.HasValue)
			{
				MotorDecorations value3 = motorDecorationConfig.Value;
				motorDiyItemGroupConfigInfo.GroupId = value3.GroupId;
				value3 = motorDecorationConfig.Value;
				motorDiyItemGroupConfigInfo.PartId = value3.PartId;
			}
			break;
		}
		case EOutlookType.Frame:
		{
			Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(itemId);
			if (motorFrameConfig.HasValue)
			{
				MotorFrame value = motorFrameConfig.Value;
				motorDiyItemGroupConfigInfo.GroupId = value.GroupId;
			}
			break;
		}
		}
		return motorDiyItemGroupConfigInfo;
	}

	private bool CheckIsBan(EOutlookType outlookType, int itemId)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		IMotorDiyItemGroupConfigInfo itemGroupConfigInfo = GetItemGroupConfigInfo(outlookType, itemId);
		int? groupId = itemGroupConfigInfo.GroupId;
		int? targetPartId = itemGroupConfigInfo.PartId;
		if (!groupId.HasValue)
		{
			return false;
		}
		Nullable motorComponentGroupConfig = MotorDiyConfig.Instance.GetMotorComponentGroupConfig(groupId.Value);
		int[] conflictGroupIds;
		if (motorComponentGroupConfig.HasValue)
		{
			MotorComponentGroup value = motorComponentGroupConfig.Value;
			if (value.GetConflictGroupArray() != null)
			{
				value = motorComponentGroupConfig.Value;
				if (value.GetConflictGroupArray().Length != 0)
				{
					value = motorComponentGroupConfig.Value;
					conflictGroupIds = value.GetConflictGroupArray();
					foreach (KeyValuePair<EStickerParts, int> item in SelectedStickerDict)
					{
						if (isConflict(EOutlookType.Sticker, item.Value, (int)item.Key))
						{
							return true;
						}
					}
					foreach (KeyValuePair<EDecorationParts, int> item2 in SelectedDecorationDict)
					{
						if (isConflict(EOutlookType.Decoration, item2.Value, (int)item2.Key))
						{
							return true;
						}
					}
					if (isConflict(EOutlookType.Frame, SelectedFrameId))
					{
						return true;
					}
					return false;
				}
			}
		}
		return false;
		bool isConflict(EOutlookType type, int id, int? part = null)
		{
			if (id == 0 || (type == outlookType && part == targetPartId))
			{
				return false;
			}
			int? groupId2 = GetItemGroupConfigInfo(type, id).GroupId;
			if (groupId2.HasValue)
			{
				return Array.IndexOf(conflictGroupIds, groupId2.Value) >= 0;
			}
			return false;
		}
	}

	public (string, string)? GetBanTips(EOutlookType outlookType, int itemId)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		IMotorDiyItemGroupConfigInfo itemGroupConfigInfo = GetItemGroupConfigInfo(outlookType, itemId);
		int? groupId = itemGroupConfigInfo.GroupId;
		int? targetPartId = itemGroupConfigInfo.PartId;
		if (!groupId.HasValue)
		{
			return null;
		}
		Nullable motorComponentGroupConfig = MotorDiyConfig.Instance.GetMotorComponentGroupConfig(groupId.Value);
		int[] conflictGroupIds;
		string banItemName;
		List<int> addedGroupIds;
		if (motorComponentGroupConfig.HasValue)
		{
			MotorComponentGroup value = motorComponentGroupConfig.Value;
			if (value.GetConflictGroupArray() != null)
			{
				value = motorComponentGroupConfig.Value;
				if (value.GetConflictGroupArray().Length != 0)
				{
					value = motorComponentGroupConfig.Value;
					conflictGroupIds = value.GetConflictGroupArray();
					string text = "";
					banItemName = "";
					text = getItemName(outlookType, itemId);
					addedGroupIds = new List<int> { groupId.Value };
					foreach (KeyValuePair<EStickerParts, int> item in SelectedStickerDict)
					{
						checkAndAdd(EOutlookType.Sticker, item.Value, (int)item.Key);
					}
					foreach (KeyValuePair<EDecorationParts, int> item2 in SelectedDecorationDict)
					{
						checkAndAdd(EOutlookType.Decoration, item2.Value, (int)item2.Key);
					}
					checkAndAdd(EOutlookType.Frame, SelectedFrameId);
					return (text, banItemName);
				}
			}
		}
		return null;
		void checkAndAdd(EOutlookType type, int id, int? part = null)
		{
			if (id != 0 && (type != outlookType || part != targetPartId))
			{
				IMotorDiyItemGroupConfigInfo itemGroupConfigInfo2 = GetItemGroupConfigInfo(type, id);
				if (itemGroupConfigInfo2.GroupId.HasValue && Array.IndexOf(conflictGroupIds, itemGroupConfigInfo2.GroupId.Value) >= 0 && !addedGroupIds.Contains(itemGroupConfigInfo2.GroupId.Value))
				{
					addedGroupIds.Add(itemGroupConfigInfo2.GroupId.Value);
					string text2 = getItemName(type, id);
					if (text2.Length > 0)
					{
						banItemName = text2;
					}
				}
			}
		}
		static string getItemName(EOutlookType type, int id)
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			string text2 = "";
			switch (type)
			{
			case EOutlookType.Sticker:
			{
				Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(id);
				string text5;
				if (!motorStickerConfig.HasValue)
				{
					text5 = "";
				}
				else
				{
					MotorSticker value4 = motorStickerConfig.Value;
					text5 = value4.Title;
				}
				text2 = text5;
				break;
			}
			case EOutlookType.Decoration:
			{
				Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(id);
				string text4;
				if (!motorDecorationConfig.HasValue)
				{
					text4 = "";
				}
				else
				{
					MotorDecorations value3 = motorDecorationConfig.Value;
					text4 = value3.Title;
				}
				text2 = text4;
				break;
			}
			case EOutlookType.Frame:
			{
				Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(id);
				string text3;
				if (!motorFrameConfig.HasValue)
				{
					text3 = "";
				}
				else
				{
					MotorFrame value2 = motorFrameConfig.Value;
					text3 = value2.Title;
				}
				text2 = text3;
				break;
			}
			}
			return ConfigMultiTextLang.GetLocalTextNew(text2, (string)null) ?? "";
		}
	}

	public List<int> GetSelectedItemIdList(EOutlookType outlookType, bool checkHasItem = false)
	{
		List<int> list = new List<int>();
		int[] array = Array.Empty<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		Func<int, bool> func = (int id) => false;
		switch (outlookType)
		{
		case EOutlookType.Sticker:
			array = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART;
			dictionary = new Dictionary<int, int>(SelectedStickerDict.Count);
			foreach (KeyValuePair<EStickerParts, int> item in SelectedStickerDict)
			{
				dictionary[(int)item.Key] = item.Value;
			}
			dictionary2 = new Dictionary<int, int>(CurUsingStickerDict.Count);
			foreach (KeyValuePair<EStickerParts, int> item2 in CurUsingStickerDict)
			{
				dictionary2[(int)item2.Key] = item2.Value;
			}
			func = HasSticker;
			break;
		case EOutlookType.Decoration:
			array = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART;
			dictionary = new Dictionary<int, int>(SelectedDecorationDict.Count);
			foreach (KeyValuePair<EDecorationParts, int> item3 in SelectedDecorationDict)
			{
				dictionary[(int)item3.Key] = item3.Value;
			}
			dictionary2 = new Dictionary<int, int>(CurUsingDecorationDict.Count);
			foreach (KeyValuePair<EDecorationParts, int> item4 in CurUsingDecorationDict)
			{
				dictionary2[(int)item4.Key] = item4.Value;
			}
			func = HasDecoration;
			break;
		}
		int[] array2 = array;
		foreach (int key in array2)
		{
			int valueOrDefault = dictionary.GetValueOrDefault(key, 0);
			if (checkHasItem)
			{
				if (func(valueOrDefault))
				{
					list.Add(valueOrDefault);
					continue;
				}
				int valueOrDefault2 = dictionary2.GetValueOrDefault(key, 0);
				list.Add(valueOrDefault2);
			}
			else
			{
				list.Add(valueOrDefault);
			}
		}
		return list;
	}

	private List<int> GetEquippedItemIdList(EOutlookType outlookType)
	{
		List<int> list = new List<int>();
		int[] array = Array.Empty<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		switch (outlookType)
		{
		case EOutlookType.Sticker:
			array = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART;
			dictionary = new Dictionary<int, int>(CurUsingStickerDict.Count);
			foreach (KeyValuePair<EStickerParts, int> item2 in CurUsingStickerDict)
			{
				dictionary[(int)item2.Key] = item2.Value;
			}
			break;
		case EOutlookType.Decoration:
			array = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART;
			dictionary = new Dictionary<int, int>(CurUsingDecorationDict.Count);
			foreach (KeyValuePair<EDecorationParts, int> item3 in CurUsingDecorationDict)
			{
				dictionary[(int)item3.Key] = item3.Value;
			}
			break;
		}
		int[] array2 = array;
		foreach (int key in array2)
		{
			int item = (dictionary.ContainsKey(key) ? dictionary[key] : 0);
			list.Add(item);
		}
		return list;
	}

	public int GetSelectedItemId(EOutlookType outlookType, int? part = null)
	{
		int result = 0;
		switch (outlookType)
		{
		case EOutlookType.Sticker:
			result = ((part.HasValue && SelectedStickerDict.ContainsKey((EStickerParts)part.Value)) ? SelectedStickerDict[(EStickerParts)part.Value] : 0);
			break;
		case EOutlookType.Decoration:
			result = ((part.HasValue && SelectedDecorationDict.ContainsKey((EDecorationParts)part.Value)) ? SelectedDecorationDict[(EDecorationParts)part.Value] : 0);
			break;
		case EOutlookType.Frame:
			result = SelectedFrameId;
			break;
		}
		return result;
	}

	public int GetEquippedItemId(EOutlookType outlookType, int part)
	{
		int result = 0;
		switch (outlookType)
		{
		case EOutlookType.Sticker:
			result = (CurUsingStickerDict.ContainsKey((EStickerParts)part) ? CurUsingStickerDict[(EStickerParts)part] : 0);
			break;
		case EOutlookType.Decoration:
			result = (CurUsingDecorationDict.ContainsKey((EDecorationParts)part) ? CurUsingDecorationDict[(EDecorationParts)part] : 0);
			break;
		}
		return result;
	}

	public void ResetSelectedItemInfo()
	{
		SelectedStickerDict.Clear();
		SelectedDecorationDict.Clear();
		foreach (KeyValuePair<EStickerParts, int> item in CurUsingStickerDict)
		{
			SelectedStickerDict[item.Key] = item.Value;
		}
		foreach (KeyValuePair<EDecorationParts, int> item2 in CurUsingDecorationDict)
		{
			SelectedDecorationDict[item2.Key] = item2.Value;
		}
		SelectedFrameId = CurFrameId;
	}

	public bool RedDotHasNewItemByAnyPart(EOutlookType outlookType)
	{
		int[] array = Array.Empty<int>();
		switch (outlookType)
		{
		case EOutlookType.Sticker:
			array = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART;
			break;
		case EOutlookType.Decoration:
			array = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART;
			break;
		}
		int[] array2 = array;
		foreach (int part in array2)
		{
			if (RedDotHasNewItemByPart(outlookType, part))
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotHasNewItemByPart(EOutlookType outlookType, int part)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		Func<int, bool> func = (int id) => false;
		switch (outlookType)
		{
		case EOutlookType.Sticker:
			list = CurCanUseStickerIds;
			func = HasSticker;
			break;
		case EOutlookType.Decoration:
			list = CurCanUseDecorationsIds;
			func = HasDecoration;
			break;
		}
		foreach (int item in list)
		{
			int? num = null;
			switch (outlookType)
			{
			case EOutlookType.Sticker:
			{
				Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(item);
				if (motorStickerConfig.HasValue)
				{
					MotorSticker valueOrDefault2 = motorStickerConfig.GetValueOrDefault();
					num = valueOrDefault2.PartId;
				}
				break;
			}
			case EOutlookType.Decoration:
			{
				Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(item);
				if (motorDecorationConfig.HasValue)
				{
					MotorDecorations valueOrDefault = motorDecorationConfig.GetValueOrDefault();
					num = valueOrDefault.PartId;
				}
				break;
			}
			}
			EOutLookState itemState = GetItemState(outlookType, item);
			bool num2 = num.HasValue && num.Value == part;
			bool flag = func(item);
			bool flag2 = itemState == EOutLookState.CanEquipped || itemState == EOutLookState.IsEquipped;
			if ((num2 & flag & flag2) && RedDotHasNewItem(item))
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetCanUseStickerIdsInRegion()
	{
		return CurCanUseStickerIds.FindAll((int id) => !LinkedItemConfig.Instance.ShouldHide(id, HasSticker(id)));
	}

	public List<int> GetCanUseFrameIdsInRegion()
	{
		return CurCanUseFrameIds;
	}

	public List<int> GetCanUseDecorationsIdsInRegion()
	{
		return CurCanUseDecorationsIds;
	}

	public bool IsRegionItemInOpenTime(int itemId)
	{
		long num = (CanUseIdsTimeStamp.TryGetValue(itemId, out var value) ? value : 0);
		return (long)TimeUtil.Instance.GetServerTime() >= num;
	}

	public int GetEquippedSkinId()
	{
		return CurSkinId;
	}

	public int GetCurrentSceneId()
	{
		return CurSceneId;
	}

	public void SetCurrentSceneId(int sceneId)
	{
		CurSceneId = sceneId;
	}

	public List<int> GetMotorSceneIdList()
	{
		return SceneIdList;
	}

	public bool HasScene(int sceneId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (sceneId <= 0)
		{
			return false;
		}
		if (sceneId == DefaultSceneId)
		{
			return true;
		}
		Nullable motorSceneConfig = MotorDiyConfig.Instance.GetMotorSceneConfig(sceneId);
		if (!motorSceneConfig.HasValue)
		{
			return false;
		}
		InventoryModel instance = InventoryModel.Instance;
		MotorScene value = motorSceneConfig.Value;
		return instance.GetItemCountByConfigId(value.UnlockItem) > 0;
	}

	public bool RedDotHasNewScene(int sceneId)
	{
		if (sceneId == DefaultSceneId)
		{
			return false;
		}
		if (!HasScene(sceneId))
		{
			return false;
		}
		TryInitSceneRedDotInfo();
		if (SceneRedDotCache != null)
		{
			return !SceneRedDotCache.Has(sceneId);
		}
		return true;
	}

	public bool RedDotHasAnyNewScene()
	{
		foreach (int sceneId in SceneIdList)
		{
			if (RedDotHasNewScene(sceneId))
			{
				return true;
			}
		}
		return false;
	}

	public void RecordHadCheckNewScene(int sceneId)
	{
		if (sceneId != DefaultSceneId && HasScene(sceneId))
		{
			TryInitSceneRedDotInfo();
			SceneRedDotCache?.Add(sceneId);
			EventSystem.Instance.Emit(EEventName.MotorDiySceneItemUpdate);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
	}

	public bool IsSceneItemId(int itemId)
	{
		return SceneItemIdSet.Contains(itemId);
	}

	public bool IsEquipDefaultSkin()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (CurSkinId <= 0)
		{
			return false;
		}
		bool result = false;
		Nullable motorSkinConfig = MotorDiyConfig.Instance.GetMotorSkinConfig(CurSkinId);
		if (motorSkinConfig.HasValue)
		{
			MotorSkin value = motorSkinConfig.Value;
			if (value.DefaultFlag)
			{
				result = true;
			}
		}
		return result;
	}

	public bool IsEquippedSkinEditable()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorSkinConfig = MotorDiyConfig.Instance.GetMotorSkinConfig(CurSkinId);
		if (motorSkinConfig.HasValue)
		{
			MotorSkin value = motorSkinConfig.Value;
			return value.Editable;
		}
		return false;
	}

	public MotorcycleDiySkinEquipRecord? GetSkinSuitRecord(int skinId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (SkinSuitDict.TryGetValue(skinId, out MotorcycleDiySkinEquipRecord value))
		{
			return value;
		}
		Nullable motorSkinConfig = MotorDiyConfig.Instance.GetMotorSkinConfig(skinId);
		if (!motorSkinConfig.HasValue)
		{
			return null;
		}
		MotorcycleDiySkinEquipRecord motorcycleDiySkinEquipRecord = new MotorcycleDiySkinEquipRecord();
		MotorSkin value2 = motorSkinConfig.Value;
		motorcycleDiySkinEquipRecord.FrameId = value2.BindFrame;
		value2 = motorSkinConfig.Value;
		motorcycleDiySkinEquipRecord.StickerIds = value2.BindSticker();
		value2 = motorSkinConfig.Value;
		motorcycleDiySkinEquipRecord.DecorateIds = value2.BindDecorations();
		value = motorcycleDiySkinEquipRecord;
		SkinSuitDict[skinId] = value;
		return value;
	}

	public bool HasSkin(int skinId)
	{
		return OwnedSkinIds.Contains(skinId);
	}

	public EOutLookState GetFrameState(int frameId)
	{
		return GetItemState(EOutlookType.Frame, frameId);
	}

	public int GetSelectedFrameId()
	{
		return SelectedFrameId;
	}

	public int GetEquippedFrameId()
	{
		return CurFrameId;
	}

	public void SetSelectFrame(int frameId)
	{
		SelectedFrameId = frameId;
	}

	public bool HasFrame(int frameId)
	{
		return OwnedFrameIds.Contains(frameId);
	}

	public bool IsBanFrame(int frameId)
	{
		return CheckIsBan(EOutlookType.Frame, frameId);
	}

	public bool IsEquipFrameLockedByPlayer()
	{
		BaseTagComponent component = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseTagComponent>();
		bool flag = component.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.驾驶期间"]);
		bool flag2 = component.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.下车"]) || component.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.退场技"]);
		return flag | flag2;
	}

	public EOutLookState GetStickerState(int stickerId)
	{
		return GetItemState(EOutlookType.Sticker, stickerId);
	}

	public List<int> GetSelectedStickerIdList(bool checkHasSticker = false)
	{
		return GetSelectedItemIdList(EOutlookType.Sticker, checkHasSticker);
	}

	public int GetSelectedStickerId(int stickerPart)
	{
		if (!SelectedStickerDict.ContainsKey((EStickerParts)stickerPart))
		{
			return 0;
		}
		return SelectedStickerDict[(EStickerParts)stickerPart];
	}

	public List<int> GetEquippedStickerIdList()
	{
		return GetEquippedItemIdList(EOutlookType.Sticker);
	}

	public int GetEquippedStickerId(int stickerPart)
	{
		if (!CurUsingStickerDict.ContainsKey((EStickerParts)stickerPart))
		{
			return 0;
		}
		return CurUsingStickerDict[(EStickerParts)stickerPart];
	}

	public void SetSelectStickerInfo(int stickerPart, int stickerId)
	{
		SelectedStickerDict[(EStickerParts)stickerPart] = stickerId;
	}

	public bool IsEquipDefaultSticker(int stickerPart)
	{
		if (CurUsingStickerDict.ContainsKey((EStickerParts)stickerPart))
		{
			return CurUsingStickerDict[(EStickerParts)stickerPart] == 0;
		}
		return false;
	}

	public bool IsBanSticker(int stickerId)
	{
		return CheckIsBan(EOutlookType.Sticker, stickerId);
	}

	public bool HasSticker(int stickerId)
	{
		if (stickerId > 0)
		{
			return OwnedStickerIds.Contains(stickerId);
		}
		return true;
	}

	public EOutLookState GetDecorationState(int decorationId)
	{
		return GetItemState(EOutlookType.Decoration, decorationId);
	}

	public List<int> GetSelectedDecorationIdList(bool checkHasDecoration = false)
	{
		return GetSelectedItemIdList(EOutlookType.Decoration, checkHasDecoration);
	}

	public int GetSelectedDecorationId(int decorationPart)
	{
		if (!SelectedDecorationDict.ContainsKey((EDecorationParts)decorationPart))
		{
			return 0;
		}
		return SelectedDecorationDict[(EDecorationParts)decorationPart];
	}

	public List<int> GetEquippedDecorationIdList()
	{
		return GetEquippedItemIdList(EOutlookType.Decoration);
	}

	public int GetEquippedDecorationId(int decorationPart)
	{
		if (!CurUsingDecorationDict.ContainsKey((EDecorationParts)decorationPart))
		{
			return 0;
		}
		return CurUsingDecorationDict[(EDecorationParts)decorationPart];
	}

	public void SetSelectDecorationInfo(int decorationPart, int decorationId)
	{
		SelectedDecorationDict[(EDecorationParts)decorationPart] = decorationId;
	}

	public bool IsEquipDefaultDecoration(int decorationPart)
	{
		if (CurUsingDecorationDict.ContainsKey((EDecorationParts)decorationPart))
		{
			return CurUsingDecorationDict[(EDecorationParts)decorationPart] == 0;
		}
		return false;
	}

	public bool IsBanDecoration(int decorationId)
	{
		return CheckIsBan(EOutlookType.Decoration, decorationId);
	}

	public bool HasDecoration(int decorationId)
	{
		if (decorationId > 0)
		{
			return OwnedDecorationsIds.Contains(decorationId);
		}
		return true;
	}

	public bool CanShowDiyPartRedDot()
	{
		return IsEquipDefaultSkin();
	}

	public bool RedDotHasAnyNewItem()
	{
		if (!RedDotHasNewFrame() && !RedDotHasNewStickerByAnyPart() && !RedDotHasNewDecorationByAnyPart())
		{
			return RedDotHasNewSkin();
		}
		return true;
	}

	public bool RedDotHasAnyNewItemVisible()
	{
		if (!CanShowDiyPartRedDot())
		{
			return false;
		}
		return RedDotHasAnyNewItem();
	}

	public bool RedDotForDiyTab()
	{
		if (!RedDotHasAnyNewItemVisible())
		{
			return RedDotHasAnyNewScene();
		}
		return true;
	}

	public bool RedDotHasNewFrameVisible()
	{
		if (CanShowDiyPartRedDot())
		{
			return RedDotHasNewFrame();
		}
		return false;
	}

	public bool RedDotHasNewStickerByAnyPartVisible()
	{
		if (CanShowDiyPartRedDot())
		{
			return RedDotHasNewStickerByAnyPart();
		}
		return false;
	}

	public bool RedDotHasNewDecorationByAnyPartVisible()
	{
		if (CanShowDiyPartRedDot())
		{
			return RedDotHasNewDecorationByAnyPart();
		}
		return false;
	}

	public bool RedDotHasNewFrame()
	{
		foreach (int ownedFrameId in OwnedFrameIds)
		{
			if (RedDotHasNewItem(ownedFrameId))
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotHasNewStickerByAnyPart()
	{
		return RedDotHasNewItemByAnyPart(EOutlookType.Sticker);
	}

	public bool RedDotHasNewStickerByPart(int stickerPart)
	{
		return RedDotHasNewItemByPart(EOutlookType.Sticker, stickerPart);
	}

	public bool RedDotHasNewDecorationByAnyPart()
	{
		return RedDotHasNewItemByAnyPart(EOutlookType.Decoration);
	}

	public bool RedDotHasNewDecorationByPart(int decorationPart)
	{
		return RedDotHasNewItemByPart(EOutlookType.Decoration, decorationPart);
	}

	public bool RedDotHasNewSkin()
	{
		foreach (int ownedSkinId in OwnedSkinIds)
		{
			if (RedDotHasNewItem(ownedSkinId))
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotHasNewItem(int itemId)
	{
		return RedDotCache?.Has(itemId) ?? false;
	}

	public bool RedDotIsPreviewInAnyPart(EOutlookType outlookType)
	{
		int[] array = Array.Empty<int>();
		switch (outlookType)
		{
		case EOutlookType.Sticker:
			array = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART;
			break;
		case EOutlookType.Decoration:
			array = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART;
			break;
		}
		int[] array2 = array;
		foreach (int value in array2)
		{
			if (RedDotIsPreview(outlookType, value))
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotIsPreview(EOutlookType outlookType, int? part = null)
	{
		int selectedItemId = GetSelectedItemId(outlookType, part);
		return GetItemState(outlookType, selectedItemId) == EOutLookState.IsLock;
	}

	private static int[] ToIntArrayOrEmpty(RepeatedField<int>? source)
	{
		if (source == null)
		{
			return Array.Empty<int>();
		}
		int[] array = new int[source.Count];
		source.CopyTo(array, 0);
		return array;
	}

	public static MotorcycleDiyModel GetOrCreateInstance()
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
		_Instance = new MotorcycleDiyModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorcycleDiyModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
