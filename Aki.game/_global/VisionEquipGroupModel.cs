using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

[Model(0)]
public class VisionEquipGroupModel : ModelBase
{
	private List<VisionEquipGroupData> VisionEquipGroupList;

	public int FilterDataLength;

	private static VisionEquipGroupModel? _Instance;

	public static VisionEquipGroupModel Instance => _Instance;

	public VisionEquipGroupModel()
	{
		VisionEquipGroupList = new List<VisionEquipGroupData>();
	}

	public void RefreshVisionEquipGroupData(IReadOnlyList<PhantomEquipGroupInfo> data)
	{
		VisionEquipGroupList = new List<VisionEquipGroupData>();
		int count = data.Count;
		for (int i = 0; i < count; i++)
		{
			VisionEquipGroupData visionEquipGroupData = new VisionEquipGroupData();
			visionEquipGroupData.Phrase(i, data[i]);
			VisionEquipGroupList.Add(visionEquipGroupData);
		}
		EventSystem.Instance.Emit(EEventName.OnVisionGroupDataUpdate);
	}

	public bool CheckVisionListIfInGroup(List<int> incIdList)
	{
		int count = VisionEquipGroupList.Count;
		for (int i = 0; i < count; i++)
		{
			VisionEquipGroupData visionEquipGroupData = VisionEquipGroupList[i];
			bool flag = true;
			foreach (int incId in incIdList)
			{
				bool flag2 = false;
				int[] visionUniqueIdList = visionEquipGroupData.GetVisionUniqueIdList();
				for (int j = 0; j < visionUniqueIdList.Length; j++)
				{
					if (visionUniqueIdList[j] == incId)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public List<VisionEquipGroupData> GetVisionEquipGroupList()
	{
		return VisionEquipGroupList;
	}

	public int GetVisionUsedCountInGroup(int incId)
	{
		int num = 0;
		foreach (VisionEquipGroupData visionEquipGroup in VisionEquipGroupList)
		{
			int[] visionUniqueIdList = visionEquipGroup.GetVisionUniqueIdList();
			for (int i = 0; i < visionUniqueIdList.Length; i++)
			{
				if (visionUniqueIdList[i] == incId)
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool CheckVisionConsumeBreakGroup(int incId, int consumeCount)
	{
		int visionUsedCountInGroup = GetVisionUsedCountInGroup(incId);
		if (visionUsedCountInGroup == 0)
		{
			return false;
		}
		return (InventoryModel.Instance.GetPhantomItemData(incId)?.GetStackCount() ?? 0) - consumeCount < visionUsedCountInGroup;
	}

	public VisionEquipGroupData? GetVisionEquipGroupDataByIndex(int index)
	{
		foreach (VisionEquipGroupData visionEquipGroup in VisionEquipGroupList)
		{
			if (visionEquipGroup.GetIndex() == index)
			{
				return visionEquipGroup;
			}
		}
		return null;
	}

	public List<VisionFetterData> GetVisionFetterDataByIncIdList(List<int> incIdList)
	{
		List<PhantomDataBase> list = new List<PhantomDataBase>();
		int count = incIdList.Count;
		for (int i = 0; i < count; i++)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(incIdList[i]);
			if (phantomBattleData != null)
			{
				list.Add(phantomBattleData);
			}
		}
		Dictionary<int, int> suitMap = PhantomDataBase.CalculateFetterByPhantomBattleData(list);
		Dictionary<int, Dictionary<int, int>> fetterMapResultBySuitMap = PhantomBattleConfig.Instance.GetFetterMapResultBySuitMap(suitMap);
		List<VisionFetterData> list2 = new List<VisionFetterData>();
		foreach (KeyValuePair<int, Dictionary<int, int>> item in fetterMapResultBySuitMap)
		{
			int key = item.Key;
			foreach (KeyValuePair<int, int> item2 in item.Value)
			{
				int key2 = item2.Key;
				int value = item2.Value;
				VisionFetterData visionFetterData = new VisionFetterData();
				visionFetterData.FetterGroupId = key;
				visionFetterData.FetterId = key2;
				visionFetterData.NeedActiveNum = value;
				visionFetterData.ActiveFetterGroupNum = value;
				visionFetterData.ActiveState = true;
				list2.Add(visionFetterData);
			}
		}
		return list2;
	}

	public List<VisionAssembleAttrData> GetVisionAssembleViewAttrData(int groupIndex, bool compareMode, int currentSelectRoleId)
	{
		List<int> incIdList;
		if (groupIndex == -1)
		{
			incIdList = RoleModel.Instance.GetRoleDataById(currentSelectRoleId).GetPhantomData().GetIncrIdList();
		}
		else
		{
			VisionEquipGroupData visionEquipGroupDataByIndex = GetVisionEquipGroupDataByIndex(groupIndex);
			if (visionEquipGroupDataByIndex == null)
			{
				return new List<VisionAssembleAttrData>();
			}
			incIdList = new List<int>(visionEquipGroupDataByIndex.GetVisionUniqueIdList());
		}
		List<VisionAssembleAttrData> visionAttrDataListByIncIdList = GetVisionAttrDataListByIncIdList(incIdList, compareMode);
		if (!compareMode)
		{
			visionAttrDataListByIncIdList.Sort(SortAttrList);
			return visionAttrDataListByIncIdList;
		}
		List<VisionAssembleAttrData> currentRoleAttrData = GetCurrentRoleAttrData(currentSelectRoleId, compareMode);
		CombineAttrList(visionAttrDataListByIncIdList, currentRoleAttrData);
		visionAttrDataListByIncIdList.Sort(SortAttrList);
		return visionAttrDataListByIncIdList;
	}

	private int SortAttrList(VisionAssembleAttrData dataB, VisionAssembleAttrData dataA)
	{
		int priority = dataA.GetPriority();
		int priority2 = dataB.GetPriority();
		bool flag = priority != 0;
		bool flag2 = priority2 != 0;
		if (flag & flag2)
		{
			if (priority == priority2)
			{
				bool flag3 = !dataA.IfPercentage;
				int num = ((!dataB.IfPercentage) ? 1 : 0);
				return (flag3 ? 1 : 0) - num;
			}
			return priority - priority2;
		}
		if (flag)
		{
			return -1;
		}
		if (flag2)
		{
			return 1;
		}
		return dataA.GetId() - dataB.GetId();
	}

	private void CombineAttrList(List<VisionAssembleAttrData> compareAttrDataList, List<VisionAssembleAttrData> currentAttrDataList)
	{
		int count = currentAttrDataList.Count;
		for (int i = 0; i < count; i++)
		{
			VisionAssembleAttrData visionAssembleAttrData = currentAttrDataList[i];
			bool flag = false;
			foreach (VisionAssembleAttrData compareAttrData in compareAttrDataList)
			{
				if (compareAttrData.AttrId == visionAssembleAttrData.AttrId && compareAttrData.IfPercentage == visionAssembleAttrData.IfPercentage)
				{
					compareAttrData.CompareValue = visionAssembleAttrData.CurrentValue;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				VisionAssembleAttrData visionAssembleAttrData2 = new VisionAssembleAttrData();
				visionAssembleAttrData2.AttrId = visionAssembleAttrData.AttrId;
				visionAssembleAttrData2.IfPercentage = visionAssembleAttrData.IfPercentage;
				visionAssembleAttrData2.CompareValue = visionAssembleAttrData.CurrentValue;
				visionAssembleAttrData2.CompareMode = true;
				compareAttrDataList.Add(visionAssembleAttrData2);
			}
		}
	}

	private List<VisionAssembleAttrData> GetCurrentRoleAttrData(int currentSelectRoleId, bool compareMode)
	{
		List<int> incrIdList = RoleModel.Instance.GetRoleDataById(currentSelectRoleId).GetPhantomData().GetIncrIdList();
		return GetVisionAttrDataListByIncIdList(incrIdList, compareMode);
	}

	private List<VisionAssembleAttrData> GetVisionAttrDataListByIncIdList(List<int> incIdList, bool compareMode)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		List<VisionAssembleAttrData> list = new List<VisionAssembleAttrData>();
		int count = incIdList.Count;
		for (int i = 0; i < count; i++)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(incIdList[i]);
			if (phantomBattleData == null)
			{
				continue;
			}
			foreach (PhantomPropInfo item in phantomBattleData.GetPhantomMainProp())
			{
				PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(item.PhantomPropId);
				bool flag = phantomMainPropertyItemId.AddType == 2;
				bool flag2 = false;
				foreach (VisionAssembleAttrData item2 in list)
				{
					if (item2.AttrId == phantomMainPropertyItemId.PropId && item2.IfPercentage == flag)
					{
						item2.CurrentValue += item.Value;
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					VisionAssembleAttrData visionAssembleAttrData = new VisionAssembleAttrData();
					visionAssembleAttrData.AttrId = phantomMainPropertyItemId.PropId;
					visionAssembleAttrData.IfPercentage = flag;
					visionAssembleAttrData.CurrentValue += item.Value;
					visionAssembleAttrData.CompareMode = compareMode;
					list.Add(visionAssembleAttrData);
				}
			}
			foreach (PhantomPropInfo item3 in phantomBattleData.GetPhantomSubProp())
			{
				PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(item3.PhantomPropId);
				bool flag3 = phantomSubPropertyById.AddType == 2;
				bool flag4 = false;
				foreach (VisionAssembleAttrData item4 in list)
				{
					if (item4.AttrId == phantomSubPropertyById.PropId && item4.IfPercentage == flag3)
					{
						item4.CurrentValue += item3.Value;
						flag4 = true;
						break;
					}
				}
				if (!flag4)
				{
					VisionAssembleAttrData visionAssembleAttrData2 = new VisionAssembleAttrData();
					visionAssembleAttrData2.AttrId = phantomSubPropertyById.PropId;
					visionAssembleAttrData2.IfPercentage = flag3;
					visionAssembleAttrData2.CurrentValue += item3.Value;
					visionAssembleAttrData2.CompareMode = compareMode;
					list.Add(visionAssembleAttrData2);
				}
			}
		}
		return list;
	}

	public void SaveLocalTopTipState(bool state)
	{
		int value = (state ? 1 : 0);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.VisionTopTipsState, value);
	}

	public bool GetLocalTipsState()
	{
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.VisionTopTipsState, 0) == 1;
	}

	public bool GetVisionGroupFirstOpenState()
	{
		bool flag = FunctionModel.Instance.IsOpen(EFunctionType.VisionGroup);
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.FirstOpenVisionGroup, (EClientStorageSystemIdType)13);
		return ((ServerStorageModel.Instance.Get((EClientStorageSystemIdType)13) as ServerStorageBoolean).Get() ?? true) & flag;
	}

	public void SaveVisionGroupFirstOpenState(bool state)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)13) as ServerStorageBoolean).Set(state);
	}

	public static VisionEquipGroupModel GetOrCreateInstance()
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
		_Instance = new VisionEquipGroupModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VisionEquipGroupModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
