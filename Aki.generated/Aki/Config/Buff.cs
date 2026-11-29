using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Buff : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public long Id
	{
		get
		{
			int num = __p.__offset(4);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public string GeDesc
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DurationPolicy
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DurationCalculationPolicyLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DurationMagnitudeLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DurationMagnitude2Length
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool BDurationAffectedByBulletTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int FormationPolicy
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Probability
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 10000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float Period
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool BExecutePeriodicEffectOnApplication
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PeriodicInhibitionPolicy
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GameAttributeID
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CalculationPolicyLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ModifierMagnitudeLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ModifierMagnitude2Length
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int StackingType
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 2;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DefaultStackCount
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StackAppendCount
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StackLimitCount
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StackDurationRefreshPolicy
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StackPeriodResetPolicy
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StackExpirationRemoveNumber
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool BDenyOverflowApplication
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool BClearStackOnOverflow
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool BRequireModifierSuccessToTriggerCues
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool BSuppressStackingCues
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int GameplayCueIdsLength
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GrantedTagsLength
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ApplicationSourceTagRequirementsLength
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ApplicationSourceTagIgnoresLength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ApplicationTagRequirementsLength
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ApplicationTagIgnoresLength
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OngoingTagRequirementsLength
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OngoingTagIgnoresLength
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RemovalTagRequirementsLength
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RemovalTagIgnoresLength
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RemoveBuffWithTagsLength
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GrantedApplicationImmunityTagsLength
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GrantedApplicationImmunityTagIgnoresLength
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PrematureExpirationEffectsLength
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RoutineExpirationEffectsLength
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OverflowEffectsLength
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RelatedExtraEffectBuffIdLength
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraEffectID
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExtraEffectParametersLength
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraEffectParametersGrow1Length
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraEffectParametersGrow2Length
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraEffectRequirementsLength
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraEffectReqParaLength
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraEffectReqSetting
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExtraEffectCDLength
	{
		get
		{
			int num = __p.__offset(106);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraEffectCdForTargetLength
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraEffectRemoveStackNum
	{
		get
		{
			int num = __p.__offset(110);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExtraEffectProbabilityLength
	{
		get
		{
			int num = __p.__offset(112);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BuffActionLength
	{
		get
		{
			int num = __p.__offset(114);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TagLogicLength
	{
		get
		{
			int num = __p.__offset(116);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool DeadRemove
	{
		get
		{
			int num = __p.__offset(118);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RelatedAttributeBuffIdLength
	{
		get
		{
			int num = __p.__offset(120);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool BOnlyLocalAdd
	{
		get
		{
			int num = __p.__offset(122);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ReplaceBuffIdsLength
	{
		get
		{
			int num = __p.__offset(124);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ReplaceConditionsLength
	{
		get
		{
			int num = __p.__offset(126);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraEffectParametersGrow3Length
	{
		get
		{
			int num = __p.__offset(128);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RemoveBuffWithTags2Length
	{
		get
		{
			int num = __p.__offset(130);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Buff GetRootAsBuff(ByteBuffer _bb)
	{
		return GetRootAsBuff(_bb, default);
	}

	public static Buff GetRootAsBuff(ByteBuffer _bb, Buff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Buff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGeDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetGeDescArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public int DurationCalculationPolicy(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDurationCalculationPolicyBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetDurationCalculationPolicyArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public float DurationMagnitude(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetDurationMagnitudeBytes()
	{
		return __p.__vector_as_span<float>(12, 4);
	}

	public float[] GetDurationMagnitudeArray()
	{
		return __p.__vector_as_array<float>(12) ?? Array.Empty<float>();
	}

	public float DurationMagnitude2(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetDurationMagnitude2Bytes()
	{
		return __p.__vector_as_span<float>(14, 4);
	}

	public float[] GetDurationMagnitude2Array()
	{
		return __p.__vector_as_array<float>(14) ?? Array.Empty<float>();
	}

	public int CalculationPolicy(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCalculationPolicyBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetCalculationPolicyArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public int ModifierMagnitude(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetModifierMagnitudeBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetModifierMagnitudeArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public int ModifierMagnitude2(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetModifierMagnitude2Bytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetModifierMagnitude2Array()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public long GameplayCueIds(int j)
	{
		int num = __p.__offset(58);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetGameplayCueIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(58, 8));
	}

	public long[] GetGameplayCueIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(58) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public string GrantedTags(int j)
	{
		int num = __p.__offset(60);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ApplicationSourceTagRequirements(int j)
	{
		int num = __p.__offset(62);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ApplicationSourceTagIgnores(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ApplicationTagRequirements(int j)
	{
		int num = __p.__offset(66);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ApplicationTagIgnores(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string OngoingTagRequirements(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string OngoingTagIgnores(int j)
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string RemovalTagRequirements(int j)
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string RemovalTagIgnores(int j)
	{
		int num = __p.__offset(76);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string RemoveBuffWithTags(int j)
	{
		int num = __p.__offset(78);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string GrantedApplicationImmunityTags(int j)
	{
		int num = __p.__offset(80);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string GrantedApplicationImmunityTagIgnores(int j)
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public long PrematureExpirationEffects(int j)
	{
		int num = __p.__offset(84);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetPrematureExpirationEffectsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(84, 8));
	}

	public long[] GetPrematureExpirationEffectsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(84) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long RoutineExpirationEffects(int j)
	{
		int num = __p.__offset(86);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetRoutineExpirationEffectsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(86, 8));
	}

	public long[] GetRoutineExpirationEffectsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(86) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long OverflowEffects(int j)
	{
		int num = __p.__offset(88);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetOverflowEffectsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(88, 8));
	}

	public long[] GetOverflowEffectsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(88) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long RelatedExtraEffectBuffId(int j)
	{
		int num = __p.__offset(90);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetRelatedExtraEffectBuffIdBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(90, 8));
	}

	public long[] GetRelatedExtraEffectBuffIdArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(90) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public string ExtraEffectParameters(int j)
	{
		int num = __p.__offset(94);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int ExtraEffectParametersGrow1(int j)
	{
		int num = __p.__offset(96);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExtraEffectParametersGrow1Bytes()
	{
		return __p.__vector_as_span<int>(96, 4);
	}

	public int[] GetExtraEffectParametersGrow1Array()
	{
		return __p.__vector_as_array<int>(96) ?? Array.Empty<int>();
	}

	public int ExtraEffectParametersGrow2(int j)
	{
		int num = __p.__offset(98);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExtraEffectParametersGrow2Bytes()
	{
		return __p.__vector_as_span<int>(98, 4);
	}

	public int[] GetExtraEffectParametersGrow2Array()
	{
		return __p.__vector_as_array<int>(98) ?? Array.Empty<int>();
	}

	public int ExtraEffectRequirements(int j)
	{
		int num = __p.__offset(100);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExtraEffectRequirementsBytes()
	{
		return __p.__vector_as_span<int>(100, 4);
	}

	public int[] GetExtraEffectRequirementsArray()
	{
		return __p.__vector_as_array<int>(100) ?? Array.Empty<int>();
	}

	public string ExtraEffectReqPara(int j)
	{
		int num = __p.__offset(102);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public float ExtraEffectCD(int j)
	{
		int num = __p.__offset(106);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetExtraEffectCDBytes()
	{
		return __p.__vector_as_span<float>(106, 4);
	}

	public float[] GetExtraEffectCDArray()
	{
		return __p.__vector_as_array<float>(106) ?? Array.Empty<float>();
	}

	public float ExtraEffectCdForTarget(int j)
	{
		int num = __p.__offset(108);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetExtraEffectCdForTargetBytes()
	{
		return __p.__vector_as_span<float>(108, 4);
	}

	public float[] GetExtraEffectCdForTargetArray()
	{
		return __p.__vector_as_array<float>(108) ?? Array.Empty<float>();
	}

	public int ExtraEffectProbability(int j)
	{
		int num = __p.__offset(112);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExtraEffectProbabilityBytes()
	{
		return __p.__vector_as_span<int>(112, 4);
	}

	public int[] GetExtraEffectProbabilityArray()
	{
		return __p.__vector_as_array<int>(112) ?? Array.Empty<int>();
	}

	public string BuffAction(int j)
	{
		int num = __p.__offset(114);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IntArray? TagLogic(int j)
	{
		int num = __p.__offset(116);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public long RelatedAttributeBuffId(int j)
	{
		int num = __p.__offset(120);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetRelatedAttributeBuffIdBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(120, 8));
	}

	public long[] GetRelatedAttributeBuffIdArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(120) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long ReplaceBuffIds(int j)
	{
		int num = __p.__offset(124);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetReplaceBuffIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(124, 8));
	}

	public long[] GetReplaceBuffIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(124) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public string ReplaceConditions(int j)
	{
		int num = __p.__offset(126);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ExtraEffectParametersGrow3(int j)
	{
		int num = __p.__offset(128);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string RemoveBuffWithTags2(int j)
	{
		int num = __p.__offset(130);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] ApplicationSourceTagIgnores()
	{
		return ApplicationSourceTagIgnoresIter().ToArray();
	}

	public IEnumerable<string> ApplicationSourceTagIgnoresIter()
	{
		int length = ApplicationSourceTagIgnoresLength;
		for (int i = 0; i < length; i++)
		{
			string text = ApplicationSourceTagIgnores(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ApplicationSourceTagRequirements()
	{
		return ApplicationSourceTagRequirementsIter().ToArray();
	}

	public IEnumerable<string> ApplicationSourceTagRequirementsIter()
	{
		int length = ApplicationSourceTagRequirementsLength;
		for (int i = 0; i < length; i++)
		{
			string text = ApplicationSourceTagRequirements(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ApplicationTagIgnores()
	{
		return ApplicationTagIgnoresIter().ToArray();
	}

	public IEnumerable<string> ApplicationTagIgnoresIter()
	{
		int length = ApplicationTagIgnoresLength;
		for (int i = 0; i < length; i++)
		{
			string text = ApplicationTagIgnores(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ApplicationTagRequirements()
	{
		return ApplicationTagRequirementsIter().ToArray();
	}

	public IEnumerable<string> ApplicationTagRequirementsIter()
	{
		int length = ApplicationTagRequirementsLength;
		for (int i = 0; i < length; i++)
		{
			string text = ApplicationTagRequirements(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] BuffAction()
	{
		return BuffActionIter().ToArray();
	}

	public IEnumerable<string> BuffActionIter()
	{
		int length = BuffActionLength;
		for (int i = 0; i < length; i++)
		{
			string text = BuffAction(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] CalculationPolicy()
	{
		return GetCalculationPolicyArray();
	}

	public IEnumerable<int> CalculationPolicyIter()
	{
		int length = CalculationPolicyLength;
		for (int i = 0; i < length; i++)
		{
			yield return CalculationPolicy(i);
		}
	}

	public int[] DurationCalculationPolicy()
	{
		return GetDurationCalculationPolicyArray();
	}

	public IEnumerable<int> DurationCalculationPolicyIter()
	{
		int length = DurationCalculationPolicyLength;
		for (int i = 0; i < length; i++)
		{
			yield return DurationCalculationPolicy(i);
		}
	}

	public float[] DurationMagnitude()
	{
		return GetDurationMagnitudeArray();
	}

	public IEnumerable<float> DurationMagnitudeIter()
	{
		int length = DurationMagnitudeLength;
		for (int i = 0; i < length; i++)
		{
			yield return DurationMagnitude(i);
		}
	}

	public float[] DurationMagnitude2()
	{
		return GetDurationMagnitude2Array();
	}

	public IEnumerable<float> DurationMagnitude2Iter()
	{
		int length = DurationMagnitude2Length;
		for (int i = 0; i < length; i++)
		{
			yield return DurationMagnitude2(i);
		}
	}

	public float[] ExtraEffectCD()
	{
		return GetExtraEffectCDArray();
	}

	public IEnumerable<float> ExtraEffectCDIter()
	{
		int length = ExtraEffectCDLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExtraEffectCD(i);
		}
	}

	public float[] ExtraEffectCdForTarget()
	{
		return GetExtraEffectCdForTargetArray();
	}

	public IEnumerable<float> ExtraEffectCdForTargetIter()
	{
		int length = ExtraEffectCdForTargetLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExtraEffectCdForTarget(i);
		}
	}

	public string[] ExtraEffectParameters()
	{
		return ExtraEffectParametersIter().ToArray();
	}

	public IEnumerable<string> ExtraEffectParametersIter()
	{
		int length = ExtraEffectParametersLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraEffectParameters(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ExtraEffectParametersGrow1()
	{
		return GetExtraEffectParametersGrow1Array();
	}

	public IEnumerable<int> ExtraEffectParametersGrow1Iter()
	{
		int length = ExtraEffectParametersGrow1Length;
		for (int i = 0; i < length; i++)
		{
			yield return ExtraEffectParametersGrow1(i);
		}
	}

	public int[] ExtraEffectParametersGrow2()
	{
		return GetExtraEffectParametersGrow2Array();
	}

	public IEnumerable<int> ExtraEffectParametersGrow2Iter()
	{
		int length = ExtraEffectParametersGrow2Length;
		for (int i = 0; i < length; i++)
		{
			yield return ExtraEffectParametersGrow2(i);
		}
	}

	public string[] ExtraEffectParametersGrow3()
	{
		return ExtraEffectParametersGrow3Iter().ToArray();
	}

	public IEnumerable<string> ExtraEffectParametersGrow3Iter()
	{
		int length = ExtraEffectParametersGrow3Length;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraEffectParametersGrow3(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ExtraEffectProbability()
	{
		return GetExtraEffectProbabilityArray();
	}

	public IEnumerable<int> ExtraEffectProbabilityIter()
	{
		int length = ExtraEffectProbabilityLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExtraEffectProbability(i);
		}
	}

	public string[] ExtraEffectReqPara()
	{
		return ExtraEffectReqParaIter().ToArray();
	}

	public IEnumerable<string> ExtraEffectReqParaIter()
	{
		int length = ExtraEffectReqParaLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraEffectReqPara(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ExtraEffectRequirements()
	{
		return GetExtraEffectRequirementsArray();
	}

	public IEnumerable<int> ExtraEffectRequirementsIter()
	{
		int length = ExtraEffectRequirementsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExtraEffectRequirements(i);
		}
	}

	public long[] GameplayCueIds()
	{
		return GetGameplayCueIdsArray();
	}

	public IEnumerable<long> GameplayCueIdsIter()
	{
		int length = GameplayCueIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return GameplayCueIds(i);
		}
	}

	public string[] GrantedApplicationImmunityTagIgnores()
	{
		return GrantedApplicationImmunityTagIgnoresIter().ToArray();
	}

	public IEnumerable<string> GrantedApplicationImmunityTagIgnoresIter()
	{
		int length = GrantedApplicationImmunityTagIgnoresLength;
		for (int i = 0; i < length; i++)
		{
			string text = GrantedApplicationImmunityTagIgnores(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] GrantedApplicationImmunityTags()
	{
		return GrantedApplicationImmunityTagsIter().ToArray();
	}

	public IEnumerable<string> GrantedApplicationImmunityTagsIter()
	{
		int length = GrantedApplicationImmunityTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = GrantedApplicationImmunityTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] GrantedTags()
	{
		return GrantedTagsIter().ToArray();
	}

	public IEnumerable<string> GrantedTagsIter()
	{
		int length = GrantedTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = GrantedTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ModifierMagnitude()
	{
		return GetModifierMagnitudeArray();
	}

	public IEnumerable<int> ModifierMagnitudeIter()
	{
		int length = ModifierMagnitudeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ModifierMagnitude(i);
		}
	}

	public int[] ModifierMagnitude2()
	{
		return GetModifierMagnitude2Array();
	}

	public IEnumerable<int> ModifierMagnitude2Iter()
	{
		int length = ModifierMagnitude2Length;
		for (int i = 0; i < length; i++)
		{
			yield return ModifierMagnitude2(i);
		}
	}

	public string[] OngoingTagIgnores()
	{
		return OngoingTagIgnoresIter().ToArray();
	}

	public IEnumerable<string> OngoingTagIgnoresIter()
	{
		int length = OngoingTagIgnoresLength;
		for (int i = 0; i < length; i++)
		{
			string text = OngoingTagIgnores(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] OngoingTagRequirements()
	{
		return OngoingTagRequirementsIter().ToArray();
	}

	public IEnumerable<string> OngoingTagRequirementsIter()
	{
		int length = OngoingTagRequirementsLength;
		for (int i = 0; i < length; i++)
		{
			string text = OngoingTagRequirements(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public long[] OverflowEffects()
	{
		return GetOverflowEffectsArray();
	}

	public IEnumerable<long> OverflowEffectsIter()
	{
		int length = OverflowEffectsLength;
		for (int i = 0; i < length; i++)
		{
			yield return OverflowEffects(i);
		}
	}

	public long[] PrematureExpirationEffects()
	{
		return GetPrematureExpirationEffectsArray();
	}

	public IEnumerable<long> PrematureExpirationEffectsIter()
	{
		int length = PrematureExpirationEffectsLength;
		for (int i = 0; i < length; i++)
		{
			yield return PrematureExpirationEffects(i);
		}
	}

	public long[] RelatedAttributeBuffId()
	{
		return GetRelatedAttributeBuffIdArray();
	}

	public IEnumerable<long> RelatedAttributeBuffIdIter()
	{
		int length = RelatedAttributeBuffIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return RelatedAttributeBuffId(i);
		}
	}

	public long[] RelatedExtraEffectBuffId()
	{
		return GetRelatedExtraEffectBuffIdArray();
	}

	public IEnumerable<long> RelatedExtraEffectBuffIdIter()
	{
		int length = RelatedExtraEffectBuffIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return RelatedExtraEffectBuffId(i);
		}
	}

	public string[] RemovalTagIgnores()
	{
		return RemovalTagIgnoresIter().ToArray();
	}

	public IEnumerable<string> RemovalTagIgnoresIter()
	{
		int length = RemovalTagIgnoresLength;
		for (int i = 0; i < length; i++)
		{
			string text = RemovalTagIgnores(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] RemovalTagRequirements()
	{
		return RemovalTagRequirementsIter().ToArray();
	}

	public IEnumerable<string> RemovalTagRequirementsIter()
	{
		int length = RemovalTagRequirementsLength;
		for (int i = 0; i < length; i++)
		{
			string text = RemovalTagRequirements(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] RemoveBuffWithTags()
	{
		return RemoveBuffWithTagsIter().ToArray();
	}

	public IEnumerable<string> RemoveBuffWithTagsIter()
	{
		int length = RemoveBuffWithTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = RemoveBuffWithTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] RemoveBuffWithTags2()
	{
		return RemoveBuffWithTags2Iter().ToArray();
	}

	public IEnumerable<string> RemoveBuffWithTags2Iter()
	{
		int length = RemoveBuffWithTags2Length;
		for (int i = 0; i < length; i++)
		{
			string text = RemoveBuffWithTags2(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public long[] ReplaceBuffIds()
	{
		return GetReplaceBuffIdsArray();
	}

	public IEnumerable<long> ReplaceBuffIdsIter()
	{
		int length = ReplaceBuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ReplaceBuffIds(i);
		}
	}

	public string[] ReplaceConditions()
	{
		return ReplaceConditionsIter().ToArray();
	}

	public IEnumerable<string> ReplaceConditionsIter()
	{
		int length = ReplaceConditionsLength;
		for (int i = 0; i < length; i++)
		{
			string text = ReplaceConditions(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public long[] RoutineExpirationEffects()
	{
		return GetRoutineExpirationEffectsArray();
	}

	public IEnumerable<long> RoutineExpirationEffectsIter()
	{
		int length = RoutineExpirationEffectsLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoutineExpirationEffects(i);
		}
	}

	public IntArray[] TagLogic()
	{
		return TagLogicIter().ToArray();
	}

	public IEnumerable<IntArray> TagLogicIter()
	{
		int length = TagLogicLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = TagLogic(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}
}
