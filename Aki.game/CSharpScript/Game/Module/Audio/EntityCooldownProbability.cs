using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

namespace CSharpScript.Game.Module.Audio;

public class EntityCooldownProbability
{
	public class CooldownRecord
	{
		public double Time { get; set; }

		public double Cooldown { get; set; }
	}

	public int EntityId;

	public int ModelId;

	public BaseTagComponent? TagComp;

	private Dictionary<int, CooldownRecord>? AudioEventCooldownTimeMapByIdInternal;

	private Dictionary<string, CooldownRecord>? AudioEventCooldownTimeMapByNameInternal;

	private Dictionary<int, CooldownRecord> AudioEventCooldownTimeMapById
	{
		get
		{
			if (AudioEventCooldownTimeMapByIdInternal == null)
			{
				AudioEventCooldownTimeMapByIdInternal = new Dictionary<int, CooldownRecord>();
			}
			return AudioEventCooldownTimeMapByIdInternal;
		}
	}

	private Dictionary<string, CooldownRecord> AudioEventCooldownTimeMapByName
	{
		get
		{
			if (AudioEventCooldownTimeMapByNameInternal == null)
			{
				AudioEventCooldownTimeMapByNameInternal = new Dictionary<string, CooldownRecord>();
			}
			return AudioEventCooldownTimeMapByNameInternal;
		}
	}

	public void Init(int id, int modelId)
	{
		EntityId = id;
		ModelId = modelId;
	}

	public void Clear()
	{
		TagComp = null;
		AudioEventCooldownTimeMapByIdInternal?.Clear();
		AudioEventCooldownTimeMapByIdInternal = null;
		AudioEventCooldownTimeMapByNameInternal?.Clear();
		AudioEventCooldownTimeMapByNameInternal = null;
	}

	public bool CheckTimeOutCooldownRecords()
	{
		bool num = AudioEventCooldownTimeMapByIdInternal == null || CheckTimeOutCooldownRecordsImpl(AudioEventCooldownTimeMapByIdInternal);
		bool flag = AudioEventCooldownTimeMapByNameInternal == null || CheckTimeOutCooldownRecordsImpl(AudioEventCooldownTimeMapByNameInternal);
		return num & flag;
	}

	private bool CheckTimeOutCooldownRecordsImpl<T>(Dictionary<T, CooldownRecord> dict) where T : notnull
	{
		List<T> list = new List<T>();
		foreach (KeyValuePair<T, CooldownRecord> item in dict)
		{
			if (Time.Instance.Now - item.Value.Time >= Math.Max(item.Value.Cooldown, 20000.0))
			{
				list.Add(item.Key);
			}
		}
		foreach (T item2 in list)
		{
			dict.Remove(item2);
		}
		return dict.Count == 0;
	}

	public bool CheckPlayAudio(OneOf<int, string> eventObj, IAudioCoolDownWithTagInfo info, bool update = true, bool log = true)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		string rejectReason;
		return CheckPlayAudio(eventObj, info, out rejectReason, update, log);
	}

	public bool CheckPlayAudio(OneOf<int, string> eventObj, IAudioCoolDownWithTagInfo info, out string? rejectReason, bool update = true, bool log = true)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (info.TagProbability != null && info.TagProbability.Num() > 0)
		{
			if (TagComp == null)
			{
				TagComp = EntitySystem.Instance.GetComponent<BaseTagComponent>(EntityId);
			}
			for (int i = 0; i < info.TagProbability.Num(); i++)
			{
				if (TagComp == null)
				{
					break;
				}
				SGameplayTagProbabilityCooldownInfo sGameplayTagProbabilityCooldownInfo = info.TagProbability.Get(i);
				if (sGameplayTagProbabilityCooldownInfo != null && TagComp.HasTag(GameplayTagExtensions.TagId(sGameplayTagProbabilityCooldownInfo.GameplayTag)))
				{
					bool flag = CheckCooldownProbability(eventObj, sGameplayTagProbabilityCooldownInfo.Probability, sGameplayTagProbabilityCooldownInfo.CooldownTime, out rejectReason, update, log);
					_ = flag & update & log;
					return flag;
				}
			}
		}
		bool flag2 = CheckCooldownProbability(eventObj, info.DefaultProbability, info.DefaultCooldownTime, out rejectReason, update, log);
		_ = flag2 & log;
		return flag2;
	}

	public void UpdateCooldownRecord(OneOf<int, string> eventObj, double probability, double cooldownTime, bool log = true)
	{
		if (eventObj.IsT1)
		{
			UpdateCooldownRecordImpl(AudioEventCooldownTimeMapById, eventObj.AsT1, probability, cooldownTime, log);
		}
		else if (eventObj.IsT2)
		{
			UpdateCooldownRecordImpl(AudioEventCooldownTimeMapByName, eventObj.AsT2, probability, cooldownTime, log);
		}
	}

	private void UpdateCooldownRecordImpl<T>(Dictionary<T, CooldownRecord> dict, T eventObj, double probability, double cooldownTime, bool log = true) where T : notnull
	{
		if (dict.TryGetValue(eventObj, out CooldownRecord value))
		{
			_ = Time.Instance.Now;
			_ = value.Time;
		}
		dict[eventObj] = new CooldownRecord
		{
			Time = Time.Instance.Now,
			Cooldown = cooldownTime
		};
	}

	private bool CheckCooldownProbability(OneOf<int, string> eventObj, double probability, double cooldownTime, out string? rejectReason, bool update = true, bool log = true)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		rejectReason = "概率未命中";
		if (GetProbabilityResult<OneOf<int, string>>(eventObj, probability, log))
		{
			double num = -1.0;
			CooldownRecord value2;
			if (eventObj.IsT1)
			{
				if (AudioEventCooldownTimeMapById.TryGetValue(eventObj.AsT1, out CooldownRecord value))
				{
					num = Time.Instance.Now - value.Time;
				}
			}
			else if (eventObj.IsT2 && AudioEventCooldownTimeMapByName.TryGetValue(eventObj.AsT2, out value2))
			{
				num = Time.Instance.Now - value2.Time;
			}
			if (num < 0.0 || num > cooldownTime)
			{
				if ((cooldownTime != 0.0) & update)
				{
					UpdateCooldownRecord(eventObj, probability, cooldownTime, log);
				}
				rejectReason = null;
				return true;
			}
			rejectReason = "冷却中";
		}
		return false;
	}

	private bool GetProbabilityResult<T>(T eventObj, double probability, bool log = true)
	{
		if (Math.Abs(probability - 1.0) < 0.0001 || Math.Abs(probability) < 0.0001)
		{
			return Math.Abs(probability - 1.0) < 0.0001;
		}
		double num = new Random().NextDouble();
		_ = (num >= probability) & log;
		return num < probability;
	}

	public static bool GetProbability(Number probability)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (probability == Number.op_Implicit(1) || probability == Number.op_Implicit(0))
		{
			return probability == Number.op_Implicit(1);
		}
		return Number.op_Implicit(new Random().NextDouble()) < probability;
	}
}
