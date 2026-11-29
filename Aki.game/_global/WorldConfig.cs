using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

[Config(0)]
public class WorldConfig : ConfigBase
{
	private const string ROLE_COMMON_SKILLINFO_PATH = "/Game/Aki/Data/Fight/DT_Common_Role_SkillInfo.DT_Common_Role_SkillInfo";

	private const string MONSTER_COMMON_SKILLINFO_PATH = "/Game/Aki/Data/Fight/DT_Common_Monster_SkillInfo.DT_Common_Monster_SkillInfo";

	private const string VISION_COMMON_SKILLINFO_PATH = "/Game/Aki/Data/Fight/DT_Common_Vision_SkillInfo.DT_Common_Vision_SkillInfo";

	private const string COMMON_BULLET_PATH = "/Game/Aki/Data/Fight/CDT_CommonBulletData.CDT_CommonBulletData";

	private const string COMMON_HIT_EFFECT_PATH = "/Game/Aki/Data/Fight/DT_CommonHitEffect.DT_CommonHitEffect";

	private const string CAUGHT_DATA_PATH = "/Game/Aki/Data/Fight/DT_CaughtInfo.DT_CaughtInfo";

	private const string CHARACTERFIGHTINFO_DATA_PATH = "/Game/Aki/Data/Fight/CDT_CharacterFightInfo.CDT_CharacterFightInfo";

	private const string QTE_TAG_DATA_PATH = "/Game/Aki/Data/Fight/DT_QteTag.DT_QteTag";

	private UDataTable? RoleCommonDataTable;

	private List<string>? RoleCommonDataTableRowNames;

	private UDataTable? MonsterCommonDataTable;

	private List<string>? MonsterCommonDataTableRowNames;

	private UDataTable? VisionCommonDataTable;

	private List<string>? VisionCommonDataTableRowNames;

	private UDataTable? BulletCommonDataTable;

	private UDataTable? HitEffectCommonDataTable;

	private UDataTable? CaughtDataTable;

	private UDataTable? CharacterFightInfoDataTable;

	private UDataTable? QteTagDataTable;

	private Dictionary<int, string>? QteTagDataMap;

	private static WorldConfig? _Instance;

	public static WorldConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	public Nullable GetLockOnConfig(int id)
	{
		return ConfigLockOnConfigById.GetConfig(id, true);
	}

	public UDataTable? GetRoleCommonSkillInfo()
	{
		if (RoleCommonDataTable == null)
		{
			RoleCommonDataTable = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Fight/DT_Common_Role_SkillInfo.DT_Common_Role_SkillInfo");
			RoleCommonDataTableRowNames = new List<string>();
			if (RoleCommonDataTable != null)
			{
				DataTableUtil.GetDataTableAllRowNamesFromTable(RoleCommonDataTable, RoleCommonDataTableRowNames);
			}
		}
		return RoleCommonDataTable;
	}

	public List<string> GetRoleCommonSkillRowNames()
	{
		if (RoleCommonDataTableRowNames == null)
		{
			GetRoleCommonSkillInfo();
		}
		return RoleCommonDataTableRowNames;
	}

	public UDataTable? GetMonsterCommonSkillInfo()
	{
		if (MonsterCommonDataTable == null)
		{
			MonsterCommonDataTable = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Fight/DT_Common_Monster_SkillInfo.DT_Common_Monster_SkillInfo");
			MonsterCommonDataTableRowNames = new List<string>();
			if (MonsterCommonDataTable != null)
			{
				DataTableUtil.GetDataTableAllRowNamesFromTable(MonsterCommonDataTable, MonsterCommonDataTableRowNames);
			}
		}
		return MonsterCommonDataTable;
	}

	public List<string> GetMonsterCommonSkillRowNames()
	{
		if (MonsterCommonDataTableRowNames == null)
		{
			GetMonsterCommonSkillInfo();
		}
		return MonsterCommonDataTableRowNames;
	}

	public UDataTable? GetVisionCommonSkillInfo()
	{
		if (VisionCommonDataTable == null)
		{
			VisionCommonDataTable = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Fight/DT_Common_Vision_SkillInfo.DT_Common_Vision_SkillInfo");
			VisionCommonDataTableRowNames = new List<string>();
			if (VisionCommonDataTable != null)
			{
				DataTableUtil.GetDataTableAllRowNamesFromTable(VisionCommonDataTable, VisionCommonDataTableRowNames);
			}
		}
		return VisionCommonDataTable;
	}

