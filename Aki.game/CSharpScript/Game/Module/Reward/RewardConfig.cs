using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.Reward;

[Config(0)]
public class RewardConfig : ConfigBase
{
	private int? AdsorptionSpeed;

	private int? AdsorptionMaxTime;

	private int? DropHeightProtect;

	private float? DropBounceCoefficient;

	private float? DropFriction;

	private int? DropPickUpRange;

	private int? DropPickUpInBagRange;

	private int? AdsorptionAcceleration;

	private int? FallToGroundSpeed;

	private int? DropChestOffsetZ;

	private int? DropBornRadius;

	private int? DropRotationProtectTime;

	private static RewardConfig? _Instance;

	public static RewardConfig Instance => _Instance;

	public Nullable GetDropPackage(int id)
	{
		return ConfigDropPackageById.GetConfig(id, true);
	}

	public Dictionary<int, int>? GetDropPackagePreview(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDropPackageById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return null;
		}
		DropPackage value = config.Value;
		return value.DropPreview();
	}

	public List<TItem> GetDropPackagePreviewItemList(int id)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		Nullable config = ConfigDropPackageById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return list;
		}
		DropPackage value = config.Value;
		foreach (DicIntInt item in value.DropPreviewIter())
		{
			DicIntInt current = item;
			int key = current.Key;
			int value2 = current.Value;
			list.Add(new TItem(new InventoryDefine.GetItemData(key, 0), value2));
		}
		return list;
	}

	public List<TItem> GetDropPackagePreviewItemListByIdList(IReadOnlyList<int> idList)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int id in idList)
		{
			foreach (TItem dropPackagePreviewItem in GetDropPackagePreviewItemList(id))
			{
				int itemId = dropPackagePreviewItem.ItemData.ItemId;
				int count = dropPackagePreviewItem.Count;
				if (!dictionary.TryAdd(itemId, count))
				{
					dictionary[itemId] += count;
				}
			}
		}
		CSharpScript.Game.Module.Item.ItemConfig itemConfig = CSharpScript.Game.Module.Item.ItemConfig.Instance;
		List<TItem> list = new List<TItem>(dictionary.Count);
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			list.Add(new TItem
			{
				ItemData = new InventoryDefine.GetItemData(item.Key, 0),
				Count = item.Value
			});
		}
		list.Sort((TItem a, TItem b) =>
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = itemConfig.GetConfig(a.ItemData.ItemId);
			Nullable config2 = itemConfig.GetConfig(b.ItemData.ItemId);
			if (config.HasValue && config2.HasValue)
			{
				ItemInfo value = config.Value;
				int qualityId = value.QualityId;
				value = config2.Value;
				if (qualityId != value.QualityId)
				{
					value = config2.Value;
					int qualityId2 = value.QualityId;
					value = config.Value;
					return qualityId2 - value.QualityId;
				}
			}
			return a.ItemData.ItemId - b.ItemData.ItemId;
		});
		return list;
	}

	public Nullable GetDropShowPlan(int id)
	{
		return ConfigDropShowPlanById.GetConfig(id, true);
	}

	public int GetSpeed()
	{
		if (!AdsorptionSpeed.HasValue)
		{
			AdsorptionSpeed = ConfigCommonParamById.GetIntConfig("adsorption_speed").Value;
		}
		return AdsorptionSpeed.Value;
	}

	public int GetMaxAdsorption()
	{
		if (!AdsorptionMaxTime.HasValue)
		{
			AdsorptionMaxTime = ConfigCommonParamById.GetIntConfig("adsorption_time").Value;
		}
		return AdsorptionMaxTime.Value;
	}

	public int GetHeightProtect()
	{
		if (!DropHeightProtect.HasValue)
		{
			DropHeightProtect = ConfigCommonParamById.GetIntConfig("drop_height_protect").Value;
		}
		return DropHeightProtect.Value;
	}

	public float GetRestitution()
	{
		if (!DropBounceCoefficient.HasValue)
		{
			DropBounceCoefficient = ConfigCommonParamById.GetFloatConfig("drop_bounce_coefficient").Value;
		}
		return DropBounceCoefficient.Value;
	}

	public float GetFriction()
	{
		if (!DropFriction.HasValue)
		{
			DropFriction = ConfigCommonParamById.GetFloatConfig("drop_friction").Value;
		}
		return DropFriction.Value;
	}

	public int GetDropItemPickUpRange()
	{
		if (!DropPickUpRange.HasValue)
		{
			DropPickUpRange = ConfigCommonParamById.GetIntConfig("drop_item_pickup_range").Value;
		}
		return DropPickUpRange.Value;
	}

	public int GetPickUpInBagRange()
	{
		if (!DropPickUpInBagRange.HasValue)
		{
			DropPickUpInBagRange = ConfigCommonParamById.GetIntConfig("drop_pickup_in_bag_range").Value;
		}
		return DropPickUpInBagRange.Value;
	}

	public int GetDropItemAcceleration()
	{
		if (!AdsorptionAcceleration.HasValue)
		{
			AdsorptionAcceleration = ConfigCommonParamById.GetIntConfig("adsorption_acceleration").Value;
		}
		return AdsorptionAcceleration.Value;
	}

	public int GetFallToGroundSpeed()
	{
		if (!FallToGroundSpeed.HasValue)
		{
			FallToGroundSpeed = ConfigCommonParamById.GetIntConfig("drop_fall_ground_speed").Value;
		}
		return FallToGroundSpeed.Value;
	}

	public int GetDropChestOffsetZ()
	{
		if (!DropChestOffsetZ.HasValue)
		{
			DropChestOffsetZ = ConfigCommonParamById.GetIntConfig("drop_chest_zaxis_offset").Value;
		}
		return DropChestOffsetZ.Value;
	}

	public int GetDropBornRadius()
	{
		if (!DropBornRadius.HasValue)
		{
			DropBornRadius = ConfigCommonParamById.GetIntConfig("drop_born_radius").Value;
		}
		return DropBornRadius.Value;
	}

	public int GetDropRotationProtectTime()
	{
		if (!DropRotationProtectTime.HasValue)
		{
			DropRotationProtectTime = ConfigCommonParamById.GetIntConfig("drop_lock_rotation_time").Value;
		}
		return DropRotationProtectTime.Value;
	}

	public List<TItem> GetMergedDropPackagePreviewItemList(int[] dropPackageIdList)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		if (dropPackageIdList == null)
		{
			return list;
		}
		foreach (int id in dropPackageIdList)
		{
			Nullable dropPackage = GetDropPackage(id);
			object obj;
			if (!dropPackage.HasValue)
			{
				obj = null;
			}
			else
			{
				DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
				obj = valueOrDefault.DropPreviewIter();
			}
			IEnumerable<DicIntInt> enumerable = (IEnumerable<DicIntInt>)obj;
			if (enumerable == null)
			{
				continue;
			}
			foreach (DicIntInt item2 in enumerable)
			{
				DicIntInt current = item2;
				TItem item = new TItem(new InventoryDefine.GetItemData(current.Key, 0), current.Value);
				list.Add(item);
			}
		}
		return list;
	}

	public int GetLowModeCount()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("into_bag_list_low_count");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)8, "慢速模式最大数量无法找到, 请检测c.参数字段\"into_bag_list_low_count\"", default(ReadOnlySpan<(string, object)>));
		}
		if (!intConfig.HasValue || intConfig.Value < 0)
		{
			return 1;
		}
		return intConfig.Value;
	}

	public int GetFastModeCount()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("into_bag_list_fast_count");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)8, "快速模式最大数量无法找到, 请检测c.参数字段\"into_bag_list_fast_count\"", default(ReadOnlySpan<(string, object)>));
		}
		if (!intConfig.HasValue || intConfig.Value < 0)
		{
			return 1;
		}
		return intConfig.Value;
	}

	public int GetLowModeNextAddItemTime()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("into_bag_next_item_low_time");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)8, "慢速模式下一个物品进包时间无法找到, 请检测c.参数字段\"into_bag_next_item_low_time\"", default(ReadOnlySpan<(string, object)>));
		}
		if (!intConfig.HasValue || intConfig.Value < 0)
		{
			return 1;
		}
		return intConfig.Value;
	}

	public int GetFastModeNextAddItemTime()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("into_bag_next_item_fast_time");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)8, "快速模式下一个物品进包时间无法找到, 请检测c.参数字段\"into_bag_next_item_fast_time\"", default(ReadOnlySpan<(string, object)>));
		}
		if (!intConfig.HasValue || intConfig.Value < 0)
		{
			return 1;
		}
		return intConfig.Value;
	}

	public int GetIntoBagMaxCount()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("item_list_max_size");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)8, "外入包列表最大数量无法找到, 请检测c.参数字段\"item_list_max_size\"", default(ReadOnlySpan<(string, object)>));
		}
		if (!intConfig.HasValue || intConfig.Value < 0)
		{
			return 1;
		}
		return intConfig.Value;
	}

	public int GetShowTime()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("into_bag_show_time");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)8, "入包每个物品的显示时间无法找到, 请检测c.参数字段\"into_bag_show_time\"", default(ReadOnlySpan<(string, object)>));
		}
		if (!intConfig.HasValue || intConfig.Value < 0)
		{
			return 3000;
		}
		return intConfig.Value;
	}

	public int GetNextItemTime()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("into_bag_next_item_time");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)8, "下一个物品添加进来的时间无法找到, 请检测c.参数字段\"into_bag_next_item_time\"", default(ReadOnlySpan<(string, object)>));
		}
		if (!intConfig.HasValue || intConfig.Value < 0)
		{
			return 300;
		}
		return intConfig.Value;
	}

	public int GetSliderTime()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("into_bag_slide_time");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)8, "上滑时间无法找到, 请检测c.参数字段\"into_bag_slide_time\"", default(ReadOnlySpan<(string, object)>));
		}
		if (!intConfig.HasValue || intConfig.Value < 0)
		{
			return 200;
		}
		return intConfig.Value;
	}

	protected override bool OnClear()
	{
		AdsorptionSpeed = null;
		AdsorptionMaxTime = null;
		DropHeightProtect = null;
		DropBounceCoefficient = null;
		DropFriction = null;
		DropPickUpRange = null;
		DropPickUpInBagRange = null;
		AdsorptionAcceleration = null;
		FallToGroundSpeed = null;
		DropChestOffsetZ = null;
		DropBornRadius = null;
		DropRotationProtectTime = null;
		return true;
	}

	public static RewardConfig GetOrCreateInstance()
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
		_Instance = new RewardConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RewardConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
