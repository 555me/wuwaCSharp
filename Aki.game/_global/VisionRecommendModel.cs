using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

[Model(0)]
public class VisionRecommendModel : ModelBase
{
	private Dictionary<int, int> CostMap3012;

	private Dictionary<int, int> CostMap3111;

	private Dictionary<int, int> CostMap3210;

	private const int FIRST_VISION_COST_LIMIT = 4;

	private const int CALABASH_LOW_LEVEL = 2;

	private Dictionary<int, List<VisionFetterRecommendInfo>> RoleFetterRecommendMap;

	private Dictionary<int, List<VisionFetterRecommendInfo>> RoleSystemFetterRecommendMap;

	private Dictionary<int, List<VisionFetterRecommendInfo>> RoleUsageFetterRecommendMap;

	private Dictionary<int, Dictionary<int, VisionAttrRecommendInfo>> RoleCostAttrRecommendMap;

	private Dictionary<int, PhantomSortMetric> SortMetricCache;

	public List<VisionSelectRecommendData> CurrentSelectMainAttrArray;

	public List<VisionSelectRecommendData> CurrentSelectSubAttrArray;

	public VisionMainSelectPhantomData? CurrentMainPhantom;

	private List<TPhantomSortFunction> NormalSortFuncList;

	private List<TPhantomSortFunction> SpecialSortFuncList;

	private static VisionRecommendModel? _Instance;

	public static VisionRecommendModel Instance => _Instance;

	protected override bool OnInit()
	{
		CostMap3012 = new Dictionary<int, int>
		{
			{ 3, 0 },
			{ 1, 2 }
		};
		CostMap3111 = new Dictionary<int, int>
		{
			{ 3, 1 },
			{ 1, 1 }
		};
		CostMap3210 = new Dictionary<int, int>
		{
			{ 3, 2 },
			{ 1, 0 }
		};
		RoleFetterRecommendMap = new Dictionary<int, List<VisionFetterRecommendInfo>>();
		RoleSystemFetterRecommendMap = new Dictionary<int, List<VisionFetterRecommendInfo>>();
		RoleUsageFetterRecommendMap = new Dictionary<int, List<VisionFetterRecommendInfo>>();
		RoleCostAttrRecommendMap = new Dictionary<int, Dictionary<int, VisionAttrRecommendInfo>>();
		SortMetricCache = new Dictionary<int, PhantomSortMetric>();
		CurrentSelectMainAttrArray = new List<VisionSelectRecommendData>();
		CurrentSelectSubAttrArray = new List<VisionSelectRecommendData>();
		NormalSortFuncList = new List<TPhantomSortFunction>();
		SpecialSortFuncList = new List<TPhantomSortFunction>();
		InitializeSortFunctions();
		return ((ModelBase)this).OnInit();
	}

	private void InitializeSortFunctions()
	{
		NormalSortFuncList.Add(SortByFetterGroupId);
		NormalSortFuncList.Add(SortByQuality);
		NormalSortFuncList.Add(SortByMainProp);
		NormalSortFuncList.Add(SortBySubProp);
		NormalSortFuncList.Add(SortByLevel);
		NormalSortFuncList.Add(SortByEquipState);
		NormalSortFuncList.Add(SortByConfigId);
		SpecialSortFuncList.Add(SortByGroupSpecial);
		SpecialSortFuncList.Add(SortByCost);
		SpecialSortFuncList.Add(SortByQuality);
		SpecialSortFuncList.Add(SortByMainProp);
		SpecialSortFuncList.Add(SortBySubProp);
		SpecialSortFuncList.Add(SortByLevel);
		SpecialSortFuncList.Add(SortByEquipState);
		SpecialSortFuncList.Add(SortByConfigId);
	}

	public void OnRoleRecommendData(int roleId, PhantomFetterRecommendResponse data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (data == null || data.PhantomFetterRecommendInfos == null)
		{
			return;
		}
		if ((int)data.ErrorCode != 0 || data.PhantomFetterRecommendInfos.Count == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("errorCode", data.ErrorCode);
			buffer[2] = ("count", data.PhantomFetterRecommendInfos.Count);
			instance.Info((ELogModule)289, (ELogAuthor)88, "声骸推荐回包异常", (ReadOnlySpan<(string, object)>)buffer);
		}
		List<VisionFetterRecommendInfo> list = new List<VisionFetterRecommendInfo>();
		foreach (PhantomFetterRecommendInfo phantomFetterRecommendInfo in data.PhantomFetterRecommendInfos)
		{
			VisionFetterRecommendInfo visionFetterRecommendInfo = new VisionFetterRecommendInfo();
			visionFetterRecommendInfo.Phrase(phantomFetterRecommendInfo);
			list.Add(visionFetterRecommendInfo);
		}
		RoleFetterRecommendMap[roleId] = list;
		BuildRecommendLists(roleId, list);
	}

