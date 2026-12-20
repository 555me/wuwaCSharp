using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.TrainingDegree;

[Model(0)]
public class TrainingDegreeModel : ModelBase
{
	public const int MAX_ROLE_SIZE = 3;

	public const float MIN_PROCESS = 0.2f;

	private float NormalProcess;

	private IReadOnlyList<int>? TrainingSkillTypes;

	private readonly Dictionary<int, int> TrainingWeightMap = new Dictionary<int, int>();

	private static TrainingDegreeModel? _Instance;

	public static TrainingDegreeModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		NormalProcess = ConfigCommonParamById.GetFloatConfig("RoleTrainingDegreeNormal").GetValueOrDefault();
		TrainingSkillTypes = ConfigCommonParamById.GetIntArrayConfig("TrainingDegreeSkillTypes");
		foreach (QualityInfo config in ConfigQualityInfoAll.GetConfigList(true))
		{
			QualityInfo current = config;
			TrainingWeightMap[current.Id] = current.TrainingWeight;
		}
		return true;
	}

	protected override bool OnClear()
	{
		TrainingSkillTypes = null;
		TrainingWeightMap.Clear();
		return true;
	}

	public IReadOnlyList<TrainingData>? GetTrainingDataList()
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeModel.Instance.IsMulti)
		{
			return null;
		}
		int trainingLevel = GetTrainingLevel();
		Nullable roleTrainingDegreeConfig = RoleConfig.Instance.GetRoleTrainingDegreeConfig(trainingLevel);
		if (!roleTrainingDegreeConfig.HasValue)
		{
			return null;
		}
		bool flag = true;
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (SceneTeamItem teamNormalRoleItem in SceneTeamModel.Instance.GetTeamNormalRoleItems())
		{
			int getConfigId = teamNormalRoleItem.GetConfigId;
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(getConfigId);
			if (roleDataById != null)
			{
				list.Add(roleDataById);
				if (!roleDataById.IsTrialRole())
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			return null;
		}
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		List<float> list5 = new List<float>();
		int count = TrainingSkillTypes.Count;
		foreach (RoleDataBase item2 in list)
		{
			Dictionary<int, int> trainingWeightMap = TrainingWeightMap;
			RoleInfo roleConfig = item2.GetRoleConfig();
			int num = ((!trainingWeightMap.TryGetValue(roleConfig.QualityId, out var value)) ? 1 : value);
			list2.Add(item2.GetLevelData().GetLevel() * num);
			float num2 = 0f;
			RoleSkillData skillData = item2.GetSkillData();
			Skill[] skillList = skillData.GetSkillList();
			for (int i = 0; i < skillList.Length; i++)
			{
				Skill val = skillList[i];
				bool flag2 = false;
				for (int j = 0; j < TrainingSkillTypes.Count; j++)
				{
					if (TrainingSkillTypes[j] == val.SkillType)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					num2 += (float)skillData.GetSkillLevel(val.Id);
				}
			}
			list3.Add(num2 / (float)count);
			WeaponDataBase weaponDataByRoleDataId = WeaponModel.Instance.GetWeaponDataByRoleDataId(item2.GetDataId());
			float item = 0f;
			if (weaponDataByRoleDataId != null)
			{
				Dictionary<int, int> trainingWeightMap2 = TrainingWeightMap;
				WeaponConf value2 = weaponDataByRoleDataId.GetWeaponConfig().Value;
				int num3 = ((!trainingWeightMap2.TryGetValue(value2.QualityId, out var value3)) ? 1 : value3);
				item = weaponDataByRoleDataId.GetLevel() * num3;
			}
			list4.Add(item);
			PhantomRoleEquipmentData battleDataById = PhantomBattleModel.Instance.GetBattleDataById(item2.GetRoleId());
			list5.Add(battleDataById.GetAverageEquipLevel());
		}
		RoleTrainingDegree value4 = roleTrainingDegreeConfig.Value;
		int roleLevel = value4.RoleLevel;
		value4 = roleTrainingDegreeConfig.Value;
		int skillLevel = value4.SkillLevel;
		value4 = roleTrainingDegreeConfig.Value;
		int weaponLevel = value4.WeaponLevel;
		value4 = roleTrainingDegreeConfig.Value;
		int equipLevel = value4.EquipLevel;
		List<TrainingData> list6 = new List<TrainingData>();
		(string, List<float>, int, string, ETrainingType)[] array = new (string, List<float>, int, string, ETrainingType)[4]
		{
			("ReviveTrainingItemRoleLevel", list2, roleLevel, "SP_IconDeathLevel", ETrainingType.RoleLevel),
			("ReviveTrainingItemWeaponLevel", list4, weaponLevel, "SP_IconDeathWeapon", ETrainingType.WeaponLevel),
			("ReviveTrainingItemEquipLevel", list5, equipLevel, "SP_IconDeathVision", ETrainingType.EquipLevel),
			("ReviveTrainingItemSkillLevel", list3, skillLevel, "SP_IconDeathTree", ETrainingType.SkillLevel)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (id, list7, num4, icon, trainingType) = array[i];
			if (num4 <= 0)
			{
				continue;
			}
			int count2 = list7.Count;
			if (count2 > 3)
			{
				list7.Sort((float a, float b) => b.CompareTo(a));
				list7.RemoveRange(3, count2 - 3);
			}
			float num5 = 0f;
			foreach (float item3 in list7)
			{
				num5 += item3;
			}
			num5 /= 3f;
			TrainingData trainingData = new TrainingData();
			trainingData.Icon = icon;
			trainingData.NameId = TextConfig.Instance.GetTextContentIdById(id);
			float fillAmount = num5 / (float)num4;
			trainingData.FillAmount = fillAmount;
			trainingData.TrainingType = trainingType;
			list6.Add(trainingData);
		}
		if (list6.Count <= 0)
		{
			return list6;
		}
		TrainingData trainingData2 = list6[0];
		foreach (TrainingData item4 in list6)
		{
			if (item4.FillAmount < trainingData2.FillAmount)
			{
				trainingData2 = item4;
			}
		}
		if (trainingData2.FillAmount < NormalProcess)
		{
			trainingData2.TipsId = TextConfig.Instance.GetTextContentIdById("ReviveTrainingItemBad");
			trainingData2.BgColor = "6a2e2b";
		}
		foreach (TrainingData item5 in list6)
		{
			item5.FillAmount = MathUtils.Instance.Clamp(item5.FillAmount, 0.2f, 1f);
		}
		return list6;
	}

	private int GetTrainingLevel()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		Nullable worldLevelConfig = WorldLevelConfig.Instance.GetWorldLevelConfig(curWorldLevel);
		if (!worldLevelConfig.HasValue)
		{
			return 1;
		}
		WorldLevel value;
		if (!GameModeController.Instance.IsInInstance())
		{
			value = worldLevelConfig.Value;
			return value.TrainingLevel;
		}
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		if (!instanceDungeon.HasValue)
		{
			return 1;
		}
		InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
		InstanceDungeon value2 = instanceDungeon.Value;
		int recommendLevel = instance.GetRecommendLevel(value2.Id, curWorldLevel);
		if (recommendLevel > 0)
		{
			return recommendLevel;
		}
		value = worldLevelConfig.Value;
		return value.TrainingLevel;
	}

	public static TrainingDegreeModel GetOrCreateInstance()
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
		_Instance = new TrainingDegreeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TrainingDegreeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
