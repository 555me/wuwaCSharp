using System.Collections.Generic;

public class StrengthUnitData
{
	public readonly Dictionary<EStrengthItemType, StrengthItemConfig> ConfigMap = new Dictionary<EStrengthItemType, StrengthItemConfig>
	{
		{
			EStrengthItemType.Default,
			new StrengthItemConfig(1, 1, typeof(StrengthItem), destroyWhenLowPriority: false)
		},
		{
			EStrengthItemType.MotorcycleFly,
			new StrengthItemConfig(1, 102, typeof(FlyStrengthItemForMotorcycle), destroyWhenLowPriority: true)
		},
		{
			EStrengthItemType.StrengthForAimisi,
			new StrengthItemConfig(1, 201, typeof(StrengthItemForAimisi), destroyWhenLowPriority: false)
		},
		{
			EStrengthItemType.Fly,
			new StrengthItemConfig(2, 2, typeof(FlyStrengthItem), destroyWhenLowPriority: true)
		},
		{
			EStrengthItemType.Motorcycle,
			new StrengthItemConfig(2, 101, typeof(MotorcycleStrengthItem), destroyWhenLowPriority: true)
		},
		{
			EStrengthItemType.QingXiaoFly,
			new StrengthItemConfig(2, 201, typeof(FlyStrengthItemForQingXiao), destroyWhenLowPriority: true)
		}
	};

	public readonly Dictionary<EStrengthItemType, StrengthItemInfo> InfoMap = new Dictionary<EStrengthItemType, StrengthItemInfo>();

	public StrengthItemInfo? EnableStrengthItem(EStrengthItemType itemType)
	{
		if (InfoMap.TryGetValue(itemType, out StrengthItemInfo value))
		{
			if (value.Enable)
			{
				return null;
			}
			value.Enable = true;
			return value;
		}
		if (!ConfigMap.TryGetValue(itemType, out StrengthItemConfig value2))
		{
			return null;
		}
		value = new StrengthItemInfo(itemType, value2)
		{
			Enable = true
		};
		InfoMap[itemType] = value;
		return value;
	}

	public StrengthItemInfo? DisableStrengthItem(EStrengthItemType itemType)
	{
		if (!InfoMap.TryGetValue(itemType, out StrengthItemInfo value))
		{
			return null;
		}
		if (!value.Enable)
		{
			return null;
		}
		value.Enable = false;
		return value;
	}

	public StrengthItemInfo? DestroyStrengthItem(EStrengthItemType itemType)
	{
		if (!InfoMap.TryGetValue(itemType, out StrengthItemInfo value))
		{
			return null;
		}
		InfoMap.Remove(itemType);
		return value;
	}
}