	public List<string> GetVisionCommonSkillRowNames()
	{
		if (VisionCommonDataTableRowNames == null)
		{
			GetVisionCommonSkillInfo();
		}
		return VisionCommonDataTableRowNames;
	}

	public UDataTable? GetCaughtDataInfo()
	{
		if (CaughtDataTable == null)
		{
			CaughtDataTable = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Fight/DT_CaughtInfo.DT_CaughtInfo");
		}
		return CaughtDataTable;
	}

	public UDataTable? GetCommonBulletData()
	{
		if (BulletCommonDataTable == null)
		{
			BulletCommonDataTable = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Fight/CDT_CommonBulletData.CDT_CommonBulletData");
		}
		return BulletCommonDataTable;
	}

	public UDataTable? GetCommonHitEffectData()
	{
		if (HitEffectCommonDataTable == null)
		{
			HitEffectCommonDataTable = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Fight/DT_CommonHitEffect.DT_CommonHitEffect");
		}
		return HitEffectCommonDataTable;
	}

	public SCharacterFightInfo? GetCharacterFightInfo(string characterResourcePath)
	{
		if (CharacterFightInfoDataTable == null)
		{
			CharacterFightInfoDataTable = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Fight/CDT_CharacterFightInfo.CDT_CharacterFightInfo");
		}
		return DataTableUtil.GetDataTableRow<SCharacterFightInfo>(CharacterFightInfoDataTable, characterResourcePath);
	}

	public void ClearCommonSkillData()
	{
		RoleCommonDataTable = null;
		RoleCommonDataTableRowNames = null;
		BulletCommonDataTable = null;
		HitEffectCommonDataTable = null;
		MonsterCommonDataTable = null;
		MonsterCommonDataTableRowNames = null;
		VisionCommonDataTable = null;
		VisionCommonDataTableRowNames = null;
		CaughtDataTable = null;
		CharacterFightInfoDataTable = null;
	}

	public Nullable GetRoleConfig(int roleId)
	{
		return RoleConfig.Instance.GetRoleConfig(roleId);
	}

	protected override bool OnClear()
	{
		ClearCommonSkillData();
		return true;
	}

	public UDataTable? GetQteTagDataTable()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (QteTagDataTable == null)
		{
			QteTagDataTable = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Fight/DT_QteTag.DT_QteTag");
			QteTagDataMap = new Dictionary<int, string>();
			if (QteTagDataTable != null)
			{
				List<DataTableKeyRow<SQteTag>> list = new List<DataTableKeyRow<SQteTag>>();
				DataTableUtil.GetDataTableAllRowWithKeysFromTable<SQteTag>(QteTagDataTable, list);
				foreach (DataTableKeyRow<SQteTag> item in list)
				{
					if (item.Key == null || (UnrealScriptStructProxy)(object)item.Value == (UnrealScriptStructProxy)null)
					{
						continue;
					}
					string key = item.Key;
					SQteTag value = item.Value;
					if (value.QteTag.TagName != FName.NAME_None)
					{
						if (QteTagDataMap.ContainsKey(GameplayTagExtensions.TagId(value.QteTag)))
						{
							Log instance = Log.Instance;
							FGameplayTag qteTag = value.QteTag;
							instance.Error((ELogModule)13, (ELogAuthor)29, "DT_QteTag重复注册QTE标签", new ReadOnlySpan<(string, object)>(("tag", (object)((object)qteTag.TagName/*cast due to constrained. prefix*/).ToString())));
						}
						else
						{
							QteTagDataMap.Add(GameplayTagExtensions.TagId(value.QteTag), key);
						}
					}
				}
			}
		}
		return QteTagDataTable;
	}

	public Dictionary<int, string> GetQteTagDataMap()
	{
		if (QteTagDataMap == null)
		{
			GetQteTagDataTable();
		}
		return QteTagDataMap;
	}

	public static WorldConfig GetOrCreateInstance()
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
		_Instance = new WorldConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WorldConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
