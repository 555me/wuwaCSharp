using System;
using Aki.Config;
using UnrealEngine;

public class EntityAkComponentConfig : ConfigBase
{
	private const int DEFAULT_DB_ID = 0;

	private static EntityAkComponentConfig? _Instance;

	public static EntityAkComponentConfig Instance => _Instance;

	public Nullable GetEntityAkComponentConfig(Entity entity)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return null;
		}
		string entityPbModelConfigId = component.EntityPbModelConfigId;
		return ConfigEntityAudioConfigByIdWithZero.GetConfig(entityPbModelConfigId, entityPbModelConfigId, entityPbModelConfigId, true);
	}

	public FoleySynthAllConfig? GetEntityFoleySynthConfig(Entity entity)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return null;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(component.GetPbDataId());
		int num = ((roleDataById != null && roleDataById.IsTrialRole()) ? roleDataById.GetRoleId() : component.GetPbDataId());
		Nullable config = ConfigFoleySynthConfigByIdWithDefaultId.GetConfig(0, num, num, num, true);
		if (config.HasValue)
		{
			FoleySynthConfig valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.Id == 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Id", num);
				buffer[1] = ("现替换Id", 0);
				instance.Warn((ELogModule)34, (ELogAuthor)58, "该角色未在角色音频配置表中配置 /Config/y.音频组件配置表/音频运动实体配置", (ReadOnlySpan<(string, object)>)buffer);
				return null;
			}
			FoleySynthAllConfig allConfig = new FoleySynthAllConfig();
			foreach (int item in valueOrDefault.Model1ConfigIter())
			{
				Nullable config2 = ConfigFoleySynthBoneConfigById.GetConfig(item, true);
				if (config2.HasValue)
				{
					FoleySynthBoneConfig config3 = config2.GetValueOrDefault();
					FoleySynthModel1Config model1Config = new FoleySynthModel1Config
					{
						BoneName = FNameUtil.GetDynamicFName(config3.BoneName),
						Ceil = config3.Model1Ceil,
						CeilEvent = config3.Model1CeilEventPath,
						Floor = config3.Model1Floor,
						FloorEvent = config3.Model1FloorEventPath
					};
					allConfig.CurLoadCount++;
					ResourceSystem.Instance.LoadAsync<UAkRtpc>(config3.Model1RtpcPath, (Action<UAkRtpc, string>)((UAkRtpc? rptc, string _) =>
					{
						model1Config.Rtpc = rptc;
						allConfig.CurLoadCount--;
						if (model1Config.Rtpc == null)
						{
							Log instance4 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
							buffer4[0] = ("Id", config3.Id);
							buffer4[1] = ("Path", config3.Model1RtpcPath);
							instance4.Warn((ELogModule)34, (ELogAuthor)58, "音频组件配置表配置的音频路径无效 /Config/y.音频组件配置表/角色音频配置", (ReadOnlySpan<(string, object)>)buffer4);
						}
					}), 100, "js_undefined");
					model1Config.CeilInterpolation = config3.Model1CeilInterpolation;
					model1Config.FloorInterpolation = config3.Model1FloorInterpolation;
					allConfig.FoleySynthModel1Configs.Add(model1Config);
				}
				else
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("Id", item);
					buffer2[1] = ("ConfigId", item);
					instance2.Warn((ELogModule)34, (ELogAuthor)58, "音频组件配置表配置的音频骨骼Id无效 /Config/y.音频组件配置表/角色音频配置", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}
			foreach (int item2 in valueOrDefault.Model2ConfigIter())
			{
				Nullable config2 = ConfigFoleySynthBoneConfigById.GetConfig(item2, true);
				if (config2.HasValue)
				{
					FoleySynthBoneConfig config4 = config2.GetValueOrDefault();
					FoleySynthModel2Config model2Config = new FoleySynthModel2Config
					{
						BoneName = FNameUtil.GetDynamicFName(config4.BoneName),
						Ceil = config4.Model2Ceil,
						CeilEvent = config4.Model2CeilEventPath,
						Floor = config4.Model2Floor,
						FloorEvent = config4.Model2FloorPath,
						FloorPrecent = config4.Model2FloorPrecent
					};
					allConfig.CurLoadCount++;
					ResourceSystem.Instance.LoadAsync<UAkRtpc>(config4.Model2RptcVelocityMax, (Action<UAkRtpc, string>)((UAkRtpc? rtpcVelMax, string _) =>
					{
						model2Config.RtpcVelMax = rtpcVelMax;
						allConfig.CurLoadCount--;
						if (model2Config.RtpcVelMax == null)
						{
							Log instance4 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
							buffer4[0] = ("Id", config4.Id);
							buffer4[1] = ("Path", config4.Model2RptcVelocityMax);
							instance4.Warn((ELogModule)34, (ELogAuthor)58, "音频组件配置表配置的音频路径无效 /Config/y.音频组件配置表/角色音频配置", (ReadOnlySpan<(string, object)>)buffer4);
						}
					}), 100, "js_undefined");
					allConfig.CurLoadCount++;
					ResourceSystem.Instance.LoadAsync<UAkRtpc>(config4.Model2RptcAccelerationMax, (Action<UAkRtpc, string>)((UAkRtpc? rptcAccMax, string _) =>
					{
						model2Config.RtpcAccMax = rptcAccMax;
						allConfig.CurLoadCount--;
						if (model2Config.RtpcAccMax == null)
						{
							Log instance4 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
							buffer4[0] = ("Id", config4.Id);
							buffer4[1] = ("Path", config4.Model2RptcAccelerationMax);
							instance4.Warn((ELogModule)34, (ELogAuthor)58, "音频组件配置表配置的音频路径无效 /Config/y.音频组件配置表/角色音频配置", (ReadOnlySpan<(string, object)>)buffer4);
						}
					}), 100, "js_undefined");
					allConfig.CurLoadCount++;
					ResourceSystem.Instance.LoadAsync<UAkRtpc>(config4.Model2RptcVelocityDuring, (Action<UAkRtpc, string>)((UAkRtpc? rtpcVelDur, string _) =>
					{
						model2Config.RtpcVelDur = rtpcVelDur;
						allConfig.CurLoadCount--;
						if (model2Config.RtpcVelDur == null)
						{
							Log instance4 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
							buffer4[0] = ("Id", config4.Id);
							buffer4[1] = ("Path", config4.Model2RptcVelocityDuring);
							instance4.Warn((ELogModule)34, (ELogAuthor)58, "音频组件配置表配置的音频路径无效 /Config/y.音频组件配置表/角色音频配置", (ReadOnlySpan<(string, object)>)buffer4);
						}
					}), 100, "js_undefined");
					model2Config.CeilInterpolation = config4.Model2CeilInterpolation;
					model2Config.FloorInterpolation = config4.Model2FloorInterpolation;
					allConfig.FoleySynthModel2Configs.Add(model2Config);
				}
				else
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("Id", item2);
					buffer3[1] = ("ConfigId", item2);
					instance3.Warn((ELogModule)34, (ELogAuthor)58, "音频组件配置表配置的音频骨骼Id无效 /Config/y.音频组件配置表/角色音频配置", (ReadOnlySpan<(string, object)>)buffer3);
				}
			}
			allConfig.Model2AccelerationMaxCount = valueOrDefault.Model2AccMaxCount;
			allConfig.Model2VelocityMaxCount = valueOrDefault.Model2VelMaxCount;
			return allConfig;
		}
		Log.Instance.Warn((ELogModule)34, (ELogAuthor)58, "该角色未在角色音频配置表中默认值配置 /Config/y.音频组件配置表/音频运动实体配置", new ReadOnlySpan<(string, object)>(("默认值Id", (object)0)));
		return null;
	}

	public Nullable GetCharacterAudioConfigByEntity(Entity entity)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return null;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(component.GetPbDataId());
		int configId = ((roleDataById != null && roleDataById.IsTrialRole()) ? roleDataById.GetRoleId() : component.GetPbDataId());
		return GetCharacterAudioConfigByConfigId(configId);
	}

	public Nullable GetCharacterAudioConfigByConfigId(int configId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCharacterAudioConfigByIdWithDefaultId.GetConfig(0, configId, configId, configId, true);
		if (!config.HasValue)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)58, "该角色未在角色音频配置表中默认值配置 /Config/y.音频组件配置表/角色音频配置 ", new ReadOnlySpan<(string, object)>(("默认值Id", (object)0)));
			return null;
		}
		CharacterAudioConfig value = config.Value;
		if (value.Id == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", configId);
			buffer[1] = ("现替换Id", 0);
			instance.Warn((ELogModule)34, (ELogAuthor)58, "该角色未在角色音频配置表中配置 /Config/y.音频组件配置表/角色音频配置 ", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return config;
	}

	public static EntityAkComponentConfig GetOrCreateInstance()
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
		_Instance = new EntityAkComponentConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EntityAkComponentConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