	private void BuildRecommendLists(int roleId, List<VisionFetterRecommendInfo> rawList)
	{
		List<VisionFetterRecommendInfo> list = new List<VisionFetterRecommendInfo>();
		foreach (VisionFetterRecommendInfo raw in rawList)
		{
			if (raw.GetUsage() == 0)
			{
				list.Add(raw);
			}
		}
		list.Sort((VisionFetterRecommendInfo a, VisionFetterRecommendInfo b) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(a.GetRecommendFetterGroupId());
			PhantomFetterGroup fetterGroupById2 = PhantomBattleConfig.Instance.GetFetterGroupById(b.GetRecommendFetterGroupId());
			return fetterGroupById.SortId - fetterGroupById2.SortId;
		});
		RoleSystemFetterRecommendMap[roleId] = list;
		List<VisionFetterRecommendInfo> list2 = new List<VisionFetterRecommendInfo>();
		foreach (VisionFetterRecommendInfo raw2 in rawList)
		{
			if (raw2.GetUsage() != 0)
			{
				list2.Add(raw2);
			}
		}
		list2.Sort((VisionFetterRecommendInfo a, VisionFetterRecommendInfo b) => b.GetUsage() - a.GetUsage());
		RoleUsageFetterRecommendMap[roleId] = list2;
	}

	public void OnRoleRecommendAttrData(int roleId, PhantomAttrRecommendResponse data)
	{
		if (data == null || data.CostPhantomAttrRecommendInfos == null)
		{
			return;
		}
		Dictionary<int, VisionAttrRecommendInfo> dictionary = new Dictionary<int, VisionAttrRecommendInfo>();
		foreach (CostPhantomAttrRecommendInfo costPhantomAttrRecommendInfo in data.CostPhantomAttrRecommendInfos)
		{
			if (!dictionary.TryGetValue(costPhantomAttrRecommendInfo.Cost, out var value))
			{
				value = new VisionAttrRecommendInfo();
				dictionary[costPhantomAttrRecommendInfo.Cost] = value;
			}
			foreach (PhantomAttrRecommendInfo mainAttrRecommendInfo in costPhantomAttrRecommendInfo.MainAttrRecommendInfos)
			{
				AttrRecommendInfo attrRecommendInfo = new AttrRecommendInfo();
				attrRecommendInfo.Phrase(mainAttrRecommendInfo);
				value.GetMainAttrRecommendInfo().Add(attrRecommendInfo);
			}
			foreach (PhantomAttrRecommendInfo viceAttrRecommendInfo in costPhantomAttrRecommendInfo.ViceAttrRecommendInfos)
			{
				AttrRecommendInfo attrRecommendInfo2 = new AttrRecommendInfo();
				attrRecommendInfo2.Phrase(viceAttrRecommendInfo);
				value.GetSubAttrRecommendInfo().Add(attrRecommendInfo2);
			}
			value.BuildPlanLists();
		}
		RoleCostAttrRecommendMap[roleId] = dictionary;
	}

	public void ClearRoleRecommendData(int roleId)
	{
		RoleFetterRecommendMap.Remove(roleId);
		RoleSystemFetterRecommendMap.Remove(roleId);
		RoleUsageFetterRecommendMap.Remove(roleId);
		RoleCostAttrRecommendMap.Remove(roleId);
	}

	public List<VisionFetterRecommendInfo>? GetRoleFetterRecommendInfo(int roleId)
	{
		if (RoleFetterRecommendMap.TryGetValue(roleId, out List<VisionFetterRecommendInfo> value))
		{
			return value;
		}
		return null;
	}

	public List<VisionFetterRecommendInfo>? GetRoleSystemFetterRecommendList(int roleId)
	{
		if (RoleSystemFetterRecommendMap.TryGetValue(roleId, out List<VisionFetterRecommendInfo> value))
		{
			return value;
		}
		return null;
	}

	public List<VisionFetterRecommendInfo>? GetRoleUsageFetterRecommendList(int roleId)
	{
		if (RoleUsageFetterRecommendMap.TryGetValue(roleId, out List<VisionFetterRecommendInfo> value))
		{
			return value;
		}
		return null;
	}

	public VisionAttrRecommendInfo? GetRoleCostAttrRecommendInfo(int roleId, int cost)
	{
		if (RoleCostAttrRecommendMap.TryGetValue(roleId, out Dictionary<int, VisionAttrRecommendInfo> value) && value.TryGetValue(cost, out var value2))
		{
			return value2;
		}
		return null;
	}

	public List<AttrRecommendInfo> GetRoleMainAttrRecommendListByPlan(int roleId, int cost, bool isOfficial)
	{
		VisionAttrRecommendInfo roleCostAttrRecommendInfo = GetRoleCostAttrRecommendInfo(roleId, cost);
		if (roleCostAttrRecommendInfo == null)
		{
			return new List<AttrRecommendInfo>();
		}
		if (!isOfficial)
		{
			return roleCostAttrRecommendInfo.GetUsageMainAttrRecommendInfo();
		}
		return roleCostAttrRecommendInfo.GetOfficialMainAttrRecommendInfo();
	}

	public Dictionary<int, VisionAttrRecommendInfo>? GetRoleAllAttrRecommendInfo(int roleId)
	{
		if (RoleCostAttrRecommendMap.TryGetValue(roleId, out Dictionary<int, VisionAttrRecommendInfo> value))
		{
			return value;
		}
		return null;
	}

	public bool CheckVisionOneKeyEquipRedDot(int roleDataId)
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleDataId);
		if (roleDataById == null || roleDataById.IsTrialRole())
		{
			return false;
		}
		List<int> incrIdList = PhantomBattleModel.Instance.GetBattleDataById(roleDataId).GetIncrIdList();
		bool flag = false;
		int num = 0;
		foreach (int item in incrIdList)
		{
			if (item == 0)
			{
				flag = true;
				continue;
			}
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(item);
			if (phantomBattleData != null)
			{
				num += phantomBattleData.GetCost();
			}
		}
		if (flag)
		{
			int num2 = PhantomBattleModel.Instance.GetMaxCost() - num;
			List<PhantomBattleData> allNotEquipPhantomList = GetAllNotEquipPhantomList(roleDataId);
			if (allNotEquipPhantomList != null)
			{
				foreach (PhantomBattleData item2 in allNotEquipPhantomList)
				{
					if (item2.GetEquipRoleId() != roleDataId && item2.GetCost() <= num2)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public int[] GetRecommendEquipUniqueIdListNew(int roleId, int firstVisionMonsterId, VisionFetterRecommendInfo recommendInfo)
	{
		int recommendFetterGroupId = recommendInfo.GetRecommendFetterGroupId();
		int specialFetterSubGroupId = recommendInfo.GetSpecialFetterSubGroupId();
		EFetterGroupType fetterType = recommendInfo.GetFetterType();
		int[] array = new int[5];
		List<IVisionFetterCount> fetterCountList = recommendInfo.GetFetterCountList();
		if (fetterCountList.Count == 3)
		{
			TryGetThreeGroupRecommendList(roleId, fetterCountList, array);
			return array;
		}
		List<PhantomBattleData> allNotEquipPhantomList = GetAllNotEquipPhantomList(roleId);
		if (allNotEquipPhantomList == null)
		{
			return array;
		}
		int maxCost = PhantomBattleModel.Instance.GetMaxCost();
		TPhantomSortFunction item = (PhantomBattleData a, PhantomBattleData b, int role, int fetterGroup, IReadOnlyList<int> equipIdNow, int? subGroupId) =>
		{
			bool flag = a.GetMonsterId() == firstVisionMonsterId;
			bool flag2 = b.GetMonsterId() == firstVisionMonsterId;
			if (flag && !flag2)
			{
				return -1;
			}
			return (flag2 && !flag) ? 1 : 0;
		};
		SortPhantomByRule(allNotEquipPhantomList, new List<TPhantomSortFunction> { SortByFetterGroupId, item, SortByCost, SortByQuality, SortByMainProp, SortByLevel, SortBySubPropRecommendCount, SortByGetTime }, roleId, recommendFetterGroupId, null);
		int cost = Math.Min(maxCost, 4);
		int costRecommendEquipUniqueId = GetCostRecommendEquipUniqueId(array, cost, allNotEquipPhantomList, needEqual: false, new List<int>());
		int num = 0;
		if (costRecommendEquipUniqueId != 0)
		{
			num += PhantomBattleModel.Instance.GetPhantomBattleData(costRecommendEquipUniqueId).GetCost();
			array[0] = costRecommendEquipUniqueId;
		}
		if (num >= maxCost || num == 0)
		{
			return array;
		}
		if (fetterType == EFetterGroupType.Special)
		{
			GetNewRecommendEquipUniqueIdList(roleId, recommendFetterGroupId, specialFetterSubGroupId, costRecommendEquipUniqueId, num, allNotEquipPhantomList, array, recommendInfo);
		}
		else
		{
			GetNewNormalRecommendEquipUniqueIdList(roleId, recommendFetterGroupId, costRecommendEquipUniqueId, num, recommendInfo, allNotEquipPhantomList, array);
		}
		return array;
	}

	private List<List<int>> GetOtherVisionCostPlans(int firstCost, VisionFetterRecommendInfo recommendInfo)
	{
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		int visionRecommendRuleLevel = PhantomBattleConfig.Instance.GetVisionRecommendRuleLevel();
		if (calabashLevel < 2)
		{
			if (firstCost != 1)
			{
				return new List<List<int>>
				{
					new List<int> { 1, 1, 1, 1 }
				};
			}
			return new List<List<int>>
			{
				new List<int>
				{
					PhantomBattleDefine.costListRecommendLowLevel[0],
					1,
					1,
					1
				}
			};
		}
		if (calabashLevel < visionRecommendRuleLevel)
		{
			List<int> list = new List<int>(PhantomBattleDefine.costListRecommendLowLevel);
			int num = list.IndexOf(firstCost);
			if (num >= 0)
			{
				list.RemoveAt(num);
			}
			else
			{
				list.RemoveAt(list.Count - 1);
			}
			list.Sort((int a, int b) => b - a);
			return new List<List<int>> { list };
		}
		List<ICostCombinationData> list2 = new List<ICostCombinationData>(recommendInfo.GetCostCombinations());
		list2.Sort((ICostCombinationData a, ICostCombinationData b) => b.Usage - a.Usage);
		List<List<int>> list3 = new List<List<int>>();
		foreach (ICostCombinationData item in list2)
		{
			int num2 = item.Costs.IndexOf(firstCost);
			if (num2 >= 0)
			{
				List<int> list4 = new List<int>(item.Costs);
				list4.RemoveAt(num2);
				list3.Add(list4);
			}
		}
		return list3;
	}

	public int[] GetRecommendEquipUniqueIdList(int roleId, VisionFetterRecommendInfo recommendInfo)
	{
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		int visionRecommendRuleLevel = PhantomBattleConfig.Instance.GetVisionRecommendRuleLevel();
		int[] costArray = PhantomBattleDefine.costListRecommendLowLevel;
		if (calabashLevel >= visionRecommendRuleLevel)
		{
			costArray = PhantomBattleDefine.costListRecommendHighLevel;
		}
		int recommendFetterGroupId = recommendInfo.GetRecommendFetterGroupId();
		int specialFetterSubGroupId = recommendInfo.GetSpecialFetterSubGroupId();
		EFetterGroupType fetterType = recommendInfo.GetFetterType();
		int[] array = new int[5];
		List<IVisionFetterCount> fetterCountList = recommendInfo.GetFetterCountList();
		if (fetterCountList.Count == 3)
		{
			TryGetThreeGroupRecommendList(roleId, fetterCountList, array);
			return array;
		}
		if (fetterType == EFetterGroupType.Special)
		{
			GetSpecialRecommendEquipUniqueIdList(roleId, recommendFetterGroupId, specialFetterSubGroupId, costArray, array);
		}
		else
		{
			GetNormalRecommendEquipUniqueIdList(roleId, recommendFetterGroupId, costArray, array);
		}
		return array;
	}

	private int[] GetSpecialRecommendEquipUniqueIdList(int roleId, int fetterGroupId, int fetterGroupSubId, int[] costArray, int[] uniqueIdList)
	{
		List<PhantomBattleData> allNotEquipPhantomList = GetAllNotEquipPhantomList(roleId);
		if (allNotEquipPhantomList == null)
		{
			return uniqueIdList;
		}
		SortPhantomByRule(allNotEquipPhantomList, SpecialSortFuncList, roleId, fetterGroupId, fetterGroupSubId);
		int num = 0;
		int maxCost = PhantomBattleModel.Instance.GetMaxCost();
		int num2 = uniqueIdList.Length;
		for (int i = 0; i < num2; i++)
		{
			if (num >= maxCost)
			{
				break;
			}
			int cost = costArray[i];
			int num3 = 0;
			List<int> disableGroupIdList = (CheckSpecialEnough(uniqueIdList) ? new List<int> { fetterGroupId } : new List<int>());
			num3 = GetCostRecommendEquipUniqueId(uniqueIdList, cost, allNotEquipPhantomList, needEqual: false, disableGroupIdList);
			if (num3 != 0)
			{
				num += PhantomBattleModel.Instance.GetPhantomBattleData(num3).GetCost();
				uniqueIdList[i] = num3;
			}
		}
		return uniqueIdList;
	}

	private bool CheckSpecialEnough(int[] uniqueIdList)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int num in uniqueIdList)
		{
			if (num > 0)
			{
				int fetterGroupId = PhantomBattleModel.Instance.GetPhantomBattleData(num).GetFetterGroupId();
				if (!dictionary.TryGetValue(fetterGroupId, out var value))
				{
					value = 0;
				}
				dictionary[fetterGroupId] = value + 1;
			}
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			int key = item.Key;
			int value2 = item.Value;
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(key);
			if (fetterGroupById.FetterType == 1)
			{
				int fetterGroupMaxCountById = PhantomBattleConfig.Instance.GetFetterGroupMaxCountById(key);
				if (value2 >= fetterGroupMaxCountById)
				{
					return true;
				}
			}
		}
		return false;
	}

	private int[] GetNormalRecommendEquipUniqueIdList(int roleId, int fetterGroupId, int[] costArray, int[] uniqueIdList)
	{
		List<PhantomBattleData> allNotEquipPhantomList = GetAllNotEquipPhantomList(roleId);
		if (allNotEquipPhantomList == null)
		{
			return uniqueIdList;
		}
		SortPhantomByRule(allNotEquipPhantomList, NormalSortFuncList, roleId, fetterGroupId, null);
		int num = uniqueIdList.Length;
		int num2 = 0;
		int maxCost = PhantomBattleModel.Instance.GetMaxCost();
		for (int i = 0; i < num; i++)
		{
			if (num2 >= maxCost)
			{
				break;
			}
			int cost = costArray[i];
			int costRecommendEquipUniqueId = GetCostRecommendEquipUniqueId(uniqueIdList, cost, allNotEquipPhantomList, needEqual: true, new List<int>());
			if (costRecommendEquipUniqueId != 0)
			{
				num2 += PhantomBattleModel.Instance.GetPhantomBattleData(costRecommendEquipUniqueId).GetCost();
				uniqueIdList[i] = costRecommendEquipUniqueId;
			}
		}
		return uniqueIdList;
	}

	private int GetCostRecommendEquipUniqueId(int[] currentSelectUniqueIdArray, int cost, List<PhantomBattleData> unEquipVisionArray, bool needEqual, List<int> disableGroupIdList)
	{
		List<int> list = new List<int>();
		HashSet<(int, int)> hashSet = new HashSet<(int, int)>();
		foreach (int uniqueId in currentSelectUniqueIdArray)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			if (phantomBattleData != null)
			{
				list.Add(phantomBattleData.GetMonsterId());
				hashSet.Add((phantomBattleData.GetMonsterId(), phantomBattleData.GetFetterGroupId()));
			}
		}
		int count = unEquipVisionArray.Count;
		int num = 0;
		List<int> list2 = new List<int>();
		for (int j = 0; j < count; j++)
		{
			PhantomBattleData phantomBattleData2 = unEquipVisionArray[j];
			if ((phantomBattleData2 != null && Array.IndexOf(currentSelectUniqueIdArray, phantomBattleData2.GetUniqueId()) >= 0) || (needEqual ? (phantomBattleData2.GetCost() != cost) : (phantomBattleData2.GetCost() > cost)) || disableGroupIdList.Contains(phantomBattleData2.GetFetterGroupId()))
			{
				continue;
			}
			int monsterId = phantomBattleData2.GetMonsterId();
			if (phantomBattleData2.GetPhantomLevel() != 0 || !hashSet.Contains((monsterId, phantomBattleData2.GetFetterGroupId())))
			{
				if (!list.Contains(monsterId))
				{
					num = phantomBattleData2.GetUniqueId();
					break;
				}
				list2.Add(phantomBattleData2.GetUniqueId());
			}
		}
		if (num == 0 && list2.Count > 0)
		{
			num = list2[0];
		}
		return num;
	}

	private List<PhantomBattleData>? GetAllNotEquipPhantomList(int roleId)
	{
		List<PhantomItemData> phantomItemDataList = InventoryModel.Instance.GetPhantomItemDataList();
		if (phantomItemDataList.Count == 0)
		{
			return null;
		}
		List<PhantomBattleData> list = new List<PhantomBattleData>();
		foreach (PhantomItemData item in phantomItemDataList)
		{
			if (!PhantomBattleModel.Instance.CheckPhantomIsEquip(item.GetUniqueId()))
			{
				PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(item.GetUniqueId());
				list.Add(phantomBattleData);
			}
		}
		foreach (int incrId in PhantomBattleModel.Instance.GetBattleDataById(roleId).GetIncrIdList())
		{
			PhantomBattleData phantomBattleData2 = PhantomBattleModel.Instance.GetPhantomBattleData(incrId);
			if (phantomBattleData2 != null)
			{
				list.Add(phantomBattleData2);
			}
		}
		return list;
	}

	private int SortByFetterGroupId(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		bool flag = a.GetFetterGroupId() == fetterGroupId;
		bool flag2 = b.GetFetterGroupId() == fetterGroupId;
		if (flag && !flag2)
		{
			return -1;
		}
		if (flag2 && !flag)
		{
			return 1;
		}
		return 0;
	}

	private int SortByQuality(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		return b.GetQuality() - a.GetQuality();
	}

	private int SortByMainProp(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		bool hasRecommendMainProp = SortMetricCache[a.GetUniqueId()].HasRecommendMainProp;
		bool hasRecommendMainProp2 = SortMetricCache[b.GetUniqueId()].HasRecommendMainProp;
		if (hasRecommendMainProp && !hasRecommendMainProp2)
		{
			return -1;
		}
		if (hasRecommendMainProp2 && !hasRecommendMainProp)
		{
			return 1;
		}
		return 0;
	}

	private int SortBySubProp(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		bool hasRecommendSubProp = SortMetricCache[a.GetUniqueId()].HasRecommendSubProp;
		bool hasRecommendSubProp2 = SortMetricCache[b.GetUniqueId()].HasRecommendSubProp;
		if (hasRecommendSubProp && !hasRecommendSubProp2)
		{
			return -1;
		}
		if (hasRecommendSubProp2 && !hasRecommendSubProp)
		{
			return 1;
		}
		return 0;
	}

	private int SortBySubPropRecommendCount(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		List<AttrRecommendInfo> subRecommend = Instance.GetRoleCostAttrRecommendInfo(roleId, a.GetCost())?.GetSubAttrRecommendInfo();
		if (subRecommend == null || subRecommend.Count == 0)
		{
			return 0;
		}
		int num = CountMatch(SortMetricCache[a.GetUniqueId()].SubPropConfigs);
		return CountMatch(SortMetricCache[b.GetUniqueId()].SubPropConfigs) - num;
		int CountMatch(List<(int AddType, int PropId)> configs)
		{
			int num2 = 0;
			foreach (var config in configs)
			{
				foreach (AttrRecommendInfo item in subRecommend)
				{
					if (config.AddType == item.GetAddType() && config.PropId == item.GetAttrId())
					{
						num2++;
						break;
					}
				}
			}
			return num2;
		}
	}

	private int SortByLevel(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		return b.GetPhantomLevel() - a.GetPhantomLevel();
	}

	private int SortByEquipState(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		int uniqueId = a.GetUniqueId();
		bool flag = false;
		for (int i = 0; i < equipIdNow.Count; i++)
		{
			if (equipIdNow[i] == uniqueId)
			{
				flag = true;
				break;
			}
		}
		int uniqueId2 = b.GetUniqueId();
		bool flag2 = false;
		for (int j = 0; j < equipIdNow.Count; j++)
		{
			if (equipIdNow[j] == uniqueId2)
			{
				flag2 = true;
				break;
			}
		}
		if (flag && !flag2)
		{
			return -1;
		}
		if (flag2 && !flag)
		{
			return 1;
		}
		return 0;
	}

	private int SortByConfigId(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		return b.GetConfigId() - a.GetConfigId();
	}

	private int GetGroupSpecialValue(PhantomBattleData data, int fetterGroupId, int? subGroupId)
	{
		int fetterGroupId2 = data.GetFetterGroupId();
		if (fetterGroupId2 == fetterGroupId)
		{
			return 2;
		}
		if (fetterGroupId2 == subGroupId)
		{
			return 1;
		}
		return 0;
	}

	private int SortByGroupSpecial(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		int groupSpecialValue = GetGroupSpecialValue(a, fetterGroupId, subGroupId);
		return GetGroupSpecialValue(b, fetterGroupId, subGroupId) - groupSpecialValue;
	}

	private int SortByCost(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		int cost = a.GetCost();
		return b.GetCost() - cost;
	}

	private int SortByGetTime(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		return b.GetIncrId() - a.GetIncrId();
	}

	private int SortByMainPropUsage(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		int mainPropUsage = SortMetricCache[a.GetUniqueId()].MainPropUsage;
		int mainPropUsage2 = SortMetricCache[b.GetUniqueId()].MainPropUsage;
		if (mainPropUsage == 0 && mainPropUsage2 == 0)
		{
			return 0;
		}
		return mainPropUsage2 - mainPropUsage;
	}

	private int SortBySubPropUsage(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId)
	{
		int subPropUsage = SortMetricCache[a.GetUniqueId()].SubPropUsage;
		int subPropUsage2 = SortMetricCache[b.GetUniqueId()].SubPropUsage;
		if (subPropUsage == 0 && subPropUsage2 == 0)
		{
			return 0;
		}
		return subPropUsage2 - subPropUsage;
	}

	private int CalculateAttrUsageSum(List<int> attrIds, List<AttrRecommendInfo> recommendList)
	{
		if (attrIds.Count == 0 || recommendList.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int attrId in attrIds)
		{
			AttrRecommendInfo attrRecommendInfo = recommendList.Find((AttrRecommendInfo item) => item.GetAttrId() == attrId);
			if (attrRecommendInfo != null)
			{
				num += attrRecommendInfo.GetUsage();
			}
		}
		return num;
	}

	private List<int> GetMainAttrIdsFromPhantom(PhantomBattleData phantom)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomPropInfo> phantomMainProp = phantom.GetPhantomMainProp();
		if (phantomMainProp.Count == 0)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (PhantomPropInfo item in phantomMainProp)
		{
			int phantomPropId = item.PhantomPropId;
			if (phantomPropId != 0)
			{
				PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(phantomPropId);
				if (phantomMainPropertyItemId.PropId == 0)
				{
					Log.Instance.Error((ELogModule)59, (ELogAuthor)91, "获取幻象主属性配置失败，请检查配置表", new ReadOnlySpan<(string, object)>(("mainPropId", (object)phantomPropId)));
				}
				else
				{
					list.Add(phantomMainPropertyItemId.PropId);
				}
			}
		}
		return list;
	}

	private List<int> GetSubAttrIdsFromPhantom(PhantomBattleData phantom)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomPropInfo> phantomSubProp = phantom.GetPhantomSubProp();
		List<int> list = new List<int>();
		foreach (PhantomPropInfo item in phantomSubProp)
		{
			int phantomPropId = item.PhantomPropId;
			if (phantomPropId != 0)
			{
				PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(phantomPropId);
				if (phantomSubPropertyById.PropId != 0)
				{
					list.Add(phantomSubPropertyById.PropId);
				}
			}
		}
		return list;
	}

	private void SortPhantomByRule(List<PhantomBattleData> dataList, List<TPhantomSortFunction> ruleList, int roleId, int fetterGroupId, int? subGroupId)
	{
		List<int> uniqueIdListNow = PhantomBattleModel.Instance.GetBattleDataById(roleId).GetIncrIdList();
		BuildSortMetricCache(dataList, roleId);
		dataList.Sort((PhantomBattleData aData, PhantomBattleData bData) =>
		{
			foreach (TPhantomSortFunction rule in ruleList)
			{
				int num = rule(aData, bData, roleId, fetterGroupId, uniqueIdListNow, subGroupId);
				if (num != 0)
				{
					return num;
				}
			}
			return 0;
		});
		SortMetricCache.Clear();
	}

	private void BuildSortMetricCache(List<PhantomBattleData> dataList, int roleId)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		SortMetricCache.Clear();
		foreach (PhantomBattleData data in dataList)
		{
			VisionAttrRecommendInfo? roleCostAttrRecommendInfo = GetRoleCostAttrRecommendInfo(roleId, data.GetCost());
			List<AttrRecommendInfo> list = roleCostAttrRecommendInfo?.GetMainAttrRecommendInfo() ?? new List<AttrRecommendInfo>();
			List<AttrRecommendInfo> list2 = roleCostAttrRecommendInfo?.GetSubAttrRecommendInfo() ?? new List<AttrRecommendInfo>();
			List<(int, int)> list3 = new List<(int, int)>();
			foreach (PhantomPropInfo item in data.GetPhantomSubProp())
			{
				PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(item.PhantomPropId);
				list3.Add((phantomSubPropertyById.AddType, phantomSubPropertyById.PropId));
			}
			bool hasRecommendMainProp = false;
			foreach (PhantomPropInfo item2 in data.GetPhantomMainProp())
			{
				PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(item2.PhantomPropId);
				bool flag = false;
				foreach (AttrRecommendInfo item3 in list)
				{
					if (phantomMainPropertyItemId.AddType == item3.GetAddType() && phantomMainPropertyItemId.PropId == item3.GetAttrId())
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					hasRecommendMainProp = true;
					break;
				}
			}
			bool flag2 = false;
			foreach (var item4 in list3)
			{
				foreach (AttrRecommendInfo item5 in list2)
				{
					if (item4.Item1 == item5.GetAddType() && item4.Item2 == item5.GetAttrId())
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					break;
				}
			}
			int mainPropUsage = CalculateAttrUsageSum(GetMainAttrIdsFromPhantom(data), list);
			int subPropUsage = CalculateAttrUsageSum(GetSubAttrIdsFromPhantom(data), list2);
			SortMetricCache[data.GetUniqueId()] = new PhantomSortMetric
			{
				HasRecommendMainProp = hasRecommendMainProp,
				HasRecommendSubProp = flag2,
				MainPropUsage = mainPropUsage,
				SubPropUsage = subPropUsage,
				SubPropConfigs = list3
			};
		}
	}

	public List<VisionFetterDescData> GetFetterDescByRecommendInfo(VisionFetterRecommendInfo info)
	{
		List<VisionFetterDescData> list = new List<VisionFetterDescData>();
		foreach (IVisionFetterCount fetterCount in info.GetFetterCountList())
		{
			VisionFetterDescData visionFetterDescData = new VisionFetterDescData();
			visionFetterDescData.Key = fetterCount.Count;
			visionFetterDescData.Value = fetterCount.FetterId;
			list.Add(visionFetterDescData);
		}
		return list;
	}

	private void TryGetThreeGroupRecommendList(int roleId, List<IVisionFetterCount> fetterList, int[] uniqueIdList)
	{
		int fetterMainGroup = 0;
		int num = 0;
		int num2 = 0;
		foreach (IVisionFetterCount fetter in fetterList)
		{
			if (fetter.Count == 1)
			{
				fetterMainGroup = fetter.GroupId;
			}
			else if (num == 0)
			{
				num = fetter.GroupId;
			}
			else if (num2 == 0)
			{
				num2 = fetter.GroupId;
			}
		}
		GetThreeRecommendEquipUniqueIdList(roleId, fetterMainGroup, num, num2, uniqueIdList);
	}

	private int[] GetThreeRecommendEquipUniqueIdList(int roleId, int fetterMainGroup, int fetterGroupIdA, int fetterGroupIdB, int[] uniqueIdList)
	{
		List<PhantomBattleData> allNotEquipPhantomList = GetAllNotEquipPhantomList(roleId);
		if (allNotEquipPhantomList == null)
		{
			return uniqueIdList;
		}
		int num = 0;
		int maxCost = PhantomBattleModel.Instance.GetMaxCost();
		SortPhantomByRule(allNotEquipPhantomList, new List<TPhantomSortFunction> { SortByFetterGroupId, SortByMainProp, SortByQuality, SortByLevel, SortBySubPropRecommendCount, SortByEquipState, SortByGetTime }, roleId, fetterMainGroup, null);
		int costRecommendEquipUniqueId = GetCostRecommendEquipUniqueId(uniqueIdList, 4, allNotEquipPhantomList, needEqual: true, new List<int>());
		if (costRecommendEquipUniqueId != 0)
		{
			num += PhantomBattleModel.Instance.GetPhantomBattleData(costRecommendEquipUniqueId).GetCost();
			uniqueIdList[0] = costRecommendEquipUniqueId;
		}
		if (num >= maxCost)
		{
			return uniqueIdList;
		}
		List<(Dictionary<int, int>, Dictionary<int, int>)> list = BuildFetterCostPlanList();
		PhantomPools pools = CreateSortedPhantomPools(roleId, fetterGroupIdA, fetterGroupIdB, allNotEquipPhantomList);
		FetterPlanResult fetterPlanResult = null;
		foreach (var item3 in list)
		{
			Dictionary<int, int> item = item3.Item1;
			Dictionary<int, int> item2 = item3.Item2;
			FetterPlanResult fetterPlanResult2 = EvaluateSingleFetterPlan(item, item2, pools, costRecommendEquipUniqueId, num, maxCost);
			if (IsCandidatePlanBetter(fetterPlanResult2, fetterPlanResult, roleId))
			{
				fetterPlanResult = fetterPlanResult2;
			}
		}
		if (fetterPlanResult != null)
		{
			for (int i = 0; i < fetterPlanResult.SelectedList.Count; i++)
			{
				if (i < uniqueIdList.Length)
				{
					uniqueIdList[i] = fetterPlanResult.SelectedList[i];
				}
			}
		}
		return uniqueIdList;
	}

	private List<(Dictionary<int, int>, Dictionary<int, int>)> BuildFetterCostPlanList()
	{
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		if (calabashLevel < 2)
		{
			return new List<(Dictionary<int, int>, Dictionary<int, int>)> { (CostMap3012, CostMap3012) };
		}
		if (calabashLevel < 9)
		{
			return new List<(Dictionary<int, int>, Dictionary<int, int>)>
			{
				(CostMap3111, CostMap3012),
				(CostMap3012, CostMap3111)
			};
		}
		return new List<(Dictionary<int, int>, Dictionary<int, int>)>
		{
			(CostMap3111, CostMap3111),
			(CostMap3210, CostMap3012),
			(CostMap3012, CostMap3210)
		};
	}

	private PhantomPools CreateSortedPhantomPools(int roleId, int fetterGroupIdA, int fetterGroupIdB, List<PhantomBattleData> notEquipPhantomList)
	{
		List<PhantomBattleData> list = notEquipPhantomList.FindAll((PhantomBattleData data) => data.GetFetterGroupId() == fetterGroupIdA);
		List<PhantomBattleData> list2 = list.FindAll((PhantomBattleData data) => data.GetIfHaveRecommendMainProp(roleId));
		List<PhantomBattleData> list3 = list.FindAll((PhantomBattleData data) => !data.GetIfHaveRecommendMainProp(roleId));
		List<PhantomBattleData> list4 = notEquipPhantomList.FindAll((PhantomBattleData data) => data.GetFetterGroupId() == fetterGroupIdB);
		List<PhantomBattleData> list5 = list4.FindAll((PhantomBattleData data) => data.GetIfHaveRecommendMainProp(roleId));
		List<PhantomBattleData> list6 = list4.FindAll((PhantomBattleData data) => !data.GetIfHaveRecommendMainProp(roleId));
		List<PhantomBattleData> list7 = notEquipPhantomList.FindAll((PhantomBattleData data) => data.GetFetterGroupId() != fetterGroupIdA && data.GetFetterGroupId() != fetterGroupIdB);
		SortPhantomByRule(list2, new List<TPhantomSortFunction> { SortByQuality, SortByMainPropUsage, SortByLevel, SortBySubPropRecommendCount, SortBySubPropUsage, SortByEquipState, SortByGetTime }, roleId, fetterGroupIdA, null);
		SortPhantomByRule(list5, new List<TPhantomSortFunction> { SortByQuality, SortByMainPropUsage, SortByLevel, SortBySubPropRecommendCount, SortBySubPropUsage, SortByEquipState, SortByGetTime }, roleId, fetterGroupIdB, null);
		SortPhantomByRule(list3, new List<TPhantomSortFunction> { SortByQuality, SortByLevel, SortBySubPropRecommendCount, SortBySubPropUsage, SortByEquipState, SortByGetTime }, roleId, fetterGroupIdA, null);
		SortPhantomByRule(list6, new List<TPhantomSortFunction> { SortByQuality, SortByLevel, SortBySubPropRecommendCount, SortBySubPropUsage, SortByEquipState, SortByGetTime }, roleId, fetterGroupIdB, null);
		SortPhantomByRule(list7, new List<TPhantomSortFunction> { SortByQuality, SortByLevel, SortByGetTime }, roleId, 0, null);
		return new PhantomPools
		{
			HighGroupA = list2,
			MidGroupA = list3,
			HighGroupB = list5,
			MidGroupB = list6,
			GroupC = list7
		};
	}

	private FetterPlanResult EvaluateSingleFetterPlan(Dictionary<int, int> costMapA, Dictionary<int, int> costMapB, PhantomPools pools, int currentSelectUniqueId, int currentSelectCost, int maxCost)
	{
		int num = 0;
		List<int> list = new List<int> { currentSelectUniqueId };
		int num2 = currentSelectCost;
		foreach (var (dictionary, unEquipVisionArray, unEquipVisionArray2) in new List<(Dictionary<int, int>, List<PhantomBattleData>, List<PhantomBattleData>)>
		{
			(costMapA, pools.HighGroupA, pools.MidGroupA),
			(costMapB, pools.HighGroupB, pools.MidGroupB)
		})
		{
			foreach (KeyValuePair<int, int> item in dictionary)
			{
				int key = item.Key;
				int value = item.Value;
				for (int i = 0; i < value; i++)
				{
					if (num2 >= maxCost)
					{
						break;
					}
					int costRecommendEquipUniqueId = GetCostRecommendEquipUniqueId(list.ToArray(), key, unEquipVisionArray, needEqual: true, new List<int>());
					if (costRecommendEquipUniqueId != 0)
					{
						num++;
						num2 += PhantomBattleModel.Instance.GetPhantomBattleData(costRecommendEquipUniqueId).GetCost();
						list.Add(costRecommendEquipUniqueId);
						continue;
					}
					costRecommendEquipUniqueId = GetCostRecommendEquipUniqueId(list.ToArray(), key, unEquipVisionArray2, needEqual: true, new List<int>());
					if (costRecommendEquipUniqueId != 0)
					{
						num2 += PhantomBattleModel.Instance.GetPhantomBattleData(costRecommendEquipUniqueId).GetCost();
						list.Add(costRecommendEquipUniqueId);
						continue;
					}
					costRecommendEquipUniqueId = GetCostRecommendEquipUniqueId(list.ToArray(), key, pools.GroupC, needEqual: true, new List<int>());
					if (costRecommendEquipUniqueId != 0)
					{
						num -= 10;
						num2 += PhantomBattleModel.Instance.GetPhantomBattleData(costRecommendEquipUniqueId).GetCost();
						list.Add(costRecommendEquipUniqueId);
					}
				}
			}
		}
		return new FetterPlanResult
		{
			Score = num,
			SelectedList = list
		};
	}

	private bool IsCandidatePlanBetter(FetterPlanResult candidate, FetterPlanResult? best, int roleId)
	{
		if (best == null)
		{
			return true;
		}
		if (candidate.Score != best.Score)
		{
			return candidate.Score > best.Score;
		}
		(int, int, int) tuple = ComputePlanTieMetrics(candidate.SelectedList, roleId);
		(int, int, int) tuple2 = ComputePlanTieMetrics(best.SelectedList, roleId);
		if (tuple.Item1 != tuple2.Item1)
		{
			return tuple.Item1 > tuple2.Item1;
		}
		if (tuple.Item2 != tuple2.Item2)
		{
			return tuple.Item2 > tuple2.Item2;
		}
		if (tuple.Item3 != tuple2.Item3)
		{
			return tuple.Item3 > tuple2.Item3;
		}
		return false;
	}

	private (int FiveStarCount, int TotalLevel, int SubPropHitCount) ComputePlanTieMetrics(List<int> selectedList, int roleId)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (int selected in selectedList)
		{
			if (selected <= 0)
			{
				continue;
			}
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(selected);
			if (phantomBattleData != null)
			{
				if (phantomBattleData.GetQuality() == 5)
				{
					num++;
				}
				num2 += phantomBattleData.GetPhantomLevel();
				num3 += GetPhantomSubPropRecommendHitCount(phantomBattleData, roleId);
			}
		}
		return (FiveStarCount: num, TotalLevel: num2, SubPropHitCount: num3);
	}

	private int GetPhantomSubPropRecommendHitCount(PhantomBattleData data, int roleId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<AttrRecommendInfo> list = GetRoleCostAttrRecommendInfo(roleId, data.GetCost())?.GetSubAttrRecommendInfo();
		if (list == null || list.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (PhantomPropInfo item in data.GetPhantomSubProp())
		{
			PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(item.PhantomPropId);
			foreach (AttrRecommendInfo item2 in list)
			{
				if (phantomSubPropertyById.AddType == item2.GetAddType() && phantomSubPropertyById.PropId == item2.GetAttrId())
				{
					num++;
					break;
				}
			}
		}
		return num;
	}

	private int[] GetNewNormalRecommendEquipUniqueIdList(int roleId, int fetterGroupId, int firstSelectUniqueId, int currentSelectCost, VisionFetterRecommendInfo recommendInfo, List<PhantomBattleData> notEquipPhantomList, int[] uniqueIdList)
	{
		if (firstSelectUniqueId == 0)
		{
			return uniqueIdList;
		}
		int maxCost = PhantomBattleModel.Instance.GetMaxCost();
		int num = currentSelectCost;
		int cost = PhantomBattleModel.Instance.GetPhantomBattleData(firstSelectUniqueId).GetCost();
		List<List<int>> otherVisionCostPlans = GetOtherVisionCostPlans(cost, recommendInfo);
		if (otherVisionCostPlans.Count == 0)
		{
			return uniqueIdList;
		}
		List<int> list = otherVisionCostPlans[0];
		SortPhantomByRule(notEquipPhantomList, new List<TPhantomSortFunction> { SortByFetterGroupId, SortByQuality, SortByMainProp, SortByLevel, SortBySubPropRecommendCount, SortBySubPropUsage, SortByGetTime }, roleId, fetterGroupId, null);
		int num2 = uniqueIdList.Length;
		for (int i = 1; i < num2; i++)
		{
			if (num >= maxCost)
			{
				break;
			}
			if (i - 1 >= list.Count)
			{
				break;
			}
			int cost2 = list[i - 1];
			int costRecommendEquipUniqueId = GetCostRecommendEquipUniqueId(uniqueIdList, cost2, notEquipPhantomList, needEqual: true, new List<int>());
			if (costRecommendEquipUniqueId != 0)
			{
				num += PhantomBattleModel.Instance.GetPhantomBattleData(costRecommendEquipUniqueId).GetCost();
				uniqueIdList[i] = costRecommendEquipUniqueId;
			}
		}
		return uniqueIdList;
	}

	public int[] GetNewRecommendEquipUniqueIdList(int roleId, int fetterGroupId, int fetterGroupSubId, int firstSelectUniqueId, int currentSelectCost, List<PhantomBattleData> notEquipPhantomList, int[] uniqueIdList, VisionFetterRecommendInfo recommendInfo)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (firstSelectUniqueId == 0)
		{
			return uniqueIdList;
		}
		int maxCost = PhantomBattleModel.Instance.GetMaxCost();
		bool isSpecial = false;
		if (firstSelectUniqueId != 0)
		{
			int fetterGroupId2 = PhantomBattleModel.Instance.GetPhantomBattleData(firstSelectUniqueId).GetFetterGroupId();
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(fetterGroupId2);
			isSpecial = fetterGroupById.FetterType == 1;
		}
		int cost = PhantomBattleModel.Instance.GetPhantomBattleData(firstSelectUniqueId).GetCost();
		List<(Dictionary<int, int>, Dictionary<int, int>)> list = BuildSpecialFetterCostPlanList(cost, isSpecial, fetterGroupId, recommendInfo);
		if (list.Count == 0)
		{
			return uniqueIdList;
		}
		PhantomPools pools = CreateSortedPhantomPools(roleId, fetterGroupId, fetterGroupSubId, notEquipPhantomList);
		FetterPlanResult fetterPlanResult = null;
		foreach (var item3 in list)
		{
			Dictionary<int, int> item = item3.Item1;
			Dictionary<int, int> item2 = item3.Item2;
			FetterPlanResult fetterPlanResult2 = EvaluateSingleFetterPlan(item, item2, pools, firstSelectUniqueId, currentSelectCost, maxCost);
			if (IsCandidatePlanBetter(fetterPlanResult2, fetterPlanResult, roleId))
			{
				fetterPlanResult = fetterPlanResult2;
			}
		}
		if (fetterPlanResult != null)
		{
			for (int i = 0; i < fetterPlanResult.SelectedList.Count; i++)
			{
				if (i < uniqueIdList.Length)
				{
					uniqueIdList[i] = fetterPlanResult.SelectedList[i];
				}
			}
		}
		return uniqueIdList;
	}

	private List<(Dictionary<int, int>, Dictionary<int, int>)> BuildSpecialFetterCostPlanList(int firstCost, bool isSpecial, int fetterGroupId, VisionFetterRecommendInfo recommendInfo)
	{
		List<IVisionFetterCount> fetterCountList = recommendInfo.GetFetterCountList();
		int num = 0;
		foreach (IVisionFetterCount item4 in fetterCountList)
		{
			if (item4.GroupId == fetterGroupId)
			{
				num = item4.Count;
				break;
			}
		}
		int num2 = num - (isSpecial ? 1 : 0);
		List<(Dictionary<int, int>, Dictionary<int, int>)> list = new List<(Dictionary<int, int>, Dictionary<int, int>)>();
		if (num2 < 0)
		{
			return list;
		}
		List<List<int>> otherVisionCostPlans = GetOtherVisionCostPlans(firstCost, recommendInfo);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (List<int> item5 in otherVisionCostPlans)
		{
			if (num2 > item5.Count)
			{
				continue;
			}
			foreach (var item6 in EnumerateCostSplits(item5, num2))
			{
				List<int> item = item6.Item1;
				List<int> item2 = item6.Item2;
				string item3 = string.Join(",", item) + "|" + string.Join(",", item2);
				if (!hashSet.Contains(item3))
				{
					hashSet.Add(item3);
					list.Add((CostArrayToMap(item), CostArrayToMap(item2)));
				}
			}
		}
		return list;
	}

	private List<(List<int>, List<int>)> EnumerateCostSplits(List<int> costs, int aSlotCount)
	{
		int n = costs.Count;
		List<(List<int>, List<int>)> result = new List<(List<int>, List<int>)>();
		HashSet<string> seen = new HashSet<string>();
		Pick(0, new List<int>());
		return result;
		void Pick(int start, List<int> picked)
		{
			if (picked.Count == aSlotCount)
			{
				HashSet<int> hashSet = new HashSet<int>(picked);
				List<int> list = new List<int>();
				List<int> list2 = new List<int>();
				for (int i = 0; i < n; i++)
				{
					if (hashSet.Contains(i))
					{
						list.Add(costs[i]);
					}
					else
					{
						list2.Add(costs[i]);
					}
				}
				list.Sort((int x, int y) => y - x);
				list2.Sort((int x, int y) => y - x);
				string item = string.Join(",", list) + "|" + string.Join(",", list2);
				if (!seen.Contains(item))
				{
					seen.Add(item);
					result.Add((list, list2));
				}
			}
			else
			{
				for (int num = start; num < n; num++)
				{
					picked.Add(num);
					Pick(num + 1, picked);
					picked.RemoveAt(picked.Count - 1);
				}
			}
		}
	}

	private Dictionary<int, int> CostArrayToMap(List<int> costs)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int cost in costs)
		{
			if (!dictionary.TryGetValue(cost, out var value))
			{
				value = 0;
			}
			dictionary[cost] = value + 1;
		}
		return dictionary;
	}

	public static VisionRecommendModel GetOrCreateInstance()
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
		_Instance = new VisionRecommendModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VisionRecommendModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
