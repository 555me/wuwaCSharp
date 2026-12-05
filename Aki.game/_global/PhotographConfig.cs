using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using UnrealEngine;

[Config(0)]
public class PhotographConfig : ConfigBase
{
	private static PhotographConfig? _Instance;

	public static PhotographConfig Instance => _Instance;

	public Nullable GetPhotoMontageConfig(int montageId)
	{
		return ConfigPhotoMontageById.GetConfig(montageId, true);
	}

	public IReadOnlyList<PhotoMontage>? GetPhotoMontageConfigListBySkinIdAndMainAnim(int skinId, ERoleMainAnimInstanceType mainAnimInstanceType)
	{
		return ConfigPhotoMontageBySkinIdAndMainAnimInstanceType.GetConfigList(skinId, (int)mainAnimInstanceType, true);
	}

	public IReadOnlyList<PhotoMontage>? GetPhotoMontageConfigListBySkinIdAndMorph(int skinId, EMorphType morphType)
	{
		return ConfigPhotoMontageBySkinIdAndMorph.GetConfigList(skinId, (int)morphType, true);
	}

	public IReadOnlyList<PhotoMontage>? GetPhotoMontageConfigByRoleId(int roleId, int sort)
	{
		return ConfigPhotoMontageByRoleIdAndSort.GetConfigList(roleId, sort, true);
	}

	public Nullable GetPhotoSetupConfig(EPhotoSetupValueType valueType)
	{
		return ConfigPhotoSetupByValueType.GetConfig((int)valueType, true);
	}

	public Nullable GetPhotoSetupConfigById(int id)
	{
		return ConfigPhotoSetupById.GetConfig(id, true);
	}

	public IReadOnlyList<PhotoSetup>? GetAllPhotoSetupConfig()
	{
		return ConfigPhotoSetupAll.GetConfigList(true);
	}

