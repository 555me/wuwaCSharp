using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Audio;

[Model(0)]
public class MechaAudioModel : ModelBase
{
	private readonly Dictionary<(int PlayerId, long CreatureDataId), EntityCooldownProbability> CooldownRecords = new Dictionary<(int, long), EntityCooldownProbability>();

	private static MechaAudioModel? _Instance;

	public static MechaAudioModel Instance => _Instance;

	public bool TryConsume(int playerId, long creatureDataId, int entityId, EMechaAudioType type, IAudioCoolDownWithTagInfo rule, IAudioCoolDownWithTagInfo? globalRule, out string? rejectReason)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		(int, long) key = (playerId, creatureDataId);
		if (!CooldownRecords.TryGetValue(key, out EntityCooldownProbability value))
		{
			value = new EntityCooldownProbability();
		}
		value.Init(entityId, 0);
		if (globalRule != null && !value.CheckPlayAudio(OneOf<int, string>.op_Implicit(0), globalRule, out rejectReason, update: false, log: false))
		{
			rejectReason = "公共" + rejectReason;
			return false;
		}
		if (!value.CheckPlayAudio(OneOf<int, string>.op_Implicit((int)type), rule, out rejectReason, update: true, log: false))
		{
			return false;
		}
		if (globalRule != null)
		{
			value.UpdateCooldownRecord(OneOf<int, string>.op_Implicit(0), globalRule.DefaultProbability, globalRule.DefaultCooldownTime, log: false);
		}
		CooldownRecords[key] = value;
		return true;
	}

	public void CheckTimeOutCooldownRecords()
	{
		List<(int, long)> list = new List<(int, long)>();
		foreach (KeyValuePair<(int, long), EntityCooldownProbability> cooldownRecord in CooldownRecords)
		{
			if (cooldownRecord.Value.CheckTimeOutCooldownRecords())
			{
				cooldownRecord.Value.Clear();
				list.Add(cooldownRecord.Key);
			}
		}
		foreach (var item in list)
		{
			CooldownRecords.Remove(item);
		}
	}

	public void ClearWorld()
	{
		foreach (EntityCooldownProbability value in CooldownRecords.Values)
		{
			value.Clear();
		}
		CooldownRecords.Clear();
	}

	protected override bool OnClear()
	{
		ClearWorld();
		return true;
	}

	public static MechaAudioModel GetOrCreateInstance()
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
		_Instance = new MechaAudioModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechaAudioModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
