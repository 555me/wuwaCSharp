using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.MechaSystem.Data;

public abstract class MechaBaseData
{
	protected int ModelId;

	protected int Level = 1;

	protected readonly MechaSkillData SkillData = new MechaSkillData();

	protected readonly MechaAttributeData AttributeData = new MechaAttributeData();

	protected readonly MechaSuitData SuitData;

	protected readonly MechaStuntData StuntData = new MechaStuntData();

	protected MechaBaseData(int modelId)
	{
		ModelId = modelId;
		SuitData = new MechaSuitData(modelId);
	}

	public abstract bool IsTrialMecha();

	public virtual int GetEntityRoleId()
	{
		return 0;
	}

	public virtual int GetMechaId()
	{
		return ModelId;
	}

	public int GetModelId()
	{
		return ModelId;
	}

	public int GetLevel()
	{
		return Level;
	}

	public void SetLevel(int level)
	{
		Level = level;
		AttributeData.SetCurrentLevel(level);
	}

	public MechaSkillData GetSkillData()
	{
		return SkillData;
	}

	public MechaAttributeData GetAttributeData()
	{
		return AttributeData;
	}

	public MechaSuitData GetSuitData()
	{
		return SuitData;
	}

	public MechaStuntData GetStuntData()
	{
		return StuntData;
	}

	public MechaModelLoadParam BuildLoadParam()
	{
		return MechaSystemUtil.BuildLoadParam(SuitData);
	}

	public Nullable GetModelConfig()
	{
		return MechaSystemConfig.Instance.GetMechaModelConfig(ModelId);
	}

	public Nullable GetLevelConfig()
	{
		return MechaSystemConfig.Instance.GetMechaLevelConfig(ModelId, Level);
	}

	public int GetShowAttrValue(EMechaAttrType attrType)
	{
		return GetShowAttrValueByLevel(attrType, Level);
	}

