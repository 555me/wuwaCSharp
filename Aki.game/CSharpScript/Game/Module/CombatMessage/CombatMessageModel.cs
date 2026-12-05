using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Protocol.CombatMessage;

namespace CSharpScript.Game.Module.CombatMessage;

[Model(0)]
public class CombatMessageModel : ModelBase
{
	public const int COUNT_CONTEXT_REMOVE_DELAY = 500;

	public const float BUFFER_TIME_RATE = 1.05f;

	public const int TIME_BUFFER_SIZE = 20;

	public const float TIME_OFFSET_LERP_RATE = 0.1f;

	public const float FIX_BUFFER_TIME = 0.08f;

	public const int TIME_BUFFER_CHECK_COUNT_MIN = 5;

	public const float TIME_BUFFER_CHECK_TIME_MAX = 3f;

	public const float MAX_FLUCTUATE = 0.5f;

	public const float RECORD_UDP_MESSAGE_INTERNAL = 0.2f;

	public const int MESSAGE_ID_MASK = 60;

	public bool MoveSyncUdpMode = true;

	public float MoveSyncUdpSendInterval = 0.03f;

	public bool MoveSyncUdpFullSampling;

	public bool CombatMessageSendPackMode = true;

	public float CombatMessageSendInterval = 0.04f;

	public float CombatMessageSendIntervalMulti = 0.03f;

	public double CombatMessageSendLastTime;

	private long Prefix = 1L;

	private long LastMessageId;

	public readonly Dictionary<long, CombatMessageBuffer> CombatMessageBufferMap = new Dictionary<long, CombatMessageBuffer>();

	public readonly Dictionary<long, CombatMessageBuffer> CombatMessageBufferMapByEntity = new Dictionary<long, CombatMessageBuffer>();

	public bool NeedPushMove;

	public readonly HashSet<IMoveSync> MoveSyncSet = new HashSet<IMoveSync>();

	public bool AnyEntityInFight;

	public bool AnyHateChange;

	public CombatSendPackRequest MessagePack = CombatSendPackRequest.Create();

	private bool CombatMessageSwitch;

	private readonly Dictionary<long, int> SkillContextMap = new Dictionary<long, int>();

	private readonly Dictionary<long, int> SkillHitCountMap = new Dictionary<long, int>();

	private readonly Dictionary<long, Dictionary<int, int>> SkillHitCountByVictimMap = new Dictionary<long, Dictionary<int, int>>();

	private readonly Dictionary<long, int> SkillDamageCountMap = new Dictionary<long, int>();

	private readonly Dictionary<long, Dictionary<int, int>> SkillDamageCountByVictimMap = new Dictionary<long, Dictionary<int, int>>();

	private readonly Dictionary<long, int> BulletDamageCountMap = new Dictionary<long, int>();

	public readonly HashSet<long> SkillDirtySet = new HashSet<long>();

	private readonly Dictionary<long, long> DebugSkillContextMap = new Dictionary<long, long>();

	private readonly Dictionary<long, string> DebugBulletContextMap = new Dictionary<long, string>();

	private static CombatMessageModel? _Instance;

