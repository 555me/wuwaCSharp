using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;

[Model(0)]
public class SpecialItemModel : ModelBase
{
	private readonly Dictionary<SpecialItemDefine.ESpecialItemType, SpecialItemLogicBase> SpecialItemLogicMap = new Dictionary<SpecialItemDefine.ESpecialItemType, SpecialItemLogicBase>();

	private readonly SpecialItemDefine.ESpecialItemType[] NeedLoadSpecialItemType = Array.Empty<SpecialItemDefine.ESpecialItemType>();

	public int? TagWatchedItemId;

	public EntityHandle? TagWatchedEntityHandle;

	public HashSet<int> WatchedAllowTagIds = new HashSet<int>();

	public HashSet<int> WatchedBanTagIds = new HashSet<int>();

	private static SpecialItemModel? _Instance;

	public static SpecialItemModel Instance => _Instance;

	protected override bool OnInit()
	{
		SpecialItemDefine.ESpecialItemType[] needLoadSpecialItemType = NeedLoadSpecialItemType;
		foreach (SpecialItemDefine.ESpecialItemType eSpecialItemType in needLoadSpecialItemType)
		{
			if (SpecialItemDefine.specialItemLogic != null && SpecialItemDefine.specialItemLogic.TryGetValue(eSpecialItemType, out Type value))
			{
				SpecialItemLogicBase specialItemLogicBase = (SpecialItemLogicBase)Activator.CreateInstance(value, eSpecialItemType);
				specialItemLogicBase.Init();
				SpecialItemLogicMap.Add(eSpecialItemType, specialItemLogicBase);
			}
		}
		return true;
	}

	public SpecialItemLogicBase? GetSpecialItemLogic(SpecialItemDefine.ESpecialItemType itemType)
	{
		if (!SpecialItemConfig.Instance.GetConfig((int)itemType).HasValue)
		{
			return null;
		}
		SpecialItemLogicBase specialItemLogicBase = null;
		if (SpecialItemLogicMap.TryGetValue(itemType, out SpecialItemLogicBase value))
		{
			specialItemLogicBase = value;
		}
		if (specialItemLogicBase == null && SpecialItemDefine.specialItemLogic != null && SpecialItemDefine.specialItemLogic.TryGetValue(itemType, out Type value2))
		{
			specialItemLogicBase = (SpecialItemLogicBase)Activator.CreateInstance(value2, itemType);
		}
		return specialItemLogicBase;
	}

	public int? GetEquipSpecialItemId()
	{
		if (RouletteModel.Instance.EquipItemType == InventoryDefine.EItemType.SpecialItem)
		{
			return RouletteModel.Instance.CurrentEquipItemId;
		}
		return null;
	}

	protected override bool OnClear()
	{
		foreach (KeyValuePair<SpecialItemDefine.ESpecialItemType, SpecialItemLogicBase> item in SpecialItemLogicMap)
		{
			item.Value.Destroy();
		}
		SpecialItemLogicMap.Clear();
		return true;
	}

	public static SpecialItemModel GetOrCreateInstance()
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
		_Instance = new SpecialItemModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SpecialItemModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