	public int GetShowAttrValueByLevel(EMechaAttrType attrType, int level)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaLevelConfig = MechaSystemConfig.Instance.GetMechaLevelConfig(ModelId, level);
		if (mechaLevelConfig.HasValue)
		{
			MechaLevel valueOrDefault = mechaLevelConfig.GetValueOrDefault();
			switch (attrType)
			{
			case EMechaAttrType.SprintSpeed:
				return valueOrDefault.SprintSpeed;
			case EMechaAttrType.FlightSpeed:
				return valueOrDefault.FlightSpeed;
			case EMechaAttrType.SuspensionSpeed:
				return valueOrDefault.SuspensionSpeed;
			case EMechaAttrType.KineticEnergyReserves:
				return valueOrDefault.KineticEnergyReserves;
			case EMechaAttrType.SprintKineticEnergyConsumptionRate:
				return valueOrDefault.SprintKineticEnergyConsumptionRate;
			case EMechaAttrType.FlightKineticEnergyConsumptionRate:
				return valueOrDefault.FlightKineticEnergyConsumptionRate;
			case EMechaAttrType.SuspensionKineticEnergyConsumptionRate:
				return valueOrDefault.SuspensionKineticEnergyConsumptionRate;
			case EMechaAttrType.KineticEnergyRecoveryRate:
				return valueOrDefault.KineticEnergyRecoveryRate;
			case EMechaAttrType.KineticEnergyRecoveryCooldownTime:
				return valueOrDefault.KineticEnergyRecoveryCooldownTime;
			case EMechaAttrType.LevelCap:
			{
				MechaPropertyGrowth value = MechaSystemConfig.Instance.GetPropertyGrowthConfig(valueOrDefault.LevelCap).Value;
				return value.Lv;
			}
			default:
				return 0;
			}
		}
		return 0;
	}

	public int GetMaxLevel()
	{
		return MechaSystemUtil.GetMaxLevel(ModelId);
	}

	public bool IsMaxLevel()
	{
		return IsMaxLevel(Level);
	}

	public bool IsMaxLevel(int level)
	{
		return level >= GetMaxLevel();
	}

	public int GetEquippedDynamicStuntSkillId(int type)
	{
		return StuntData.GetEquippedDynamicStunt(type);
	}

	public void FillFreeStuntItemGridDataList(List<MechaStuntItemGridData> dataList)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		dataList.Clear();
		Nullable mechaModelStuntInfo = MechaSystemConfig.Instance.GetMechaModelStuntInfo(ModelId);
		if (!mechaModelStuntInfo.HasValue)
		{
			return;
		}
		MechaModelStuntInfo valueOrDefault = mechaModelStuntInfo.GetValueOrDefault();
		foreach (int item in valueOrDefault.FreeStuntsIter())
		{
			dataList.Add(new MechaStuntItemGridData
			{
				StuntType = EMechaStuntType.FreeStunt,
				Id = item,
				IsUnlocked = MechaSystemModel.Instance.IsFreeStuntUnlocked(item),
				EquippedSlotNumber = StuntData.GetFreeStuntEquipSlotNumber(item)
			});
		}
		SortFreeStuntItemGridDataList(dataList);
	}

	public void RefreshFreeStuntItemGridDataListEquipSlotNumber(List<MechaStuntItemGridData> dataList)
	{
		foreach (MechaStuntItemGridData data in dataList)
		{
			data.EquippedSlotNumber = StuntData.GetFreeStuntEquipSlotNumber(data.Id);
		}
		SortFreeStuntItemGridDataList(dataList);
	}

	public void RefreshFreeStuntItemGridDataListIsUnlocked(List<MechaStuntItemGridData> dataList)
	{
		foreach (MechaStuntItemGridData data in dataList)
		{
			data.IsUnlocked = MechaSystemModel.Instance.IsFreeStuntUnlocked(data.Id);
		}
		SortFreeStuntItemGridDataList(dataList);
	}

	public void FillDynamicStuntItemGridDataList(List<MechaStuntItemGridData> dataList, int dynamicStuntType)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		dataList.Clear();
		Nullable mechaModelStuntInfo = MechaSystemConfig.Instance.GetMechaModelStuntInfo(ModelId);
		if (!mechaModelStuntInfo.HasValue)
		{
			return;
		}
		MechaModelStuntInfo valueOrDefault = mechaModelStuntInfo.GetValueOrDefault();
		foreach (int item in valueOrDefault.DynamicStuntsIter())
		{
			MechaDynamicStunt value = MechaSystemConfig.Instance.GetDynamicStuntConfig(item).Value;
			if (value.Type == dynamicStuntType)
			{
				dataList.Add(new MechaStuntItemGridData
				{
					StuntType = EMechaStuntType.DynamicStunt,
					Id = item,
					IsUnlocked = MechaSystemModel.Instance.IsDynamicStuntUnlocked(item),
					IsSelected = (StuntData.GetEquippedDynamicStunt(dynamicStuntType) == item)
				});
			}
		}
		SortDynamicStuntItemGridDataList(dataList);
	}

	public void RefreshDynamicStuntItemGridDataListIsSelected(List<MechaStuntItemGridData> dataList, int dynamicStuntType)
	{
		foreach (MechaStuntItemGridData data in dataList)
		{
			data.IsSelected = StuntData.GetEquippedDynamicStunt(dynamicStuntType) == data.Id;
		}
		SortDynamicStuntItemGridDataList(dataList);
	}

	public void RefreshDynamicStuntItemGridDataListIsUnlocked(List<MechaStuntItemGridData> dataList)
	{
		foreach (MechaStuntItemGridData data in dataList)
		{
			data.IsUnlocked = MechaSystemModel.Instance.IsDynamicStuntUnlocked(data.Id);
		}
		SortFreeStuntItemGridDataList(dataList);
	}

	private static void SortFreeStuntItemGridDataList(List<MechaStuntItemGridData> dataList)
	{
		dataList.Sort(MechaStuntItemGridData.FreeStuntComparison);
		for (int i = 0; i < dataList.Count; i++)
		{
			dataList[i].GridIndex = i;
		}
	}

	private static void SortDynamicStuntItemGridDataList(List<MechaStuntItemGridData> dataList)
	{
		dataList.Sort(MechaStuntItemGridData.DynamicStuntComparison);
		for (int i = 0; i < dataList.Count; i++)
		{
			dataList[i].GridIndex = i;
		}
	}
}
