using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;

[Model(0)]
public class ItemUseLogicModel : ModelBase
{
	private readonly List<ItemUseLogicBase> HardCodedIdUseLogicList = new List<ItemUseLogicBase>();

	private readonly Dictionary<InventoryDefine.EItemType, ItemUseLogicBase> UseLogicByItemTypeMap = new Dictionary<InventoryDefine.EItemType, ItemUseLogicBase>();

	private readonly List<ItemUseLogicBase> CommonItemUseLogicList = new List<ItemUseLogicBase>();

	private static ItemUseLogicModel? _Instance;

	public static ItemUseLogicModel Instance => _Instance;

	protected override bool OnInit()
	{
		HardCodedIdUseLogicList.Add(new PowerItemUseLogic());
		HardCodedIdUseLogicList.Add(new StudentCardItemUseLogic());
		HardCodedIdUseLogicList.Add(new BattlePassItemUseLogic());
		HardCodedIdUseLogicList.Add(new BrochureItemUseLogic());
		UseLogicByItemTypeMap.Add(InventoryDefine.EItemType.Ornament, new OrnamentItemUseLogic());
		UseLogicByItemTypeMap.Add(InventoryDefine.EItemType.Gift, new GiftItemUseLogic());
		UseLogicByItemTypeMap.Add(InventoryDefine.EItemType.BirthdayItem, new BirthdayItemUseLogic());
		UseLogicByItemTypeMap.Add(InventoryDefine.EItemType.PayShopCoupon, new PayShopCouponItemUseLogic());
		UseLogicByItemTypeMap.Add(InventoryDefine.EItemType.ShipTowerBuff, new ShipTowerItemUseLogic());
		CommonItemUseLogicList.Add(new BuffEquipItemUseLogic());
		CommonItemUseLogicList.Add(new MonthCardItemUseLogic());
		CommonItemUseLogicList.Add(new VisionRefineItemUseLogic());
		CommonItemUseLogicList.Add(new VisionRefineSubItemUseLogic());
		CommonItemUseLogicList.Add(new BuffItemUseLogic());
		CommonItemUseLogicList.Add(new UiPlayItemUseLogic());
		return true;
	}

	protected override bool OnClear()
	{
		HardCodedIdUseLogicList.Clear();
		UseLogicByItemTypeMap.Clear();
		CommonItemUseLogicList.Clear();
		return true;
	}

	public ItemUseLogicBase? Resolve(int itemId)
	{
		ItemUseLogicBase itemUseLogicBase = ResolveByList(HardCodedIdUseLogicList, itemId);
		if (itemUseLogicBase != null)
		{
			return itemUseLogicBase;
		}
		ItemUseLogicBase itemUseLogicBase2 = ResolveByItemType(itemId);
		if (itemUseLogicBase2 != null)
		{
			return itemUseLogicBase2;
		}
		return ResolveByCommonItemField(itemId);
	}

	private ItemUseLogicBase? ResolveByItemType(int itemId)
	{
		InventoryDefine.EItemType? eItemType = InventoryConfig.Instance.GetItemConfigData(itemId)?.ItemType;
		if (!eItemType.HasValue)
		{
			return null;
		}
		return UseLogicByItemTypeMap.GetValueOrDefault(eItemType.Value);
	}

	private ItemUseLogicBase? ResolveByCommonItemField(int itemId)
	{
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId) != InventoryDefine.EItemDataType.CommonItem)
		{
			return null;
		}
		return ResolveByList(CommonItemUseLogicList, itemId);
	}

	private static ItemUseLogicBase? ResolveByList(List<ItemUseLogicBase> useLogicList, int itemId)
	{
		foreach (ItemUseLogicBase useLogic in useLogicList)
		{
			if (useLogic.IsMatch(itemId))
			{
				return useLogic;
			}
		}
		return null;
	}

	public static ItemUseLogicModel GetOrCreateInstance()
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
		_Instance = new ItemUseLogicModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemUseLogicModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
