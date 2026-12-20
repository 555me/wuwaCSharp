using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class PhantomSort : CommonSort<EPhantomSortWayType>
{
	private int SortLevel(object a, object b, bool isAscending, object[]? param = null)
	{
		if ((a is ItemViewData && b is ItemViewData) || (a is PhantomItemData && b is PhantomItemData))
		{
			PhantomBattleModel instance = PhantomBattleModel.Instance;
			int uniqueId = ((a is ItemViewData) ? ((ItemViewData)a).GetUniqueId() : ((PhantomItemData)a).GetUniqueId());
			int uniqueId2 = ((b is ItemViewData) ? ((ItemViewData)b).GetUniqueId() : ((PhantomItemData)b).GetUniqueId());
			PhantomBattleData phantomBattleData = instance.GetPhantomBattleData(uniqueId);
			PhantomBattleData phantomBattleData2 = instance.GetPhantomBattleData(uniqueId2);
			if (phantomBattleData.GetPhantomLevel() != phantomBattleData2.GetPhantomLevel())
			{
				return (phantomBattleData2.GetPhantomLevel() - phantomBattleData.GetPhantomLevel()) * ((!isAscending) ? 1 : (-1));
			}
			return 0;
		}
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		if (phantomItemData == phantomItemData2)
		{
			return 0;
		}
		if (phantomItemData == null)
		{
			return 1;
		}
		if (phantomItemData2 == null)
		{
			return -1;
		}
		if (phantomItemData.Level != phantomItemData2.Level)
		{
			return (phantomItemData2.Level - phantomItemData.Level) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortExp(object a, object b, bool isAscending, object[] param)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		ItemDataBase itemDataBase = a as ItemDataBase;
		ItemDataBase itemDataBase2 = b as ItemDataBase;
		PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(itemDataBase.GetUniqueId());
		PhantomDataBase phantomDataBase2 = PhantomBattleModel.Instance.GetPhantomDataBase(itemDataBase2.GetUniqueId());
		int num = 0;
		int num2 = 0;
		PhantomExpItem val;
		if (phantomDataBase != null)
		{
			num = phantomDataBase.GetExp();
		}
		else
		{
			IReadOnlyList<PhantomExpItem> phantomExpItemList = PhantomBattleConfig.Instance.GetPhantomExpItemList();
			int count = phantomExpItemList.Count;
			for (int i = 0; i < count; i++)
			{
				val = phantomExpItemList[i];
				if (val.ItemId == itemDataBase.GetConfigId())
				{
					val = phantomExpItemList[i];
					num = val.Exp;
					break;
				}
			}
		}
		if (phantomDataBase2 != null)
		{
			num2 = phantomDataBase2.GetExp();
		}
		else
		{
			IReadOnlyList<PhantomExpItem> phantomExpItemList2 = PhantomBattleConfig.Instance.GetPhantomExpItemList();
			int count2 = phantomExpItemList2.Count;
			for (int j = 0; j < count2; j++)
			{
				val = phantomExpItemList2[j];
				if (val.ItemId == itemDataBase2.GetConfigId())
				{
					val = phantomExpItemList2[j];
					num2 = val.Exp;
					break;
				}
			}
		}
		if (num != num2)
		{
			return (num2 - num) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortExpFirst(object a, object b, bool isAscending, object[] param)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ItemDataBase itemDataBase = a as ItemDataBase;
		ItemDataBase itemDataBase2 = b as ItemDataBase;
		IReadOnlyList<PhantomExpItem> phantomExpItemList = PhantomBattleConfig.Instance.GetPhantomExpItemList();
		int count = phantomExpItemList.Count;
		bool flag = false;
		PhantomExpItem val;
		for (int i = 0; i < count; i++)
		{
			val = phantomExpItemList[i];
			if (val.ItemId == itemDataBase.GetConfigId())
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		for (int j = 0; j < count; j++)
		{
			val = phantomExpItemList[j];
			if (val.ItemId == itemDataBase2.GetConfigId())
			{
				flag2 = true;
				break;
			}
		}
		if (flag != flag2)
		{
			int num = (flag ? 1 : 0);
			return (flag2 ? 1 : 0) - num;
		}
		return 0;
	}

	private int SortBreach(object a, object b, bool isAscending, object[] param)
	{
		if ((a is ItemViewData && b is ItemViewData) || (a is PhantomItemData && b is PhantomItemData))
		{
			PhantomBattleModel instance = PhantomBattleModel.Instance;
			int uniqueId = ((a is ItemViewData) ? ((ItemViewData)a).GetUniqueId() : ((PhantomItemData)a).GetUniqueId());
			int uniqueId2 = ((b is ItemViewData) ? ((ItemViewData)b).GetUniqueId() : ((PhantomItemData)b).GetUniqueId());
			PhantomBattleData phantomBattleData = instance.GetPhantomBattleData(uniqueId);
			PhantomBattleData? phantomBattleData2 = instance.GetPhantomBattleData(uniqueId2);
			List<PhantomPropInfo> phantomSubProp = phantomBattleData.GetPhantomSubProp();
			List<PhantomPropInfo> phantomSubProp2 = phantomBattleData2.GetPhantomSubProp();
			int num = ((phantomSubProp != null && phantomSubProp.Count > 0) ? 1 : 0);
			int num2 = ((phantomSubProp2 != null && phantomSubProp2.Count > 0) ? 1 : 0);
			if (num != num2)
			{
				return (num2 - num) * ((!isAscending) ? 1 : (-1));
			}
			return 0;
		}
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		if (phantomItemData == phantomItemData2)
		{
			return 0;
		}
		if (phantomItemData == null)
		{
			return 1;
		}
		if (phantomItemData2 == null)
		{
			return -1;
		}
		int isBreach = (phantomItemData.IsBreach ? 1 : 0);
		int isBreach2 = (phantomItemData2.IsBreach ? 1 : 0);
		if (isBreach != isBreach2)
		{
			return (isBreach2 - isBreach) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		if (a is CommonItemData && b is CommonItemData)
		{
			return (((CommonItemData)b).GetQuality() - ((CommonItemData)a).GetQuality()) * ((!isAscending) ? 1 : (-1));
		}
		if ((a is ItemViewData && b is ItemViewData) || (a is PhantomItemData && b is PhantomItemData))
		{
			PhantomBattleModel instance = PhantomBattleModel.Instance;
			int uniqueId = ((a is ItemViewData) ? ((ItemViewData)a).GetUniqueId() : ((PhantomItemData)a).GetUniqueId());
			int uniqueId2 = ((b is ItemViewData) ? ((ItemViewData)b).GetUniqueId() : ((PhantomItemData)b).GetUniqueId());
			PhantomBattleData phantomBattleData = instance.GetPhantomBattleData(uniqueId);
			PhantomBattleData phantomBattleData2 = instance.GetPhantomBattleData(uniqueId2);
			if (phantomBattleData.GetQuality() != phantomBattleData2.GetQuality())
			{
				return (phantomBattleData2.GetQuality() - phantomBattleData.GetQuality()) * ((!isAscending) ? 1 : (-1));
			}
			return 0;
		}
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		if (phantomItemData == phantomItemData2)
		{
			return 0;
		}
		if (phantomItemData == null)
		{
			return 1;
		}
		if (phantomItemData2 == null)
		{
			return -1;
		}
		if (phantomItemData.Quality != phantomItemData2.Quality)
		{
			return (phantomItemData2.Quality - phantomItemData.Quality) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMonsterId(object a, object b, bool isAscending, object[] param)
	{
		if ((a is ItemViewData && b is ItemViewData) || (a is PhantomItemData && b is PhantomItemData))
		{
			PhantomBattleModel instance = PhantomBattleModel.Instance;
			int uniqueId = ((a is ItemViewData) ? ((ItemViewData)a).GetUniqueId() : ((PhantomItemData)a).GetUniqueId());
			int uniqueId2 = ((b is ItemViewData) ? ((ItemViewData)b).GetUniqueId() : ((PhantomItemData)b).GetUniqueId());
			PhantomBattleData phantomBattleData = instance.GetPhantomBattleData(uniqueId);
			PhantomBattleData phantomBattleData2 = instance.GetPhantomBattleData(uniqueId2);
			if (phantomBattleData.GetConfigId() != phantomBattleData2.GetConfigId())
			{
				return (phantomBattleData2.GetConfigId() - phantomBattleData.GetConfigId()) * ((!isAscending) ? 1 : (-1));
			}
			return 0;
		}
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		if (phantomItemData == phantomItemData2)
		{
			return 0;
		}
		if (phantomItemData == null)
		{
			return 1;
		}
		if (phantomItemData2 == null)
		{
			return -1;
		}
		if (phantomItemData.MonsterId != phantomItemData2.MonsterId)
		{
			return (phantomItemData2.MonsterId - phantomItemData.MonsterId) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortUniqueId(object a, object b, bool isAscending, object[] param)
	{
		int sortIncrId = GetSortIncrId(a);
		int sortIncrId2 = GetSortIncrId(b);
		if (sortIncrId == 0 || sortIncrId2 == 0)
		{
			if (sortIncrId == sortIncrId2)
			{
				return 0;
			}
			if (sortIncrId != 0)
			{
				return -1;
			}
			return 1;
		}
		InventoryModel instance = InventoryModel.Instance;
		long num = instance.GetPhantomItemData(sortIncrId)?.GetAddTime() ?? 0;
		long num2 = instance.GetPhantomItemData(sortIncrId2)?.GetAddTime() ?? 0;
		if (num != num2)
		{
			return ((num2 > num) ? 1 : (-1)) * ((!isAscending) ? 1 : (-1));
		}
		PhantomBattleModel instance2 = PhantomBattleModel.Instance;
		PhantomBattleData phantomBattleData = instance2.GetPhantomBattleData(sortIncrId);
		PhantomBattleData phantomBattleData2 = instance2.GetPhantomBattleData(sortIncrId2);
		if (phantomBattleData != null && phantomBattleData2 != null)
		{
			if (phantomBattleData.GetConfigId() != phantomBattleData2.GetConfigId())
			{
				return (phantomBattleData2.GetConfigId() - phantomBattleData.GetConfigId()) * ((!isAscending) ? 1 : (-1));
			}
			if (phantomBattleData.GetFetterGroupId() != phantomBattleData2.GetFetterGroupId())
			{
				return (phantomBattleData2.GetFetterGroupId() - phantomBattleData.GetFetterGroupId()) * ((!isAscending) ? 1 : (-1));
			}
			List<PhantomPropInfo> phantomMainProp = phantomBattleData.GetPhantomMainProp();
			List<PhantomPropInfo> phantomMainProp2 = phantomBattleData2.GetPhantomMainProp();
			int num3 = ((phantomMainProp.Count > 0) ? phantomMainProp[0].PhantomPropId : 0);
			int num4 = ((phantomMainProp2.Count > 0) ? phantomMainProp2[0].PhantomPropId : 0);
			if (num3 != num4)
			{
				return (num4 - num3) * ((!isAscending) ? 1 : (-1));
			}
		}
		if (sortIncrId != sortIncrId2)
		{
			return (sortIncrId2 - sortIncrId) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int GetSortIncrId(object data)
	{
		if (data is ItemViewData itemViewData)
		{
			return itemViewData.GetUniqueId();
		}
		if (data is PhantomItemData phantomItemData)
		{
			return phantomItemData.GetUniqueId();
		}
		if (data is IPhantomItemData phantomItemData2)
		{
			return phantomItemData2.Id;
		}
		return 0;
	}

	private int GetPropValue(List<PhantomSortStruct> propData, int propKey, bool ifPercentage = false)
	{
		int count = propData.Count;
		for (int i = 0; i < count; i++)
		{
			if (propData[i].PhantomPropId == propKey)
			{
				if (ifPercentage && propData[i].IfPercentage)
				{
					return propData[i].Value;
				}
				if (!ifPercentage && !propData[i].IfPercentage)
				{
					return propData[i].Value;
				}
			}
		}
		return 0;
	}

	private int SortMainLife(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 10002);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 10002);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainLifePercentage(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 10002, ifPercentage: true);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 10002, ifPercentage: true);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainAttack(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 10007);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 10007);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainAttackPercentage(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 10007, ifPercentage: true);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 10007, ifPercentage: true);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainDefense(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 10010);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 10010);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainDefensePercentage(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 10010, ifPercentage: true);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 10010, ifPercentage: true);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainCrit(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 8);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 8);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainCritDamage(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 9);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 9);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainTreat(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 35);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 35);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainPhysicsDamage(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 21);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 21);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainIceAttr(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 22);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 22);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainFireAttr(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 23);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 23);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainThunderAttr(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 24);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 24);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainWindAttr(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 25);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 25);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainLightAttr(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 26);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 26);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainDarkAttr(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 27);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 27);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMainEnergy(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.MainPropMap, 11);
		int propValue2 = GetPropValue(phantomItemData2.MainPropMap, 11);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubLife(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 10002);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 10002);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubLifePercentage(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 10002, ifPercentage: true);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 10002, ifPercentage: true);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubAttack(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 10007);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 10007);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubAttackPercentage(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 10007, ifPercentage: true);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 10007, ifPercentage: true);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubDefense(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 10010);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 10010);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubDefensePercentage(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 10010, ifPercentage: true);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 10010, ifPercentage: true);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubCrit(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 8);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 8);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubCritDamage(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 9);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 9);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubTreat(object a, object b, bool isAscending, object[] param)
	{
		return 0;
	}

	private int SortSubWindAttr(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 25);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 25);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubLightAttr(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 26);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 26);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubDarkAttr(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 27);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 27);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubEnergy(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 11);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 11);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortByEquipState(object a, object b, bool isAscending, object[] param)
	{
		if ((a is ItemViewData && b is ItemViewData) || (a is PhantomItemData && b is PhantomItemData))
		{
			int uniqueId = ((a is ItemViewData) ? ((ItemViewData)a).GetUniqueId() : ((PhantomItemData)a).GetUniqueId());
			int uniqueId2 = ((b is ItemViewData) ? ((ItemViewData)b).GetUniqueId() : ((PhantomItemData)b).GetUniqueId());
			PhantomBattleData? phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			PhantomBattleData phantomBattleData2 = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId2);
			int num = ((phantomBattleData.GetEquipRoleId() > 0) ? 1 : 0);
			int num2 = ((phantomBattleData2.GetEquipRoleId() > 0) ? 1 : 0);
			if (num != num2)
			{
				return (num - num2) * ((!isAscending) ? 1 : (-1));
			}
		}
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		if (phantomItemData == phantomItemData2)
		{
			return 0;
		}
		if (phantomItemData == null)
		{
			return 1;
		}
		if (phantomItemData2 == null)
		{
			return -1;
		}
		int num3 = ((phantomItemData.Role > 0) ? 1 : 0);
		int num4 = ((phantomItemData2.Role > 0) ? 1 : 0);
		if (num3 != num4)
		{
			return (num3 - num4) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortByCurrentRole(object a, object b, bool isAscending, object[] param)
	{
		if (param.Length == 0)
		{
			return 0;
		}
		int num = (int)param[0];
		if (num <= 0)
		{
			return 0;
		}
		if ((a is ItemViewData && b is ItemViewData) || (a is PhantomItemData && b is PhantomItemData))
		{
			int uniqueId = ((a is ItemViewData) ? ((ItemViewData)a).GetUniqueId() : ((PhantomItemData)a).GetUniqueId());
			int uniqueId2 = ((b is ItemViewData) ? ((ItemViewData)b).GetUniqueId() : ((PhantomItemData)b).GetUniqueId());
			PhantomBattleData? phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			PhantomBattleData phantomBattleData2 = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId2);
			int num2 = ((phantomBattleData.GetEquipRoleId() == num) ? 1 : 0);
			int num3 = ((phantomBattleData2.GetEquipRoleId() == num) ? 1 : 0);
			if ((num2 == 1 || num3 == 1) && num2 != num3)
			{
				int num4 = num2 - num3;
				return -1 * num4;
			}
		}
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		if (phantomItemData == phantomItemData2)
		{
			return 0;
		}
		if (phantomItemData == null)
		{
			return 1;
		}
		if (phantomItemData2 == null)
		{
			return -1;
		}
		int num5 = ((phantomItemData.Role == num) ? 1 : 0);
		int num6 = ((phantomItemData2.Role == num) ? 1 : 0);
		if ((num5 == 1 || num6 == 1) && num5 != num6)
		{
			int num7 = num5 - num6;
			return -1 * num7;
		}
		return 0;
	}

	private int SortLock(object a, object b, bool isAscending, object[] param)
	{
		if ((a is ItemViewData && b is ItemViewData) || (a is PhantomItemData && b is PhantomItemData))
		{
			int uniqueId = ((a is ItemViewData) ? ((ItemViewData)a).GetUniqueId() : ((PhantomItemData)a).GetUniqueId());
			int uniqueId2 = ((b is ItemViewData) ? ((ItemViewData)b).GetUniqueId() : ((PhantomItemData)b).GetUniqueId());
			PhantomBattleData? phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			PhantomBattleData phantomBattleData2 = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId2);
			int isLock = (phantomBattleData.GetIsLock() ? 1 : 0);
			int isLock2 = (phantomBattleData2.GetIsLock() ? 1 : 0);
			if (isLock != isLock2)
			{
				return isLock - isLock2;
			}
		}
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		if (phantomItemData == phantomItemData2)
		{
			return 0;
		}
		if (phantomItemData == null)
		{
			return 1;
		}
		if (phantomItemData2 == null)
		{
			return -1;
		}
		int isLock3 = (phantomItemData.IsLock ? 1 : 0);
		int isLock4 = (phantomItemData2.IsLock ? 1 : 0);
		if (isLock3 != isLock4)
		{
			return -1 * (isLock3 - isLock4);
		}
		return 0;
	}

	private int SortDeprecateFirst(object a, object b, bool isAscending, object[] param)
	{
		return SortDeprecate(a, b, isAscending);
	}

	private int SortDeprecateLast(object a, object b, bool isAscending, object[] param)
	{
		return SortDeprecate(a, b, isAscending) * -1;
	}

	private int SortDeprecate(object a, object b, bool isAscending, object[]? param = null)
	{
		if ((a is ItemViewData && b is ItemViewData) || (a is PhantomItemData && b is PhantomItemData))
		{
			int uniqueId = ((a is ItemViewData) ? ((ItemViewData)a).GetUniqueId() : ((PhantomItemData)a).GetUniqueId());
			int uniqueId2 = ((b is ItemViewData) ? ((ItemViewData)b).GetUniqueId() : ((PhantomItemData)b).GetUniqueId());
			PhantomBattleData? phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			PhantomBattleData phantomBattleData2 = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId2);
			int num = 1;
			int num2 = 0;
			int num3 = (phantomBattleData.GetIsDeprecated() ? num : num2);
			int num4 = (phantomBattleData2.GetIsDeprecated() ? num : num2);
			if (num3 != num4)
			{
				return (num4 - num3) * (isAscending ? 1 : (-1));
			}
		}
		return 0;
	}

	private int SortRarity(object a, object b, bool isAscending, object[] param)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if ((a is ItemViewData && b is ItemViewData) || (a is PhantomItemData && b is PhantomItemData))
		{
			int uniqueId = ((a is ItemViewData) ? ((ItemViewData)a).GetUniqueId() : ((PhantomItemData)a).GetUniqueId());
			int uniqueId2 = ((b is ItemViewData) ? ((ItemViewData)b).GetUniqueId() : ((PhantomItemData)b).GetUniqueId());
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			PhantomBattleData? phantomBattleData2 = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId2);
			PhantomItem config = phantomBattleData.GetConfig();
			int rarity = config.Rarity;
			config = phantomBattleData2.GetConfig();
			int rarity2 = config.Rarity;
			if (rarity != rarity2)
			{
				return (rarity - rarity2) * (isAscending ? 1 : (-1));
			}
		}
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		if (phantomItemData == phantomItemData2)
		{
			return 0;
		}
		if (phantomItemData == null)
		{
			return 1;
		}
		if (phantomItemData2 == null)
		{
			return -1;
		}
		int rarity3 = phantomItemData.Rarity;
		int rarity4 = phantomItemData2.Rarity;
		if (rarity3 != rarity4)
		{
			return (rarity3 - rarity4) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	private int SortSkin(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int num = PhantomBattleModel.Instance.GetMonsterSkinListByMonsterId(phantomItemData.MonsterId)?.Length ?? 0;
		int num2 = PhantomBattleModel.Instance.GetMonsterSkinListByMonsterId(phantomItemData2.MonsterId)?.Length ?? 0;
		if (num != num2)
		{
			return (num2 - num) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSubComboHurt(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 14);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 14);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortNormalHurt(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 17);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 17);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortChargeHurt(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 18);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 18);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortComboReleaseHurt(object a, object b, bool isAscending, object[] param)
	{
		IPhantomItemData phantomItemData = a as IPhantomItemData;
		IPhantomItemData phantomItemData2 = b as IPhantomItemData;
		int propValue = GetPropValue(phantomItemData.SubPropMap, 19);
		int propValue2 = GetPropValue(phantomItemData2.SubPropMap, 19);
		if (propValue != propValue2)
		{
			return (propValue2 - propValue) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortQualityDescend(object a, object b, bool isAscending, object[]? param = null)
	{
		return SortQuality(a, b, isAscending: false);
	}

	private int SortLevelAscend(object a, object b, bool isAscending, object[]? param = null)
	{
		int num = SortLevel(a, b, isAscending: true);
		if (num != 0)
		{
			return num;
		}
		return SortGetExp(a, b, isAscending: true);
	}

	private int SortGetExp(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		ItemDataBase itemDataBase = a as ItemDataBase;
		ItemDataBase itemDataBase2 = b as ItemDataBase;
		PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(itemDataBase.GetUniqueId());
		PhantomDataBase phantomDataBase2 = PhantomBattleModel.Instance.GetPhantomDataBase(itemDataBase2.GetUniqueId());
		int num = 0;
		int num2 = 0;
		PhantomExpItem val;
		if (phantomDataBase != null)
		{
			num = phantomDataBase.GetEatFullExp();
		}
		else
		{
			IReadOnlyList<PhantomExpItem> phantomExpItemList = PhantomBattleConfig.Instance.GetPhantomExpItemList();
			int count = phantomExpItemList.Count;
			for (int i = 0; i < count; i++)
			{
				val = phantomExpItemList[i];
				if (val.ItemId == itemDataBase.GetConfigId())
				{
					val = phantomExpItemList[i];
					num = val.Exp;
					break;
				}
			}
		}
		if (phantomDataBase2 != null)
		{
			num2 = phantomDataBase2.GetEatFullExp();
		}
		else
		{
			IReadOnlyList<PhantomExpItem> phantomExpItemList2 = PhantomBattleConfig.Instance.GetPhantomExpItemList();
			int count2 = phantomExpItemList2.Count;
			for (int j = 0; j < count2; j++)
			{
				val = phantomExpItemList2[j];
				if (val.ItemId == itemDataBase2.GetConfigId())
				{
					val = phantomExpItemList2[j];
					num2 = val.Exp;
					break;
				}
			}
		}
		if (num != num2)
		{
			return (num2 - num) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortIdentifyNum(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemDataBase = a as ItemDataBase;
		ItemDataBase itemDataBase2 = b as ItemDataBase;
		PhantomDataBase? phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(itemDataBase.GetUniqueId());
		PhantomDataBase phantomDataBase2 = PhantomBattleModel.Instance.GetPhantomDataBase(itemDataBase2.GetUniqueId());
		int num = phantomDataBase.GetCurrentIdentifyNum() - phantomDataBase2.GetCurrentIdentifyNum();
		if (!isAscending)
		{
			return -num;
		}
		return num;
	}

	private int SortIdentifyNumDescend(object a, object b, bool isAscending, object[]? param = null)
	{
		return SortIdentifyNum(a, b, isAscending: false);
	}

	private int SortNonEquipFirst(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemDataBase itemDataBase = a as ItemDataBase;
		ItemDataBase itemDataBase2 = b as ItemDataBase;
		PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(itemDataBase.GetUniqueId());
		PhantomDataBase? phantomDataBase2 = PhantomBattleModel.Instance.GetPhantomDataBase(itemDataBase2.GetUniqueId());
		int equipRoleId = phantomDataBase.GetEquipRoleId();
		int equipRoleId2 = phantomDataBase2.GetEquipRoleId();
		if ((equipRoleId == 0 && equipRoleId2 == 0) || (equipRoleId != 0 && equipRoleId2 != 0))
		{
			return 0;
		}
		if (equipRoleId == 0)
		{
			return -1;
		}
		return 1;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EPhantomSortWayType.Level, SortLevel);
		SortMap.Add(EPhantomSortWayType.Breach, SortBreach);
		SortMap.Add(EPhantomSortWayType.Quality, SortQuality);
		SortMap.Add(EPhantomSortWayType.MonsterId, SortMonsterId);
		SortMap.Add(EPhantomSortWayType.UniqueId, SortUniqueId);
		SortMap.Add(EPhantomSortWayType.MainAttack, SortMainAttack);
		SortMap.Add(EPhantomSortWayType.MainAttackPercentage, SortMainAttackPercentage);
		SortMap.Add(EPhantomSortWayType.MainLife, SortMainLife);
		SortMap.Add(EPhantomSortWayType.MainLifePercentage, SortMainLifePercentage);
		SortMap.Add(EPhantomSortWayType.MainDefense, SortMainDefense);
		SortMap.Add(EPhantomSortWayType.MainDefensePercentage, SortMainDefensePercentage);
		SortMap.Add(EPhantomSortWayType.MainCrit, SortMainCrit);
		SortMap.Add(EPhantomSortWayType.MainCritHurt, SortMainCritDamage);
		SortMap.Add(EPhantomSortWayType.MainTreat, SortMainTreat);
		SortMap.Add(EPhantomSortWayType.MainPhysicsHurt, SortMainPhysicsDamage);
		SortMap.Add(EPhantomSortWayType.MainIceHurt, SortMainIceAttr);
		SortMap.Add(EPhantomSortWayType.MainFireHurt, SortMainFireAttr);
		SortMap.Add(EPhantomSortWayType.MainThunderHurt, SortMainThunderAttr);
		SortMap.Add(EPhantomSortWayType.MainWindHurt, SortMainWindAttr);
		SortMap.Add(EPhantomSortWayType.MainLightHurt, SortMainLightAttr);
		SortMap.Add(EPhantomSortWayType.MainDarkHurt, SortMainDarkAttr);
		SortMap.Add(EPhantomSortWayType.MainEnergy, SortMainEnergy);
		SortMap.Add(EPhantomSortWayType.SubAttack, SortSubAttack);
		SortMap.Add(EPhantomSortWayType.SubAttackPercentage, SortSubAttackPercentage);
		SortMap.Add(EPhantomSortWayType.SubLife, SortSubLife);
		SortMap.Add(EPhantomSortWayType.SubLifePercentage, SortSubLifePercentage);
		SortMap.Add(EPhantomSortWayType.SubDefense, SortSubDefense);
		SortMap.Add(EPhantomSortWayType.SubDefensePercentage, SortSubDefensePercentage);
		SortMap.Add(EPhantomSortWayType.SubCrit, SortSubCrit);
		SortMap.Add(EPhantomSortWayType.SubCritHurt, SortSubCritDamage);
		SortMap.Add(EPhantomSortWayType.SubTreat, SortSubTreat);
		SortMap.Add(EPhantomSortWayType.SubWindHurt, SortSubWindAttr);
		SortMap.Add(EPhantomSortWayType.SubLightHurt, SortSubLightAttr);
		SortMap.Add(EPhantomSortWayType.SubDarkHurt, SortSubDarkAttr);
		SortMap.Add(EPhantomSortWayType.SubEnergy, SortSubEnergy);
		SortMap.Add(EPhantomSortWayType.Exp, SortExp);
		SortMap.Add(EPhantomSortWayType.ExpItem, SortExpFirst);
		SortMap.Add(EPhantomSortWayType.EquipState, SortByEquipState);
		SortMap.Add(EPhantomSortWayType.CurrentRoleEquip, SortByCurrentRole);
		SortMap.Add(EPhantomSortWayType.Lock, SortLock);
		SortMap.Add(EPhantomSortWayType.Rarity, SortRarity);
		SortMap.Add(EPhantomSortWayType.Skin, SortSkin);
		SortMap.Add(EPhantomSortWayType.SubComboHurt, SortSubComboHurt);
		SortMap.Add(EPhantomSortWayType.SubNormalHurt, SortNormalHurt);
		SortMap.Add(EPhantomSortWayType.SubChargeHurt, SortChargeHurt);
		SortMap.Add(EPhantomSortWayType.SubComboReleaseHurt, SortComboReleaseHurt);
		SortMap.Add(EPhantomSortWayType.DeprecateFirst, SortDeprecateFirst);
		SortMap.Add(EPhantomSortWayType.DeprecateLast, SortDeprecateLast);
		SortMap.Add(EPhantomSortWayType.QualityFiveFirst, SortQualityDescend);
		SortMap.Add(EPhantomSortWayType.LevelOneFirst, SortLevelAscend);
		SortMap.Add(EPhantomSortWayType.SortGetExp, SortGetExp);
		SortMap.Add(EPhantomSortWayType.IdentifyNumHighFirst, SortIdentifyNumDescend);
		SortMap.Add(EPhantomSortWayType.NonEquipFirst, SortNonEquipFirst);
	}
}