	public List<PhotoSetup> GetOldPhotoSetupConfigList()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		List<PhotoSetup> list = new List<PhotoSetup>();
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("OldPhotoSetupList");
		if (intArrayConfig == null)
		{
			return list;
		}
		foreach (int item in intArrayConfig)
		{
			Nullable photoSetupConfigById = GetPhotoSetupConfigById(item);
			if (photoSetupConfigById.HasValue)
			{
				list.Add(photoSetupConfigById.Value);
			}
		}
		return list;
	}

	public float GetDepthDistanceDefaultValue()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable photoSetupConfig = GetPhotoSetupConfig(EPhotoSetupValueType.DepthOfFieldDistance);
		if (!photoSetupConfig.HasValue)
		{
			return 35f;
		}
		PhotoSetup value = photoSetupConfig.Value;
		return value.ValueRange(2);
	}

	public float GetDepthOfFieldRadiusDefaultValue()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable photoSetupConfig = GetPhotoSetupConfig(EPhotoSetupValueType.DepthOfFieldRadius);
		if (!photoSetupConfig.HasValue)
		{
			return 0f;
		}
		PhotoSetup value = photoSetupConfig.Value;
		return value.ValueRange(2);
	}

	public IReadOnlyList<PhotoFilter>? GetAllPhotoFilterConfig()
	{
		return ConfigPhotoFilterAll.GetConfigList(true);
	}

	public Nullable GetPhotoFilterConfigById(int filterId)
	{
		return ConfigPhotoFilterById.GetConfig(filterId, true);
	}

	public IReadOnlyList<FightPhotoOption>? GetAllFightPhotoOptionConfig()
	{
		return ConfigFightPhotoOptionAll.GetConfigList(true);
	}

	public SUiCameraFightPhotographSettings? GetUiCameraFightPhotographConfig(string handleName)
	{
		SUiCameraFightPhotographSettings dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<SUiCameraFightPhotographSettings>(EDataTable.FightPhotographCameraConfig, handleName);
		if ((UnrealScriptStructProxy)(object)dataTableRowFromName == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)291, (ELogAuthor)72, "在UiCameraFightPhotographSettings表里未找到对应数据", new ReadOnlySpan<(string, object)>(("handleName", (object)handleName)));
			return null;
		}
		return dataTableRowFromName;
	}

	public IReadOnlyList<PhotoDropDown>? GetPhotoDropDownDataList(EPhotoSetupValueType setupType)
	{
		return ConfigPhotoDropDownBySetupType.GetConfigList((int)setupType, true);
	}

	public IReadOnlyList<PhotoTab>? GetAllPhotoTabConfig()
	{
		return ConfigPhotoTabAll.GetConfigList(true);
	}

	public Nullable GetPhotoTabConfigById(int id)
	{
		return ConfigPhotoTabById.GetConfig(id, true);
	}

	public Nullable GetPhotoTabConfigByType(int type)
	{
		return ConfigPhotoTabByType.GetConfig(type, true);
	}

	public Nullable GetPhotoModeConfigByType(int type)
	{
		return ConfigPhotoModeByType.GetConfig(type, true);
	}

	public Nullable GetPhotoModeConfigById(int id)
	{
		return ConfigPhotoModeById.GetConfig(id, true);
	}

	public int GetPhotoModeIdByType(PhotoCameraType type)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Nullable photoModeConfigByType = GetPhotoModeConfigByType((int)type);
		if (!photoModeConfigByType.HasValue)
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "PhotoMode表里找不到该相机模式类型", new ReadOnlySpan<(string, object)>(("Type", (object)type.ToString())));
			return 0;
		}
		PhotoMode value = photoModeConfigByType.Value;
		return value.Id;
	}

	public PhotoCameraType? GetPhotoModeTypeById(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable photoModeConfigById = GetPhotoModeConfigById(id);
		if (!photoModeConfigById.HasValue)
		{
			return null;
		}
		PhotoMode value = photoModeConfigById.Value;
		int type = value.Type;
		if (type < 0 || type > 255 || !Enum.IsDefined(typeof(PhotoCameraType), (byte)type))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", id);
			buffer[1] = ("Type", type);
			instance.Error((ELogModule)228, (ELogAuthor)72, "PhotoMode表配的模式类型不在枚举内", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return (PhotoCameraType)type;
	}

	public bool IsTabBanned(PhotoCameraType mode, int tabId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (tabId <= 0)
		{
			return false;
		}
		Nullable photoModeConfigByType = GetPhotoModeConfigByType((int)mode);
		if (!photoModeConfigByType.HasValue)
		{
			return false;
		}
		PhotoMode value = photoModeConfigByType.Value;
		int banTabListLength = value.BanTabListLength;
		for (int i = 0; i < banTabListLength; i++)
		{
			value = photoModeConfigByType.Value;
			if (value.BanTabList(i) == tabId)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsSubTabBanned(PhotoCameraType mode, int subTabId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (subTabId <= 0)
		{
			return false;
		}
		Nullable photoModeConfigByType = GetPhotoModeConfigByType((int)mode);
		if (!photoModeConfigByType.HasValue)
		{
			return false;
		}
		PhotoMode value = photoModeConfigByType.Value;
		int banSubTabListLength = value.BanSubTabListLength;
		for (int i = 0; i < banSubTabListLength; i++)
		{
			value = photoModeConfigByType.Value;
			if (value.BanSubTabList(i) == subTabId)
			{
				return true;
			}
		}
		return false;
	}

	public float GetModeCollisionRadius(PhotoCameraType mode, float baseRadius)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Nullable photoModeConfigByType = GetPhotoModeConfigByType((int)mode);
		if (!photoModeConfigByType.HasValue)
		{
			return baseRadius;
		}
		PhotoMode value = photoModeConfigByType.Value;
		if (value.CollisionRadius > 0f)
		{
			value = photoModeConfigByType.Value;
			return value.CollisionRadius;
		}
		value = photoModeConfigByType.Value;
		return baseRadius + value.CollisionRadiusOffset;
	}

	public IReadOnlyList<PhotoTemplate>? GetPhotoTemplateListByGroupId(int groupId)
	{
		return ConfigPhotoTemplateByGroupId.GetConfigList(groupId, true);
	}

	public IReadOnlyList<PhotoSubTab>? GetAllPhotoSubTabConfig()
	{
		return ConfigPhotoSubTabAll.GetConfigList(true);
	}

	public Nullable GetPhotoSubTabConfigById(int id)
	{
		return ConfigPhotoSubTabById.GetConfig(id, true);
	}

	public IReadOnlyList<FightPhotoTab>? GetAllFightPhotoTabConfig()
	{
		return ConfigFightPhotoTabAll.GetConfigList(true);
	}

	public Nullable GetFightPhotoTabConfigById(int id)
	{
		return ConfigFightPhotoTabById.GetConfig(id, true);
	}

	public IReadOnlyList<FightPhotoSetup>? GetAllFightPhotoSetupConfig()
	{
		return ConfigFightPhotoSetupAll.GetConfigList(true);
	}

	public Nullable GetFightPhotoSetupConfigById(int id)
	{
		return ConfigFightPhotoSetupById.GetConfig(id, true);
	}

	public IReadOnlyList<FightPhotoFrameStyle>? GetAllFightPhotoFrameStyleConfig()
	{
		IReadOnlyList<FightPhotoFrameStyle> configList = ConfigFightPhotoFrameStyleAll.GetConfigList(true);
		if (configList == null)
		{
			return null;
		}
		List<FightPhotoFrameStyle> list = new List<FightPhotoFrameStyle>(configList);
		list.Sort((FightPhotoFrameStyle a, FightPhotoFrameStyle b) => (a.SortId != b.SortId) ? (a.SortId - b.SortId) : (a.Id - b.Id));
		return list;
	}

	public Nullable GetFightPhotoFrameStyleConfigById(int id)
	{
		return ConfigFightPhotoFrameStyleById.GetConfig(id, true);
	}

	public List<PhotoSelfieMontage> GetPhotoSelfieMontageListByGender(int gender)
	{
		IReadOnlyList<PhotoSelfieMontage> configList = ConfigPhotoSelfieMontageByGender.GetConfigList(gender, true);
		if (configList == null)
		{
			return new List<PhotoSelfieMontage>();
		}
		return new List<PhotoSelfieMontage>(configList);
	}

	public List<PhotoExpression> GetPhotoExpressionListByGender(int gender)
	{
		IReadOnlyList<PhotoExpression> configList = ConfigPhotoExpressionByGender.GetConfigList(gender, true);
		if (configList == null)
		{
			return new List<PhotoExpression>();
		}
		return new List<PhotoExpression>(configList);
	}

	public Nullable GetDefaultPhotoLight()
	{
		return ConfigPhotoLightById.GetConfig(1, true);
	}

	public static PhotographConfig GetOrCreateInstance()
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
		_Instance = new PhotographConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhotographConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
