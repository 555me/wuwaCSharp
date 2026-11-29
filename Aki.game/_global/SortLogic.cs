using System;
using System.Collections.Generic;
using Aki.Config;

public class SortLogic
{
	private readonly Dictionary<ESortDataType, CommonSort> DataMapInternal;

	public SortLogic()
	{
		DataMapInternal = new Dictionary<ESortDataType, CommonSort>
		{
			{
				ESortDataType.Role,
				new RoleSort()
			},
			{
				ESortDataType.Weapon,
				new WeaponSort()
			},
			{
				ESortDataType.ItemData,
				new ItemSort()
			},
			{
				ESortDataType.Phantom,
				new PhantomSort()
			},
			{
				ESortDataType.Cook,
				new CookSort()
			},
			{
				ESortDataType.Reagent,
				new ComposeSort()
			},
			{
				ESortDataType.Structure,
				new ComposeStructureSort()
			},
			{
				ESortDataType.Purification,
				new ComposePurificationSort()
			},
			{
				ESortDataType.Forging,
				new ForgingSort()
			},
			{
				ESortDataType.Calabash,
				new CalabashCollectSort()
			},
			{
				ESortDataType.AssemblyGrid,
				new AssemblyGridSort()
			},
			{
				ESortDataType.VisionFetter,
				new VisionFetterSort()
			},
			{
				ESortDataType.AdventureGuide,
				new AdventureGuideSort()
			},
			{
				ESortDataType.ComposeExchange,
				new ComposeExchangeSort()
			},
			{
				ESortDataType.Attribute,
				new PhantomSort()
			},
			{
				ESortDataType.FishingItem,
				new FishingItemSort()
			},
			{
				ESortDataType.DangoAbyssPlugin,
				new DangoAbyssPluginItemSort()
			},
			{
				ESortDataType.MonsterHandBook,
				new MonsterHandBookSort()
			},
			{
				ESortDataType.WeaponHandBook,
				new WeaponHandBookSort()
			},
			{
				ESortDataType.WeaponSkinHandBook,
				new WeaponSkinHandBookSort()
			},
			{
				ESortDataType.DiceGameAssembly,
				new DiceGameAssemblyItemSort()
			},
			{
				ESortDataType.PinballFormation,
				new PinballFormationSort()
			},
			{
				ESortDataType.PinballWeapon,
				new PinballWeaponSort()
			},
			{
				ESortDataType.PinballRoleSelect,
				new PinballRoleSelectSort()
			},
			{
				ESortDataType.PinballWeaponEquip,
				new PinballWeaponEquipSort()
			}
		};
	}

	public void SortDataList<T>(List<T> dataList, int configId, SortResultData resultData, params object[] parameters)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable sortConfig = SortConfig.Instance.GetSortConfig(configId);
		HashSet<int> allSelectRuleSet = resultData.GetAllSelectRuleSet();
		bool isAscending = resultData.GetIsAscending();
		Sort value = sortConfig.Value;
		ESortDataType dataId = (ESortDataType)value.DataId;
		SortDataByData(dataList, dataId, allSelectRuleSet, isAscending, parameters);
	}

	public void SortDataByData<T>(List<T> dataList, ESortDataType dataType, HashSet<int> ruleIdSet, bool isAscending, params object[] parameters)
	{
		CommonSort sortClass = DataMapInternal[dataType];
		sortClass.InitSortMap();
		dataList.Sort((T aData, T bData) =>
		{
			foreach (int item in ruleIdSet)
			{
				TSortResult sortFunctionByRuleId = sortClass.GetSortFunctionByRuleId(item);
				if (sortFunctionByRuleId != null)
				{
					int num = sortFunctionByRuleId(aData, bData, isAscending, parameters);
					if (num != 0)
					{
						return num;
					}
				}
			}
			return 0;
		});
	}
}
