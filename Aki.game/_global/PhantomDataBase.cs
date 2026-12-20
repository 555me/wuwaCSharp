using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using Google.Protobuf.Collections;

public abstract class PhantomDataBase
{
	protected List<PhantomPropInfo> PhantomMainProp = new List<PhantomPropInfo>();

	protected List<PhantomPropInfo> PhantomSubProp = new List<PhantomPropInfo>();

	protected List<PhantomPropInfo> UnAckSubProp = new List<PhantomPropInfo>();

	protected List<int> LockSubPropIndices = new List<int>();

	protected int PhantomLevel;

	protected int PhantomExp;

	protected int ItemId;

	protected int FuncValue;

	protected PhantomPropSlot? SuspendSlot;

	private int IncrId;

	protected int FetterGroupId;

	private int SkinIdInternal;

	private List<PhantomSortStruct>? MainSortCache;

	private List<PhantomSortStruct>? SubSortCache;

	private List<PhantomPropInfo>? MainSortCacheSource;

	private List<PhantomPropInfo>? SubSortCacheSource;

	private Nullable ConfigCache;

	public int SkinId => SkinIdInternal;

	public void SetPhantomLevel(int level)
	{
		PhantomLevel = level;
	}

	public static int GenerateLocalUniqueId(int roleId, int slotIndex)
	{
		return -1 * (roleId * 10) - slotIndex;
	}

	public void SetIncId(int id)
	{
		IncrId = id;
	}

	public int GetPhantomLevel()
	{
		return PhantomLevel;
	}

	public bool GetVisionNoCultivated()
	{
		if (GetPhantomLevel() == 0)
		{
			return GetExp() == 0;
		}
		return false;
	}

	public bool GetVisionIfCanRecovery(bool onlyGold)
	{
		if (onlyGold && GetQuality() < 5)
		{
			return false;
		}
		if (GetVisionNoCultivated())
		{
			return !GetIsLock();
		}
		return false;
	}

	public bool GetVisionIfCanRefine(EVisionRefineRefineType refineType)
	{
		if (GetQuality() < 5)
		{
			return false;
		}
		return refineType switch
		{
			EVisionRefineRefineType.Main => GetVisionNoCultivated(), 
			EVisionRefineRefineType.Sub => GetMaxSubPropCount() == PhantomSubProp.Count, 
			_ => false, 
		};
	}

	public bool IsMax()
	{
		return PhantomLevel >= PhantomBattleController.Instance.GetMaxLevel(IncrId);
	}

	public void SetPhantomExp(int exp)
	{
		PhantomExp = exp;
	}

	public PhantomBattleInstance CurrentPhantomInstance()
	{
		return GetPhantomInstanceWithSkinId();
	}

	public PhantomPropSlot? GetCurrentSuspendSlotData()
	{
		return SuspendSlot;
	}

	public virtual int GetFetterGroupId()
	{
		return FetterGroupId;
	}

	public int GetEatFullExp()
	{
		int value = ConfigCommonParamById.GetIntConfig("PhantomExpReturnRatio").Value;
		return (int)Math.Floor((double)(GetFullExp() * value) / 1000.0);
	}

