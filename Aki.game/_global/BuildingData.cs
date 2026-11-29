using System.Collections.Generic;
using Aki.Config;

public class BuildingData
{
	public int Level;

	public bool IsUnlock;

	public readonly int Id;

	public bool IsBuild => Level > 0;

	public bool IsCanLevelUp
	{
		get
		{
			int consumeCount = GetConsumeCount();
			int coinItemId = BusinessConfig.Instance.GetCoinItemId();
			return InventoryModel.Instance.GetItemCountByConfigId(coinItemId) >= consumeCount;
		}
	}

	public int LevelMax
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			Building buildingById = BuildingConfig.Instance.GetBuildingById(Id);
			IReadOnlyList<BuildingUpGradeCurve> buildingUpGradeCurveByGroupId = BuildingConfig.Instance.GetBuildingUpGradeCurveByGroupId(buildingById.UpGradeCurve);
			BuildingUpGradeCurve val = buildingUpGradeCurveByGroupId[buildingUpGradeCurveByGroupId.Count - 1];
			return val.Level;
		}
	}

	public bool IsMax => Level >= LevelMax;

	public bool IsAvailableLevelUp
	{
		get
		{
			if (IsBuild)
			{
				return !IsMax;
			}
			return false;
		}
	}

	public BuildingData(int id)
	{
		Id = id;
	}

	public string GetBuildingName()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Building buildingById = BuildingConfig.Instance.GetBuildingById(Id);
		return ConfigMultiTextLang.GetLocalTextNew(buildingById.Name, (string)null) ?? "";
	}

	public int GetConsumeCount()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Building buildingById = BuildingConfig.Instance.GetBuildingById(Id);
		if (Level == 0)
		{
			return buildingById.UnLockPrice;
		}
		BuildingUpGradeCurve buildingUpGradeCurveByGroupIdAndLevel = BuildingConfig.Instance.GetBuildingUpGradeCurveByGroupIdAndLevel(buildingById.UpGradeCurve, Level);
		return buildingUpGradeCurveByGroupIdAndLevel.UpGradePrice;
	}

	private IAdditionData CreateAdditionData(string textId, string valueText)
	{
		return new AdditionData(textId, valueText);
	}

	public List<IAdditionData> GetAdditionDataList(int level)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		int level2 = MathUtils.Instance.Clamp(level, 1, LevelMax);
		List<IAdditionData> list = new List<IAdditionData>();
		Building buildingById = BuildingConfig.Instance.GetBuildingById(Id);
		BuildingUpGradeCurve buildingUpGradeCurveByGroupIdAndLevel = BuildingConfig.Instance.GetBuildingUpGradeCurveByGroupIdAndLevel(buildingById.UpGradeCurve, level2);
		if (buildingUpGradeCurveByGroupIdAndLevel.GoldAddition != 0)
		{
			string valueText = buildingUpGradeCurveByGroupIdAndLevel.GoldAddition / 10 + "%";
			list.Add(CreateAdditionData("Moonfiesta_UP1", valueText));
		}
		if (buildingUpGradeCurveByGroupIdAndLevel.GoldAdditionFix != 0)
		{
			list.Add(CreateAdditionData("Moonfiesta_UP7", buildingUpGradeCurveByGroupIdAndLevel.GoldAdditionFix.ToString()));
		}
		if (buildingUpGradeCurveByGroupIdAndLevel.WishAdditionFix != 0)
		{
			list.Add(CreateAdditionData("Moonfiesta_UP2", buildingUpGradeCurveByGroupIdAndLevel.WishAdditionFix.ToString()));
		}
		if (buildingUpGradeCurveByGroupIdAndLevel.EnergyAddition != 0)
		{
			string valueText2 = buildingUpGradeCurveByGroupIdAndLevel.EnergyAddition / 10 + "%";
			list.Add(CreateAdditionData("Moonfiesta_UP3", valueText2));
		}
		if (buildingUpGradeCurveByGroupIdAndLevel.IdeaRatioAddition != 0)
		{
			string valueText3 = buildingUpGradeCurveByGroupIdAndLevel.IdeaRatioAddition / 10 + "%";
			list.Add(CreateAdditionData("Moonfiesta_UP4", valueText3));
		}
		if (buildingUpGradeCurveByGroupIdAndLevel.SuccessAddition != 0)
		{
			string valueText4 = buildingUpGradeCurveByGroupIdAndLevel.SuccessAddition / 10 + "%";
			list.Add(CreateAdditionData("Moonfiesta_UP5", valueText4));
		}
		if (buildingUpGradeCurveByGroupIdAndLevel.HeatAddition != 0)
		{
			list.Add(CreateAdditionData("Moonfiesta_UP6", buildingUpGradeCurveByGroupIdAndLevel.HeatAddition.ToString()));
		}
		return list;
	}

	public string GetLevelUpIncreaseDesc()
	{
		List<IAdditionData> additionDataList = GetAdditionDataList(Level);
		if (additionDataList.Count < 1)
		{
			return string.Empty;
		}
		IAdditionData additionData = additionDataList[0];
		return ConfigMultiTextLang.GetLocalTextNew(additionData.TextId, (string)null) + " " + additionData.ValueText;
	}

	public int GetAssociateRoleId()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Building buildingById = BuildingConfig.Instance.GetBuildingById(Id);
		return buildingById.AssociateRole;
	}
}
