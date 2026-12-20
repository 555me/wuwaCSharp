using System;
using Aki.Config;

namespace Aki.Game.Module.MechaSystem.Data;

public class MechaStuntItemGridData
{
	public EMechaStuntType StuntType { get; init; }

	public int Id { get; init; }

	public int GridIndex { get; set; }

	public bool IsUnlocked { get; set; }

	public bool CanShowRedDot { get; set; }

	public int EquippedSlotNumber { get; set; }

	public bool IsSelected { get; set; }

	public (string, string) GetMechaStuntItemGridItemInfo()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		switch (StuntType)
		{
		case EMechaStuntType.FreeStunt:
		{
			Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(Id);
			if (exploreConfigById.HasValue)
			{
				ExploreTools valueOrDefault2 = exploreConfigById.GetValueOrDefault();
				if (valueOrDefault2.SkillType == 9)
				{
					return (valueOrDefault2.Icon, valueOrDefault2.Name);
				}
			}
			return (string.Empty, string.Empty);
		}
		case EMechaStuntType.DynamicStunt:
		{
			Nullable dynamicStuntConfig = MechaSystemConfig.Instance.GetDynamicStuntConfig(Id);
			if (dynamicStuntConfig.HasValue)
			{
				MechaDynamicStunt valueOrDefault = dynamicStuntConfig.GetValueOrDefault();
				return (valueOrDefault.Icon, valueOrDefault.Name);
			}
			return (string.Empty, string.Empty);
		}
		default:
			return (string.Empty, string.Empty);
		}
	}

	public (string, string, string, string, string) GetMechaStuntTipsItemInfo()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		switch (StuntType)
		{
		case EMechaStuntType.FreeStunt:
		{
			Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(Id);
			if (exploreConfigById.HasValue)
			{
				ExploreTools valueOrDefault2 = exploreConfigById.GetValueOrDefault();
				if (valueOrDefault2.SkillType == 9)
				{
					return (valueOrDefault2.Name, "Mecha_StuntUI_001", valueOrDefault2.VideoPath, valueOrDefault2.CurrentSkillInfo, string.Empty);
				}
			}
			return (string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
		}
		case EMechaStuntType.DynamicStunt:
		{
			Nullable dynamicStuntConfig = MechaSystemConfig.Instance.GetDynamicStuntConfig(Id);
			if (dynamicStuntConfig.HasValue)
			{
				MechaDynamicStunt valueOrDefault = dynamicStuntConfig.GetValueOrDefault();
				MechaDynamicStuntType value = MechaSystemConfig.Instance.GetDynamicStuntTypeConfig(valueOrDefault.Type).Value;
				return (valueOrDefault.Name, "Mecha_StuntUI_002", valueOrDefault.VideoPath, valueOrDefault.Desc, value.Desc);
			}
			return (string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
		}
		default:
			return (string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
		}
	}

	public static int FreeStuntComparison(MechaStuntItemGridData x, MechaStuntItemGridData y)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		int equippedSlotNumber = x.EquippedSlotNumber;
		bool flag = equippedSlotNumber >= 1 && equippedSlotNumber <= 4;
		equippedSlotNumber = y.EquippedSlotNumber;
		bool flag2 = equippedSlotNumber >= 1 && equippedSlotNumber <= 4;
		if (flag & flag2)
		{
			return x.EquippedSlotNumber - y.EquippedSlotNumber;
		}
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		bool isUnlocked = x.IsUnlocked;
		bool isUnlocked2 = y.IsUnlocked;
		if (isUnlocked != isUnlocked2)
		{
			if (!isUnlocked)
			{
				return 1;
			}
			return -1;
		}
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(x.Id);
		if (exploreConfigById.HasValue)
		{
			ExploreTools valueOrDefault = exploreConfigById.GetValueOrDefault();
			exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(y.Id);
			if (exploreConfigById.HasValue)
			{
				ExploreTools valueOrDefault2 = exploreConfigById.GetValueOrDefault();
				int? sort = valueOrDefault.GetSort(6);
				if (sort.HasValue)
				{
					int valueOrDefault3 = sort.GetValueOrDefault();
					sort = valueOrDefault2.GetSort(6);
					if (sort.HasValue)
					{
						int valueOrDefault4 = sort.GetValueOrDefault();
						if (valueOrDefault3 != valueOrDefault4)
						{
							return valueOrDefault3 - valueOrDefault4;
						}
					}
				}
			}
		}
		return x.Id - y.Id;
	}

	public static int DynamicStuntComparison(MechaStuntItemGridData x, MechaStuntItemGridData y)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		bool isSelected = x.IsSelected;
		bool isSelected2 = y.IsSelected;
		if (isSelected != isSelected2)
		{
			if (!isSelected)
			{
				return 1;
			}
			return -1;
		}
		bool isUnlocked = x.IsUnlocked;
		bool isUnlocked2 = y.IsUnlocked;
		if (isUnlocked != isUnlocked2)
		{
			if (!isUnlocked)
			{
				return 1;
			}
			return -1;
		}
		Nullable dynamicStuntConfig = MechaSystemConfig.Instance.GetDynamicStuntConfig(x.Id);
		if (dynamicStuntConfig.HasValue)
		{
			MechaDynamicStunt valueOrDefault = dynamicStuntConfig.GetValueOrDefault();
			dynamicStuntConfig = MechaSystemConfig.Instance.GetDynamicStuntConfig(y.Id);
			if (dynamicStuntConfig.HasValue)
			{
				MechaDynamicStunt valueOrDefault2 = dynamicStuntConfig.GetValueOrDefault();
				if (valueOrDefault.DisplayPriority != valueOrDefault2.DisplayPriority)
				{
					return valueOrDefault.DisplayPriority - valueOrDefault2.DisplayPriority;
				}
			}
		}
		return x.Id - y.Id;
	}
}