	public int GetFullExp()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (GetPhantomLevel() == 0)
		{
			return PhantomExp;
		}
		int num = 0;
		for (int i = 1; i <= GetPhantomLevel(); i++)
		{
			int num2 = num;
			PhantomBattleConfig instance = PhantomBattleConfig.Instance;
			PhantomItem value = GetPhantomInstance().PhantomItem.Value;
			num = num2 + instance.GetPhantomLevelExpByGroupIdAndLevel(value.LevelUpGroupId, i);
		}
		return num + PhantomExp;
	}

	public int GetExp()
	{
		return PhantomExp;
	}

	public void UpdateData(PhantomItem data)
	{
		IncrId = data.IncrId;
		FuncValue = data.FuncValue;
		PhantomLevel = data.PhantomLevel;
		PhantomExp = data.PhantomExp;
		PhantomMainProp = new List<PhantomPropInfo>((IEnumerable<PhantomPropInfo>)data.PhantomMainProp);
		PhantomSubProp = new List<PhantomPropInfo>((IEnumerable<PhantomPropInfo>)data.PhantomSubProp);
		FetterGroupId = data.FetterGroupId;
		SkinIdInternal = data.SkinId;
		UnAckSubProp = new List<PhantomPropInfo>((IEnumerable<PhantomPropInfo>)data.UnAckSubProp);
		LockSubPropIndices = new List<int>((IEnumerable<int>)data.LockPropIndex);
	}

	public void SetMainProp(List<PhantomPropInfo> data)
	{
		PhantomMainProp = data;
	}

	public void SetSubProp(List<PhantomPropInfo> data)
	{
		PhantomSubProp = data;
	}

	public int GetIncrId()
	{
		return IncrId;
	}

	public void OnFunctionValueChange(int value)
	{
		FuncValue = value;
	}

	public List<AttrListScrollData> GetSuspendAttributeData()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<PhantomPropInfo> phantomProp = SuspendSlot.PhantomProp;
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		foreach (PhantomPropInfo item in phantomProp)
		{
			PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(item.PhantomPropId);
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item.PhantomPropId);
			bool isRatio = phantomSubPropertyById.AddType == 2;
			double propRatioValue = TipsDataTool.GetPropRatioValue(item.Value, isRatio);
			int propId = phantomSubPropertyById.PropId;
			PropertyIndex value = propertyIndexInfo.Value;
			list.Add(new AttrListScrollData(propId, 0.0, propRatioValue, value.Priority, isRatio, CommonComponentDefine.EAttributeType.PhantomType));
		}
		return list;
	}

	public List<AttrListScrollData>? GetSlotIndexAttributeData(int index, CommonComponentDefine.EAttributeType attributeType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (GetSlotIndexDataEx(index) != null)
		{
			PhantomPropInfo slotIndexDataEx = GetSlotIndexDataEx(index);
			List<AttrListScrollData> list = new List<AttrListScrollData>();
			PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(slotIndexDataEx.PhantomPropId);
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(slotIndexDataEx.PhantomPropId);
			bool isRatio = phantomSubPropertyById.AddType == 2;
			double propRatioValue = TipsDataTool.GetPropRatioValue(slotIndexDataEx.Value, isRatio);
			int propId = phantomSubPropertyById.PropId;
			PropertyIndex value = propertyIndexInfo.Value;
			list.Add(new AttrListScrollData(propId, 0.0, propRatioValue, value.Priority, isRatio, attributeType));
			return list;
		}
		return null;
	}

	public bool IsFunctionValue(InventoryDefine.EItemDataFunctionType functionType)
	{
		return (FuncValue & (1 << (int)functionType)) > 0;
	}

	public bool GetIsLock()
	{
		return IsFunctionValue(InventoryDefine.EItemDataFunctionType.Lock);
	}

	public bool GetIsDeprecated()
	{
		return IsFunctionValue(InventoryDefine.EItemDataFunctionType.Deprecate);
	}

	public int GetEquipRoleId()
	{
		return PhantomBattleModel.Instance.GetPhantomEquipOnRoleId(GetIncrId()).GetValueOrDefault();
	}

	public int GetEquipRoleIndex()
	{
		int equipRoleId = GetEquipRoleId();
		if (equipRoleId > 0)
		{
			List<int> incrIdList = PhantomBattleModel.Instance.GetBattleDataById(equipRoleId).GetIncrIdList();
			if (incrIdList.Contains(GetIncrId()))
			{
				return incrIdList.IndexOf(GetIncrId());
			}
		}
		return -1;
	}

	public string GetNameColor()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		QualityInfo value = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetQualityConfig(GetQuality()).Value;
		return value.DropColor;
	}

	private IReadOnlyList<int> CalculateFinalIncList(int index, int roleId)
	{
		List<int> incrIdList = PhantomBattleModel.Instance.GetBattleDataById(roleId).GetIncrIdList();
		if (index == -1)
		{
			return incrIdList;
		}
		int indexPhantomId = PhantomBattleModel.Instance.GetBattleDataById(roleId).GetIndexPhantomId(index);
		int incrId = GetIncrId();
		if (indexPhantomId == incrId)
		{
			return incrIdList;
		}
		List<int> list = new List<int>(PhantomBattleModel.Instance.GetBattleDataById(roleId).GetIncrIdList());
		if (indexPhantomId == 0)
		{
			if (GetEquipRoleId() == roleId)
			{
				int equipRoleIndex = GetEquipRoleIndex();
				list[equipRoleIndex] = 0;
				list[index] = incrId;
			}
			else
			{
				list[index] = incrId;
			}
		}
		else if (indexPhantomId != incrId)
		{
			if (GetEquipRoleId() == roleId)
			{
				int equipRoleIndex2 = GetEquipRoleIndex();
				list[equipRoleIndex2] = list[index];
				list[index] = incrId;
			}
			else
			{
				list[index] = incrId;
			}
		}
		return list;
	}

	public static Dictionary<int, int>? CalculateFetterByPhantomBattleData(List<PhantomDataBase> phantomBattleData)
	{
		int count = phantomBattleData.Count;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
		for (int i = 0; i < count; i++)
		{
			PhantomDataBase phantomDataBase = phantomBattleData[i];
			if (phantomDataBase == null)
			{
				continue;
			}
			int fetterGroupId = phantomDataBase.GetFetterGroupId();
			if (!dictionary2.TryGetValue(fetterGroupId, out var value))
			{
				value = new List<int>();
			}
			if (!value.Contains(phantomDataBase.GetMonsterId()))
			{
				if (!dictionary.TryGetValue(fetterGroupId, out var value2))
				{
					value2 = 0;
				}
				int value3 = value2 + 1;
				dictionary[fetterGroupId] = value3;
				value.Add(phantomDataBase.GetMonsterId());
			}
			dictionary2[fetterGroupId] = value;
		}
		return dictionary;
	}

	public bool IfEquipSameNameMonsterOnRole(int index, int roleId)
	{
		List<int> list = new List<int>();
		foreach (int item in CalculateFinalIncList(index, roleId))
		{
			PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(item);
			if (phantomDataBase != null)
			{
				list.Add(phantomDataBase.GetMonsterId());
			}
		}
		HashSet<int> hashSet = new HashSet<int>(list);
		return list.Count != hashSet.Count;
	}

	public bool IfEquipOverNeedOnRole(List<VisionFetterData> fetterData)
	{
		if (fetterData.Count <= 0)
		{
			return false;
		}
		VisionFetterData visionFetterData = fetterData[0];
		for (int i = 1; i < fetterData.Count; i++)
		{
			if (fetterData[i].NeedActiveNum > visionFetterData.NeedActiveNum)
			{
				visionFetterData = fetterData[i];
			}
		}
		return visionFetterData.ActiveFetterGroupNum > visionFetterData.NeedActiveNum;
	}

	public List<VisionFetterData> GetPreviewShowFetterList(int index, int roleId)
	{
		List<VisionFetterData> list = new List<VisionFetterData>();
		if (FetterGroupId <= 0)
		{
			return list;
		}
		Dictionary<int, int> fetterGroupFetterDataById = PhantomBattleConfig.Instance.GetFetterGroupFetterDataById(FetterGroupId);
		IReadOnlyList<int> readOnlyList = CalculateFinalIncList(index, roleId);
		VisionFetterData[] roleFetterData = PhantomBattleModel.Instance.GetRoleFetterData(roleId);
		int count = readOnlyList.Count;
		List<PhantomDataBase> list2 = new List<PhantomDataBase>();
		for (int i = 0; i < count; i++)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(readOnlyList[i]);
			if (phantomBattleData != null)
			{
				list2.Add(phantomBattleData);
			}
		}
		Dictionary<int, int> dictionary = CalculateFetterByPhantomBattleData(list2);
		int num = roleFetterData.Length;
		foreach (KeyValuePair<int, int> item in fetterGroupFetterDataById)
		{
			int key = item.Key;
			int value = item.Value;
			VisionFetterData visionFetterData = new VisionFetterData();
			visionFetterData.FetterGroupId = FetterGroupId;
			visionFetterData.FetterId = value;
			visionFetterData.NeedActiveNum = key;
			if (!dictionary.TryGetValue(FetterGroupId, out var value2))
			{
				value2 = 0;
			}
			visionFetterData.ActiveFetterGroupNum = value2;
			visionFetterData.ActiveState = value2 >= key;
			bool flag = value2 >= key;
			bool flag2 = false;
			for (int j = 0; j < num; j++)
			{
				if ((roleFetterData[j].FetterId == value && roleFetterData[j].ActiveState != flag) & flag)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				visionFetterData.NewAdd = true;
			}
			list.Add(visionFetterData);
		}
		return list;
	}

	public List<VisionAttributeVariantTwoData> GetPreviewCurrentShowFetterList()
	{
		return new List<VisionAttributeVariantTwoData>();
	}

	public List<VisionAttributeVariantTwoData> GetShowFetterList(int index, int roleId)
	{
		List<VisionAttributeVariantTwoData> list = new List<VisionAttributeVariantTwoData>();
		int[] addFetterList;
		if (index != -1)
		{
			addFetterList = GetAddFetterList(index, roleId);
			foreach (int fetterId in addFetterList)
			{
				VisionAttributeVariantTwoData visionAttributeVariantTwoData = new VisionAttributeVariantTwoData();
				visionAttributeVariantTwoData.FetterId = fetterId;
				visionAttributeVariantTwoData.State = EFetterCompare.Add;
				list.Add(visionAttributeVariantTwoData);
			}
			addFetterList = GetDelFetterList(index, roleId);
			foreach (int fetterId2 in addFetterList)
			{
				VisionAttributeVariantTwoData visionAttributeVariantTwoData2 = new VisionAttributeVariantTwoData();
				visionAttributeVariantTwoData2.FetterId = fetterId2;
				visionAttributeVariantTwoData2.State = EFetterCompare.Decrease;
				list.Add(visionAttributeVariantTwoData2);
			}
		}
		addFetterList = GetCanActiveFetterList();
		foreach (int fetterId3 in addFetterList)
		{
			if (!CheckFetterInList(list, fetterId3))
			{
				VisionAttributeVariantTwoData visionAttributeVariantTwoData3 = new VisionAttributeVariantTwoData();
				visionAttributeVariantTwoData3.FetterId = fetterId3;
				visionAttributeVariantTwoData3.State = EFetterCompare.Normal;
				list.Add(visionAttributeVariantTwoData3);
			}
		}
		return list;
	}

	private bool CheckFetterInList(List<VisionAttributeVariantTwoData> data, int fetterId)
	{
		for (int num = data.Count - 1; num >= 0; num--)
		{
			if (data[num].FetterId == fetterId)
			{
				return true;
			}
		}
		return false;
	}

	public int[] GetCanActiveFetterList()
	{
		return PhantomBattleModel.Instance.GetTargetCanActiveFettersList(GetIncrId());
	}

	public int[] GetDelFetterList(int index, int roleId)
	{
		return PhantomBattleModel.Instance.GetPreviewFettersDel(this, index, roleId);
	}

	public int[] GetAddFetterList(int index, int roleId)
	{
		return PhantomBattleModel.Instance.GetPreviewFetterAdd(this, index, roleId);
	}

	public PhantomFetterGroup GetFetterGroupConfig()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return PhantomBattleConfig.Instance.GetFetterGroupById(GetFetterGroupId());
	}

	public bool GetIsFetterGroupSpecial()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup fetterGroupConfig = GetFetterGroupConfig();
		return fetterGroupConfig.FetterType == 1;
	}

	public int GetCost()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem config = GetConfig();
		int rarity = config.Rarity;
		PhantomRarity value = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity).Value;
		return value.Cost;
	}

	public Nullable GetRareConfig()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem config = GetConfig();
		int rarity = config.Rarity;
		return PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity);
	}

	public ILevelUpSuccessAttributeData GetNewSubPropSuccessData(List<PhantomPropInfo> pastSubProp)
	{
		int count = pastSubProp.Count;
		int count2 = PhantomSubProp.Count;
		List<AttrListScrollData> subPropShowAttributeList = GetSubPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType);
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		for (int i = count; i < count2; i++)
		{
			subPropShowAttributeList[i].AddValue = subPropShowAttributeList[i].BaseValue;
			subPropShowAttributeList[i].BaseValue = 0.0;
			list.Add(subPropShowAttributeList[i]);
		}
		List<IAttributeInfo> list2 = new List<IAttributeInfo>();
		foreach (AttrListScrollData item in list)
		{
			IAttributeInfo attributeInfo = RoleLevelUpSuccessController.ConvertsAttrListScrollDataToAttributeInfo(item);
			attributeInfo.ShowArrow = false;
			attributeInfo.PreText = null;
			list2.Add(attributeInfo);
		}
		return new LevelUpSuccessAttributeData
		{
			Title = "IdentifySuccess",
			WiderScrollView = false,
			AttributeInfo = list2,
			IsShowArrow = false
		};
	}

	public PhantomPropInfo? GetSlotIndexDataEx(int index)
	{
		List<PhantomPropInfo> phantomSubProp = PhantomSubProp;
		if (phantomSubProp.Count > index)
		{
			return phantomSubProp[index];
		}
		return null;
	}

	public int GetMaxSubPropCount()
	{
		int quality = GetQuality();
		return PhantomBattleConfig.Instance.GetPhantomSlotUnlockLevel(quality).Length;
	}

	public List<VisionSubPropData> GetSubPropIdentifyPreviewData(int currentLevel, int identifyNum)
	{
		List<VisionSubPropData> levelSubPropData = GetLevelSubPropData(currentLevel);
		int num = 0;
		int count = levelSubPropData.Count;
		for (int i = 0; i < count; i++)
		{
			if (levelSubPropData[i].SlotState == EVisionSlotState.UnlockAndNoProp && identifyNum - num > 0)
			{
				levelSubPropData[i].SlotState = EVisionSlotState.PrepareToIdentify;
				num++;
			}
		}
		return levelSubPropData;
	}

	public List<VisionSubPropData> GetLevelSubPropPreviewData(int currentLevel, int targetLevel)
	{
		List<VisionSubPropData> levelSubPropData = GetLevelSubPropData(currentLevel);
		List<VisionSubPropData> levelSubPropData2 = GetLevelSubPropData(targetLevel);
		int count = levelSubPropData2.Count;
		for (int i = 0; i < count; i++)
		{
			if (levelSubPropData2[i].SlotState != EVisionSlotState.Lock && levelSubPropData[i].SlotState == EVisionSlotState.Lock)
			{
				levelSubPropData2[i].SlotState = EVisionSlotState.PreviewUnLock;
			}
		}
		return levelSubPropData2;
	}

	public List<VisionSubPropData> GetEquipmentViewPreviewData()
	{
		List<VisionSubPropData> levelSubPropData = GetLevelSubPropData(GetPhantomLevel());
		int count = levelSubPropData.Count;
		List<VisionSubPropData> list = new List<VisionSubPropData>();
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			if (levelSubPropData[i].SlotState == EVisionSlotState.UnlockAndHaveProp)
			{
				list.Add(levelSubPropData[i]);
			}
			if (levelSubPropData[i].SlotState == EVisionSlotState.UnlockAndNoProp && num == 0)
			{
				list.Add(levelSubPropData[i]);
				num++;
			}
		}
		return list;
	}

	public int GetIdentifyCostItemId()
	{
		return 2;
	}

	public int GetIdentifyCostItemValue()
	{
		return PhantomBattleConfig.Instance.GetQualityIdentifyCost(GetQuality());
	}

	public Dictionary<int, int> GetCurrentIdentifyCost()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		int quality = GetQuality();
		Nullable phantomQualityByItemQuality = PhantomBattleConfig.Instance.GetPhantomQualityByItemQuality(quality);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			PhantomQuality value = phantomQualityByItemQuality.Value;
			if (num2 >= value.IdentifyCostLength)
			{
				break;
			}
			value = phantomQualityByItemQuality.Value;
			Nullable val = value.IdentifyCost(num);
			DicIntInt value2 = val.Value;
			int key = value2.Key;
			value2 = val.Value;
			dictionary.TryAdd(key, value2.Value);
			num++;
		}
		return dictionary;
	}

	public int GetCurrentSubPropLockCount()
	{
		List<VisionSubPropData> levelSubPropData = GetLevelSubPropData(GetPhantomLevel());
		int num = 0;
		foreach (VisionSubPropData item in levelSubPropData)
		{
			if (item.SlotState == EVisionSlotState.Lock)
			{
				num++;
			}
		}
		return num;
	}

	public bool GetIfHaveEnoughIdentifyGold(int identifyNum)
	{
		int num = GetIdentifyCostItemValue() * identifyNum;
		int num2 = 0;
		List<ItemDataBase> itemDataBaseByConfigId = InventoryModel.Instance.GetItemDataBaseByConfigId(GetIdentifyCostItemId());
		if (itemDataBaseByConfigId.Count > 0)
		{
			num2 = itemDataBaseByConfigId[0].GetCount();
		}
		return num2 - num >= 0;
	}

	public bool GetIfHaveEnoughIdentifyConsumeItem(int identifyNum)
	{
		int num = GetCurrentIdentifyCostValue() * identifyNum;
		List<ItemDataBase> itemDataBaseByConfigId = InventoryModel.Instance.GetItemDataBaseByConfigId(GetCurrentIdentifyCostId());
		int num2 = 0;
		if (itemDataBaseByConfigId.Count > 0)
		{
			num2 = itemDataBaseByConfigId[0].GetCount();
		}
		return num2 - num >= 0;
	}

	public int GetNextIdentifyLevel()
	{
		List<VisionSubPropData> levelSubPropData = GetLevelSubPropData(GetPhantomLevel());
		int result = 0;
		foreach (VisionSubPropData item in levelSubPropData)
		{
			if (item.SlotState == EVisionSlotState.Lock)
			{
				result = item.GetUnlockLevel();
				break;
			}
		}
		return result;
	}

	public int GetCurrentIdentifyCostId()
	{
		Dictionary<int, int> currentIdentifyCost = GetCurrentIdentifyCost();
		int result = 0;
		foreach (KeyValuePair<int, int> item in currentIdentifyCost)
		{
			result = item.Key;
		}
		return result;
	}

	public int GetCurrentIdentifyCostValue()
	{
		Dictionary<int, int> currentIdentifyCost = GetCurrentIdentifyCost();
		int result = 0;
		foreach (KeyValuePair<int, int> item in currentIdentifyCost)
		{
			result = item.Value;
		}
		return result;
	}

	public int GetCurrentCanIdentifyCount()
	{
		List<VisionSubPropData> levelSubPropData = GetLevelSubPropData(GetPhantomLevel());
		int num = 0;
		foreach (VisionSubPropData item in levelSubPropData)
		{
			if (item.SlotState == EVisionSlotState.UnlockAndNoProp)
			{
				num++;
			}
		}
		int num2 = num;
		foreach (KeyValuePair<int, int> item2 in GetCurrentIdentifyCost())
		{
			int key = item2.Key;
			int value = item2.Value;
			int num3 = 0;
			List<ItemDataBase> itemDataBaseByConfigId = InventoryModel.Instance.GetItemDataBaseByConfigId(key);
			if (itemDataBaseByConfigId.Count > 0)
			{
				num3 = (int)Math.Floor((double)itemDataBaseByConfigId[0].GetCount() / (double)value);
			}
			if (num3 < num2)
			{
				num2 = num3;
			}
		}
		return num2;
	}

	public int GetLevelUnlockSubPropSlotCount(int level)
	{
		int maxSubPropCount = GetMaxSubPropCount();
		int num = 0;
		for (int i = 0; i < maxSubPropCount; i++)
		{
			if (level >= GetSubPropUnlockLevel(i))
			{
				num++;
			}
		}
		return num;
	}

	public List<VisionSubPropData> GetLevelSubPropData(int level)
	{
		int maxSubPropCount = GetMaxSubPropCount();
		List<VisionSubPropData> list = new List<VisionSubPropData>();
		for (int i = 0; i < maxSubPropCount; i++)
		{
			VisionSubPropData visionSubPropData = new VisionSubPropData(i, this);
			if (level >= GetSubPropUnlockLevel(i))
			{
				PhantomPropInfo slotIndexDataEx = GetSlotIndexDataEx(i);
				if (slotIndexDataEx != null)
				{
					visionSubPropData.SlotState = EVisionSlotState.UnlockAndHaveProp;
					visionSubPropData.PhantomSubProp = slotIndexDataEx;
				}
				else
				{
					visionSubPropData.SlotState = EVisionSlotState.UnlockAndNoProp;
				}
			}
			else
			{
				visionSubPropData.SlotState = EVisionSlotState.Lock;
			}
			list.Add(visionSubPropData);
		}
		return list;
	}

	public bool GetIfHaveLockSubProp()
	{
		List<VisionSubPropData> levelSubPropData = GetLevelSubPropData(GetPhantomLevel());
		bool result = false;
		foreach (VisionSubPropData item in levelSubPropData)
		{
			if (item.SlotState == EVisionSlotState.Lock)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool GetIfHaveUnIdentifySubProp()
	{
		List<VisionSubPropData> levelSubPropData = GetLevelSubPropData(GetPhantomLevel());
		bool result = false;
		foreach (VisionSubPropData item in levelSubPropData)
		{
			if (item.SlotState == EVisionSlotState.UnlockAndNoProp)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public int GetSubPropUnlockLevel(int index)
	{
		int quality = GetQuality();
		int[] phantomSlotUnlockLevel = PhantomBattleConfig.Instance.GetPhantomSlotUnlockLevel(quality);
		if (phantomSlotUnlockLevel.Length < index)
		{
			return 9999;
		}
		return phantomSlotUnlockLevel[index];
	}

	public int GetMaxSlotCount()
	{
		int levelLimit = GetLevelLimit();
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("PhantomSlotUnlockLevel");
		int num = 0;
		foreach (int item in intArrayConfig)
		{
			if (levelLimit >= item)
			{
				num++;
			}
		}
		return num;
	}

	public int GetSlotUnlockLevel(int index)
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("PhantomSlotUnlockLevel");
		if (intArrayConfig.Count < index)
		{
			return 9999;
		}
		return intArrayConfig[index];
	}

	public bool GetSlotLockState(int index)
	{
		if (GetPhantomLevel() < GetSlotUnlockLevel(index))
		{
			return true;
		}
		return false;
	}

	public float GetIdentifyBackRadio()
	{
		return (float)ConfigCommonParamById.GetIntConfig("PhantomIdentifyReturnRatio").Value / 1000f;
	}

	public int GetCurrentIdentifyNum()
	{
		return PhantomSubProp.Count;
	}

	public Dictionary<int, int> GetIdentifyBackItem()
	{
		int currentIdentifyCostValue = GetCurrentIdentifyCostValue();
		int currentIdentifyCostId = GetCurrentIdentifyCostId();
		int currentIdentifyNum = GetCurrentIdentifyNum();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = (int)Math.Floor((float)(currentIdentifyCostValue * currentIdentifyNum) * GetIdentifyBackRadio());
		if (num > 0)
		{
			dictionary[currentIdentifyCostId] = num;
		}
		return dictionary;
	}

	public List<VisionSlotData> GetLevelSlotData(int level)
	{
		int maxSlotCount = GetMaxSlotCount();
		List<VisionSlotData> list = new List<VisionSlotData>();
		if (maxSlotCount >= 1 && level < GetSlotUnlockLevel(0))
		{
			return list;
		}
		for (int i = 0; i < maxSlotCount; i++)
		{
			VisionSlotData visionSlotData = new VisionSlotData();
			if (level >= GetSlotUnlockLevel(i))
			{
				if (GetSlotIndexDataEx(i) != null)
				{
					visionSlotData.SlotState = EVisionSlotState.UnlockAndHaveProp;
				}
				else
				{
					visionSlotData.SlotState = EVisionSlotState.UnlockAndNoProp;
				}
			}
			else
			{
				visionSlotData.SlotState = EVisionSlotState.Lock;
			}
			list.Add(visionSlotData);
		}
		return list;
	}

	public List<VisionSlotData> GetCurrentSlotData()
	{
		return GetLevelSlotData(GetPhantomLevel());
	}

	public List<VisionSlotData> GetPreviewSlotData(int previewLevel)
	{
		List<VisionSlotData> currentSlotData = GetCurrentSlotData();
		List<VisionSlotData> levelSlotData = GetLevelSlotData(previewLevel);
		int count = levelSlotData.Count;
		for (int i = 0; i < count; i++)
		{
			if (currentSlotData.Count == 0)
			{
				int slotUnlockLevel = GetSlotUnlockLevel(i);
				if (previewLevel >= slotUnlockLevel)
				{
					levelSlotData[i].SlotState = EVisionSlotState.PreviewUnLock;
				}
				else
				{
					levelSlotData[i].SlotState = EVisionSlotState.Lock;
				}
			}
			else if (currentSlotData.Count > i && currentSlotData[i].SlotState != levelSlotData[i].SlotState)
			{
				levelSlotData[i].SlotState = EVisionSlotState.PreviewUnLock;
			}
		}
		return levelSlotData;
	}

	public int GetCurrentSkillId()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = GetPhantomInstanceWithSkinId().PhantomItem.Value;
		return value.SkillId;
	}

	public string[]? GetSkillDescExParam(int skillId)
	{
		return PhantomBattleConfig.Instance.GetPhantomSkillDescExBySkillIdAndQuality(skillId, GetQuality());
	}

	public IMainSkillInfoData? GetNormalSkillDesc()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleInstance phantomInstanceWithSkinId = GetPhantomInstanceWithSkinId();
		PhantomBattleConfig instance = PhantomBattleConfig.Instance;
		PhantomItem value = phantomInstanceWithSkinId.PhantomItem.Value;
		Nullable phantomSkillBySkillId = instance.GetPhantomSkillBySkillId(value.SkillId);
		if (!phantomSkillBySkillId.HasValue)
		{
			return null;
		}
		MainSkillInfoData mainSkillInfoData = new MainSkillInfoData();
		PhantomSkill value2 = phantomSkillBySkillId.Value;
		mainSkillInfoData.MainSkillText = value2.DescriptionEx;
		value2 = phantomSkillBySkillId.Value;
		mainSkillInfoData.MainSkillParameter = GetSkillDescExParam(value2.Id);
		value2 = phantomSkillBySkillId.Value;
		mainSkillInfoData.MainSkillIcon = value2.BattleViewIcon;
		return mainSkillInfoData;
	}

	public Nullable GetNormalSkillConfig()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleInstance phantomInstanceWithSkinId = GetPhantomInstanceWithSkinId();
		PhantomBattleConfig instance = PhantomBattleConfig.Instance;
		PhantomItem value = phantomInstanceWithSkinId.PhantomItem.Value;
		return instance.GetPhantomSkillBySkillId(value.SkillId);
	}

	public int GetNormalSkillId()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = GetPhantomInstanceWithSkinId().PhantomItem.Value;
		return value.SkillId;
	}

	public int GetPersonalSkillId()
	{
		return 0;
	}

	public PhantomBattleInstance GetPhantomInstanceWithSkinId()
	{
		int skinId = SkinId;
		if (skinId != 0)
		{
			return PhantomBattleModel.Instance.GetPhantomInstanceByItemId(skinId);
		}
		return GetPhantomInstance();
	}

	private PhantomBattleInstance GetPhantomInstance()
	{
		return PhantomBattleModel.Instance.GetPhantomInstanceByItemId(GetConfigId());
	}

	public List<AttrListScrollData> GetLevelUpPreviewData(int targetLevel)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		Dictionary<int, int> mainPropValueMapInTargetLevel = GetMainPropValueMapInTargetLevel(targetLevel);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (PhantomPropInfo item in PhantomMainProp)
		{
			dictionary[item.PhantomPropId] = item.Value;
		}
		foreach (KeyValuePair<int, int> item2 in mainPropValueMapInTargetLevel)
		{
			int key = item2.Key;
			int value = item2.Value;
			if (!dictionary.TryGetValue(key, out var value2))
			{
				value2 = 0;
			}
			PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(key);
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(phantomMainPropertyItemId.PropId);
			bool isRatio = phantomMainPropertyItemId.AddType == 2;
			double propRatioValue = TipsDataTool.GetPropRatioValue(value2, isRatio);
			double propRatioValue2 = TipsDataTool.GetPropRatioValue(value, isRatio);
			int propId = phantomMainPropertyItemId.PropId;
			PropertyIndex value3 = propertyIndexInfo.Value;
			list.Add(new AttrListScrollData(propId, propRatioValue, propRatioValue2, value3.Priority, isRatio, CommonComponentDefine.EAttributeType.PhantomType));
		}
		return list;
	}

	public List<PhantomPropInfo> GetPhantomMainProp()
	{
		return PhantomMainProp;
	}

	public PhantomPropInfo GetPhantomFirstMainProp()
	{
		return PhantomMainProp[0];
	}

	public Dictionary<int, int> GetMainPropValueMapInTargetLevel(int level)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (PhantomPropInfo item in GetPhantomMainProp())
		{
			PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(item.PhantomPropId);
			int phantomGrowthValueByGrowthIdAndLevel = PhantomBattleConfig.Instance.GetPhantomGrowthValueByGrowthIdAndLevel(phantomMainPropertyItemId.GrowthId, level);
			double attributeValue = TipsDataTool.GetAttributeValue(phantomMainPropertyItemId.StandardProperty, phantomGrowthValueByGrowthIdAndLevel, isRatio: false);
			dictionary[item.PhantomPropId] = (int)Math.Floor(attributeValue);
		}
		return dictionary;
	}

	public List<PhantomPropInfo> GetPhantomSubProp()
	{
		return PhantomSubProp;
	}

	public List<PhantomSortStruct> GetMainPropArray()
	{
		List<PhantomPropInfo> phantomMainProp = PhantomMainProp;
		if (MainSortCache == null || phantomMainProp != MainSortCacheSource)
		{
			MainSortCacheSource = phantomMainProp;
			MainSortCache = BuildPropSortList(phantomMainProp, isMain: true);
		}
		return MainSortCache;
	}

	public List<PhantomSortStruct> GetSubPropArray()
	{
		List<PhantomPropInfo> phantomSubProp = PhantomSubProp;
		if (SubSortCache == null || phantomSubProp != SubSortCacheSource)
		{
			SubSortCacheSource = phantomSubProp;
			SubSortCache = BuildPropSortList(phantomSubProp, isMain: false);
		}
		return SubSortCache;
	}

	private static List<PhantomSortStruct> BuildPropSortList(List<PhantomPropInfo> source, bool isMain)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomSortStruct> list = new List<PhantomSortStruct>(source.Count);
		foreach (PhantomPropInfo item in source)
		{
			int propId;
			int addType;
			if (isMain)
			{
				PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(item.PhantomPropId);
				propId = phantomMainPropertyItemId.PropId;
				addType = phantomMainPropertyItemId.AddType;
			}
			else
			{
				PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(item.PhantomPropId);
				propId = phantomSubPropertyById.PropId;
				addType = phantomSubPropertyById.AddType;
			}
			list.Add(new PhantomSortStruct
			{
				PhantomPropId = propId,
				Value = item.Value,
				AddType = addType,
				IfPercentage = (addType == 2)
			});
		}
		return list;
	}

	public List<PhantomPropInfo> GetUnAckSubProp()
	{
		return UnAckSubProp;
	}

	public List<int> GetLockSubPropIndices()
	{
		return LockSubPropIndices;
	}

	public void SetConfigId(int itemId)
	{
		ItemId = itemId;
	}

	public void SetSkinId(int skinId)
	{
		SkinIdInternal = skinId;
	}

	public int GetConfigId(bool useSkin = false)
	{
		int skinId = SkinId;
		if (useSkin && skinId != 0)
		{
			return skinId;
		}
		return ItemId;
	}

	public PhantomItem GetConfig()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!ConfigCache.HasValue)
		{
			ConfigCache = PhantomBattleConfig.Instance.GetPhantomItemById(ItemId);
		}
		return ConfigCache.Value;
	}

	public PhantomItem GetSkinConfig()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		int skinId = SkinId;
		if (skinId != 0)
		{
			return PhantomBattleConfig.Instance.GetPhantomItemById(skinId).Value;
		}
		return GetConfig();
	}

	public Nullable GetMonsterConfig()
	{
		return MonsterInfoConfig.Instance.GetMonsterInfoConfig(GetMonsterId()) ?? ((Nullable)null);
	}

	public int GetLevelLimit()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		PhantomQuality value = PhantomBattleConfig.Instance.GetPhantomQualityByItemQuality(GetQuality()).Value;
		return value.LevelLimit;
	}

	public int GetQuality()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem config = GetConfig();
		return config.QualityId;
	}

	public int GetMonsterId(bool useSkin = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem val;
		if (useSkin && SkinId != 0)
		{
			val = GetSkinConfig();
			return val.MonsterId;
		}
		val = GetConfig();
		return val.MonsterId;
	}

	public string GetMonsterName()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem val;
		if (SkinId != 0)
		{
			val = GetSkinConfig();
			return val.MonsterName;
		}
		val = GetConfig();
		return val.MonsterName;
	}

	public AttrListScrollData GetFirstMainPropAttribute(CommonComponentDefine.EAttributeType attributeType, bool needAddType = false)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		int phantomPropId = PhantomMainProp[0].PhantomPropId;
		int value = PhantomMainProp[0].Value;
		PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(phantomPropId);
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(phantomMainPropertyItemId.PropId);
		double propRatioValue = TipsDataTool.GetPropRatioValue(value, phantomMainPropertyItemId.AddType == 2);
		int propId = phantomMainPropertyItemId.PropId;
		double addValue = (needAddType ? phantomMainPropertyItemId.AddType : 0);
		PropertyIndex value2 = propertyIndexInfo.Value;
		return new AttrListScrollData(propId, propRatioValue, addValue, value2.Priority, phantomMainPropertyItemId.AddType == 2, attributeType);
	}

	public List<AttrListScrollData> GetMainPropShowAttributeList(CommonComponentDefine.EAttributeType attributeType, bool needAddType = false)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (PhantomPropInfo item in PhantomMainProp)
		{
			dictionary[item.PhantomPropId] = item.Value;
		}
		List<int> list2 = new List<int>(dictionary.Keys);
		int count = list2.Count;
		for (int i = 0; i < count; i++)
		{
			PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(list2[i]);
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(phantomMainPropertyItemId.PropId);
			double propRatioValue = TipsDataTool.GetPropRatioValue(dictionary[list2[i]], phantomMainPropertyItemId.AddType == 2);
			int propId = phantomMainPropertyItemId.PropId;
			double addValue = (needAddType ? phantomMainPropertyItemId.AddType : 0);
			PropertyIndex value = propertyIndexInfo.Value;
			list.Add(new AttrListScrollData(propId, propRatioValue, addValue, value.Priority, phantomMainPropertyItemId.AddType == 2, attributeType));
		}
		return list;
	}

	public List<AttrListScrollData> GetSubPropShowAttributeList(CommonComponentDefine.EAttributeType attributeType)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		foreach (PhantomPropInfo item in PhantomSubProp)
		{
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item.PhantomPropId);
			PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(item.PhantomPropId);
			bool isRatio = phantomSubPropertyById.AddType == 2;
			double propRatioValue = TipsDataTool.GetPropRatioValue(item.Value, isRatio);
			int propId = phantomSubPropertyById.PropId;
			PropertyIndex value = propertyIndexInfo.Value;
			list.Add(new AttrListScrollData(propId, propRatioValue, 0.0, value.Priority, phantomSubPropertyById.AddType == 2, attributeType));
		}
		return list;
	}

	public bool CheckIfHaveSelectRecommendMainAttr()
	{
		List<VisionSelectRecommendData> currentSelectMainAttrArray = VisionRecommendModel.Instance.CurrentSelectMainAttrArray;
		if (currentSelectMainAttrArray.Count == 0)
		{
			return true;
		}
		List<PhantomSortStruct> mainPropArray = GetMainPropArray();
		foreach (VisionSelectRecommendData item in currentSelectMainAttrArray)
		{
			foreach (PhantomSortStruct item2 in mainPropArray)
			{
				if (item2.AddType == item.AddType && item2.PhantomPropId == item.AttrId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckIfHaveSelectRecommendSubAttr()
	{
		List<VisionSelectRecommendData> currentSelectSubAttrArray = VisionRecommendModel.Instance.CurrentSelectSubAttrArray;
		List<PhantomSortStruct> subPropArray = GetSubPropArray();
		foreach (VisionSelectRecommendData item in currentSelectSubAttrArray)
		{
			bool flag = false;
			foreach (PhantomSortStruct item2 in subPropArray)
			{
				if (item2.AddType == item.AddType && item2.PhantomPropId == item.AttrId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckIfHaveSelectMainPhantomType()
	{
		VisionMainSelectPhantomData currentMainPhantom = VisionRecommendModel.Instance.CurrentMainPhantom;
		if (currentMainPhantom == null)
		{
			return true;
		}
		if (FetterGroupId == currentMainPhantom.FetterGroupId)
		{
			return GetMonsterId() == currentMainPhantom.MonsterId;
		}
		return false;
	}

	public List<AttrListScrollData> GetPropShowAttributeList(CommonComponentDefine.EAttributeType attributeType)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (PhantomPropInfo item in PhantomMainProp)
		{
			dictionary[item.PhantomPropId] = item.Value;
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (PhantomPropInfo item2 in PhantomSubProp)
		{
			dictionary2[item2.PhantomPropId] = item2.Value;
			if (!dictionary.ContainsKey(item2.PhantomPropId))
			{
				dictionary[item2.PhantomPropId] = 0;
			}
		}
		List<int> list2 = new List<int>(dictionary.Keys);
		int count = list2.Count;
		for (int i = 0; i < count; i++)
		{
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(list2[i]);
			if (!dictionary2.TryGetValue(list2[i], out var value))
			{
				value = 0;
			}
			int id = list2[i];
			double baseValue = dictionary[list2[i]];
			double addValue = value;
			PropertyIndex value2 = propertyIndexInfo.Value;
			list.Add(new AttrListScrollData(id, baseValue, addValue, value2.Priority, isRatio: false, attributeType));
		}
		return list;
	}

	protected static int? GetPropValue(IPhantomPropInfo prop, bool ifSub)
	{
		return prop.Value;
	}

	public abstract bool IsBreach();
}