	public static CombatMessageModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		AnyEntityInFight = false;
		return true;
	}

	protected override bool OnChangeMode()
	{
		AnyEntityInFight = false;
		return true;
	}

	public bool AddMoveSync(IMoveSync moveSync)
	{
		if (!MoveSyncSet.Add(moveSync))
		{
			return false;
		}
		return true;
	}

	public bool DeleteMoveSync(IMoveSync moveSync)
	{
		if (!MoveSyncSet.Remove(moveSync))
		{
			return false;
		}
		return true;
	}

	public void SetCombatMessageSwitch(bool isOpen)
	{
		CombatMessageSwitch = isOpen;
	}

	public long GenMessageId()
	{
		long num = ++LastMessageId | (Prefix << 60);
		if (CombatMessageSwitch)
		{
			Log.Instance.Error((ELogModule)144, (ELogAuthor)36, "[GenMessageId]Debug", new ReadOnlySpan<(string, object)>(("messageId", (object)num)));
		}
		return num;
	}

	public void SetLastPrefix(int prefix)
	{
		Prefix = prefix;
	}

	public void SetLastMessageId(long value)
	{
		LastMessageId = value;
	}

	public CombatMessageBuffer? GetMessageBuffer(long creatureDataId)
	{
		if (creatureDataId == 0L)
		{
			return null;
		}
		if (!CombatMessageBufferMap.TryGetValue(creatureDataId, out CombatMessageBuffer value))
		{
			value = new CombatMessageBuffer(creatureDataId);
			CombatMessageBufferMap[creatureDataId] = value;
		}
		return value;
	}

	public CombatMessageBuffer? GetMessageBufferByEntityId(int entityId)
	{
		CombatMessageBufferMapByEntity.TryGetValue(entityId, out CombatMessageBuffer value);
		return value;
	}

	public void SetEntityMap(int entityId, long creatureDataId)
	{
		if (CombatMessageBufferMap.TryGetValue(creatureDataId, out CombatMessageBuffer value))
		{
			CombatMessageBufferMapByEntity[entityId] = value;
		}
	}

	public void TryClearSkillCount(long skillContextId)
	{
		SkillContextMap.TryGetValue(skillContextId, out var value);
		if (value == 0)
		{
			SkillContextMap.Remove(skillContextId);
			SkillHitCountMap.Remove(skillContextId);
			SkillHitCountByVictimMap.Remove(skillContextId);
			SkillDamageCountMap.Remove(skillContextId);
			SkillDamageCountByVictimMap.Remove(skillContextId);
		}
	}

	public void AddSkillRefCount(long? skillContextId)
	{
		if (skillContextId.HasValue && skillContextId.Value > 0)
		{
			SkillContextMap.TryGetValue(skillContextId.Value, out var value);
			SkillContextMap[skillContextId.Value] = value + 1;
			if (value == 0)
			{
				SkillHitCountMap[skillContextId.Value] = 0;
				SkillHitCountByVictimMap[skillContextId.Value] = new Dictionary<int, int>();
				SkillDamageCountMap[skillContextId.Value] = 0;
				SkillDamageCountByVictimMap[skillContextId.Value] = new Dictionary<int, int>();
			}
		}
	}

	public void RemoveSkillRefCount(long? skillContextId)
	{
		if (skillContextId.HasValue && skillContextId.Value > 0 && SkillContextMap.TryGetValue(skillContextId.Value, out var value))
		{
			value--;
			SkillContextMap[skillContextId.Value] = value;
			if (value <= 0)
			{
				SkillDirtySet.Add(skillContextId.Value);
			}
		}
	}

	public void OnBulletAdded(long? skillContextId, long? bulletContextId, string bulletRowName)
	{
		AddSkillRefCount(skillContextId);
		if (bulletContextId.HasValue && bulletContextId.Value > 0)
		{
			BulletDamageCountMap[bulletContextId.Value] = 0;
		}
	}

	public void OnBulletRemoved(long? skillContextId, long? bulletContextId)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		RemoveSkillRefCount(skillContextId);
		if (bulletContextId.HasValue && bulletContextId.Value > 0)
		{
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				BulletDamageCountMap.Remove(bulletContextId.Value);
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
	}

	[Conditional("DEBUG")]
	public void RecordDebugSkillContextInfo(long? skillContextId, int skillId)
	{
	}

	[Conditional("DEBUG")]
	public void ClearDebugSkillContextInfo(long? skillContextId)
	{
	}

	[Conditional("DEBUG")]
	public void RecordDebugBulletContextInfo(long? bulletContextId, string bulletRowName)
	{
	}

	[Conditional("DEBUG")]
	public void ClearDebugBulletContextInfo(long bulletContextId)
	{
	}

	public int? AddSkillHitCount(long? skillContextId)
	{
		if (!skillContextId.HasValue || skillContextId.Value <= 0)
		{
			return null;
		}
		if (!SkillHitCountMap.TryGetValue(skillContextId.Value, out var value))
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Message, null, "技能命中计数器不存在", ("skillContextId", (object)skillContextId));
			return null;
		}
		SkillHitCountMap[skillContextId.Value] = value + 1;
		return value + 1;
	}

	public int? AddSkillHitCountByVictim(long? skillContextId, int victimEntityId)
	{
		if (!skillContextId.HasValue || skillContextId.Value <= 0)
		{
			return null;
		}
		if (!SkillHitCountByVictimMap.TryGetValue(skillContextId.Value, out Dictionary<int, int> value))
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Message, null, "技能对受害者命中计数器不存在", ("skillContextId", (object)skillContextId));
			return null;
		}
		int valueOrDefault = value.GetValueOrDefault(victimEntityId, 0);
		value[victimEntityId] = valueOrDefault + 1;
		return valueOrDefault + 1;
	}

	public int? AddSkillDamageCount(long? skillContextId)
	{
		if (!skillContextId.HasValue || skillContextId.Value <= 0)
		{
			return null;
		}
		if (!SkillDamageCountMap.TryGetValue(skillContextId.Value, out var value))
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Message, null, "技能伤害计数器不存在", ("skillContextId", (object)skillContextId));
			return null;
		}
		SkillDamageCountMap[skillContextId.Value] = value + 1;
		return value + 1;
	}

	public int? AddSkillDamageCountByVictim(long? skillContextId, int victimEntityId)
	{
		if (!skillContextId.HasValue || skillContextId.Value <= 0)
		{
			return null;
		}
		if (!SkillDamageCountByVictimMap.TryGetValue(skillContextId.Value, out Dictionary<int, int> value))
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Message, null, "技能对受害者伤害计数器不存在", ("skillContextId", (object)skillContextId));
			return null;
		}
		int valueOrDefault = value.GetValueOrDefault(victimEntityId, 0);
		value[victimEntityId] = valueOrDefault + 1;
		return valueOrDefault + 1;
	}

	public int? AddBulletDamageCount(long? bulletContextId)
	{
		if (!bulletContextId.HasValue || bulletContextId.Value <= 0)
		{
			return null;
		}
		if (!BulletDamageCountMap.TryGetValue(bulletContextId.Value, out var value))
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Message, null, "子弹命中计数器不存在", ("bulletContextId", (object)bulletContextId));
			return null;
		}
		BulletDamageCountMap[bulletContextId.Value] = value + 1;
		return value + 1;
	}

	public static CombatMessageModel GetOrCreateInstance()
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
		_Instance = new CombatMessageModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CombatMessageModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
