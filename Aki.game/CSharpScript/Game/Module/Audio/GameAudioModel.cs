using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Audio;

public class GameAudioModel : ModelBase
{
	private VehicleAudioEventInfo? VehicleAudioInfoInternal;

	private readonly Dictionary<int, EntityCooldownProbability> EntityTagProbabilityMap = new Dictionary<int, EntityCooldownProbability>();

	private static GameAudioModel? _Instance;

	private VehicleAudioEventInfo VehicleAudioInfo
	{
		get
		{
			if (VehicleAudioInfoInternal == null)
			{
				VehicleAudioInfoInternal = new VehicleAudioEventInfo();
				VehicleAudioInfoInternal.Init();
			}
			return VehicleAudioInfoInternal;
		}
	}

	public static GameAudioModel Instance => _Instance;

	public void CheckTimeOutCooldownRecords()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, EntityCooldownProbability> item in EntityTagProbabilityMap)
		{
			if (item.Value.CheckTimeOutCooldownRecords())
			{
				item.Value.Clear();
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			EntityTagProbabilityMap.Remove(item2);
		}
	}

	public bool CheckAudioProbabilityInfo(int entityId, OneOf<int, string> eventObj, IAudioCoolDownWithTagInfo? param = null, bool update = true, bool log = true, bool checkMorph = true)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (param == null)
		{
			return true;
		}
		int valueOrDefault = (EntitySystem.Instance.GetComponent<CharacterMorphComponent>(entityId)?.GetMorphData()?.ModelId).GetValueOrDefault();
		if (checkMorph && valueOrDefault != 0 && !GameAudioController.Instance.CheckMorphAudioPlay(valueOrDefault, eventObj))
		{
			return false;
		}
		if (param.TagProbability == null || param.TagProbability.Num() == 0)
		{
			if (param.DefaultCooldownTime == 0)
			{
				return EntityCooldownProbability.GetProbability(Number.op_Implicit(param.DefaultProbability));
			}
			if (param.DefaultProbability == 0.0)
			{
				return false;
			}
		}
		int cooldownMapKey = GetCooldownMapKey(entityId, valueOrDefault);
		if (!EntityTagProbabilityMap.ContainsKey(cooldownMapKey))
		{
			EntityCooldownProbability entityCooldownProbability = new EntityCooldownProbability();
			entityCooldownProbability.Init(entityId, valueOrDefault);
			bool flag = entityCooldownProbability.CheckPlayAudio(eventObj, param, update, log);
			if (flag)
			{
				EntityTagProbabilityMap[cooldownMapKey] = entityCooldownProbability;
			}
			return flag;
		}
		return EntityTagProbabilityMap[cooldownMapKey].CheckPlayAudio(eventObj, param, update, log);
	}

	public void UpdateAudioCooldownRecord(int entityId, OneOf<int, string> eventObj, double probability, int cooldownTime, bool log = true)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		int valueOrDefault = (EntitySystem.Instance.GetComponent<CharacterMorphComponent>(entityId)?.GetMorphData()?.ModelId).GetValueOrDefault();
		int cooldownMapKey = GetCooldownMapKey(entityId, valueOrDefault);
		EntityTagProbabilityMap[cooldownMapKey].UpdateCooldownRecord(eventObj, probability, cooldownTime, log);
	}

	private int GetCooldownMapKey(int entityId, int modelId)
	{
		int result = entityId;
		if (modelId != 0 && GameAudioController.Instance.HasMorphAudioConfig(modelId))
		{
			result = modelId;
		}
		return result;
	}

	public void AddAllGondolaMusic(Entity entity)
	{
		VehicleAudioInfo.AddAllGondolaMusic(entity);
	}

	public void StopAllGondolaMusic()
	{
		VehicleAudioInfo.StopAllGondolaMusic();
	}

	public void GondolaGetOnAudioEvent(Entity entity)
	{
		VehicleAudioInfo.GondolaGetOnAudioEvent(entity);
	}

	public void RegisterDriveAudioEvent(int roleId, int roleCreatureId)
	{
		VehicleAudioInfo.RegisterDriveAudioEvent(roleId, roleCreatureId);
	}

	public void RemoveDriveAudioEvent()
	{
		VehicleAudioInfo.RemoveDriveAudioEvent();
	}

	public bool PlayRideSharingPlotAudio(EGondolaVoiceTriggeredType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return VehicleAudioInfo.PlayRideSharingPlotAudio(type);
	}

	public bool CheckRideSharingState()
	{
		return VehicleAudioInfo.CheckRideSharingState();
	}

	public void RegisterFishingAudioEvent()
	{
		VehicleAudioInfo.RegisterFishingAudioEvent();
	}

	public void RemoveFishingAudioEvent()
	{
		VehicleAudioInfo.RemoveFishingAudioEvent();
	}

	public bool PlayFishingAudio(EGondolaVoiceTriggeredType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return VehicleAudioInfo.PlayFishingAudio(type);
	}

	public void RegisterMotorDriveAudioEvent(int roleId, int roleCreatureId)
	{
		VehicleAudioInfo.RegisterMotorDriveAudioEvent(roleId, roleCreatureId);
	}

	public void RemoveMotorDriveAudioEvent()
	{
		VehicleAudioInfo.RemoveMotorDriveAudioEvent();
	}

	public bool PlayMotorPlotAudio(EGondolaVoiceTriggeredType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return VehicleAudioInfo.PlayMotorPlotAudioDefault(type);
	}

	public bool CheckMotorState()
	{
		return VehicleAudioInfo.CheckMotorState();
	}

	public static GameAudioModel GetOrCreateInstance()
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
		_Instance = new GameAudioModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GameAudioModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
