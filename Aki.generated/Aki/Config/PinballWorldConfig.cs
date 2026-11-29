using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PinballWorldConfig : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, float>? ComboEfficiencyBuffsCache;

	private FrozenDictionary<int, string>? CommonBuffIconMapCache;

	private FrozenDictionary<int, int>? TipsTimeCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MapId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ShapeWorldDaPath
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ShapeWorldBoundsDaPath
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ShapeMaterialDtPath
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EntityDtPath
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BulletDtPath
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkillDtPath
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public Vector? CameraLocation
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public Vector? CameraRotation
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CameraFov
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LaunchSplineYOffset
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

	public int FeverBarYOffset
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

	public int ForceLaunchTime
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CommonBuffIconMapLength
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

	public int FeverBarDissolveRangeLength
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

	public int DamageResultAttrRatio
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageResultTeamRatiosLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DamageResultClassRatiosLength
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float DamageResultSkillRatio
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TipsTimeLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RoleChargeMaxBuffId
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

	public int SettleDelay
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ComboEfficiencyBuffsLength
	{
		get
		{
			int num = __p.__offset(50);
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

	public static PinballWorldConfig GetRootAsPinballWorldConfig(ByteBuffer _bb)
	{
		return GetRootAsPinballWorldConfig(_bb, default);
	}

	public static PinballWorldConfig GetRootAsPinballWorldConfig(ByteBuffer _bb, PinballWorldConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PinballWorldConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetShapeWorldDaPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetShapeWorldDaPathArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShapeWorldBoundsDaPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetShapeWorldBoundsDaPathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShapeMaterialDtPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetShapeMaterialDtPathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEntityDtPathBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetEntityDtPathArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBulletDtPathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetBulletDtPathArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillDtPathBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetSkillDtPathArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public DicIntString? CommonBuffIconMap(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public float FeverBarDissolveRange(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetFeverBarDissolveRangeBytes()
	{
		return __p.__vector_as_span<float>(34, 4);
	}

	public float[] GetFeverBarDissolveRangeArray()
	{
		return __p.__vector_as_array<float>(34) ?? Array.Empty<float>();
	}

	public float DamageResultTeamRatios(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetDamageResultTeamRatiosBytes()
	{
		return __p.__vector_as_span<float>(38, 4);
	}

	public float[] GetDamageResultTeamRatiosArray()
	{
		return __p.__vector_as_array<float>(38) ?? Array.Empty<float>();
	}

	public float DamageResultClassRatios(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetDamageResultClassRatiosBytes()
	{
		return __p.__vector_as_span<float>(40, 4);
	}

	public float[] GetDamageResultClassRatiosArray()
	{
		return __p.__vector_as_array<float>(40) ?? Array.Empty<float>();
	}

	public DicIntInt? TipsTime(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntFloat? ComboEfficiencyBuffs(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntFloat).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, float> ComboEfficiencyBuffs()
	{
		return ComboEfficiencyBuffsIter().ToDictionary((DicIntFloat element) => element.Key, (DicIntFloat element) => element.Value);
	}

	public IEnumerable<DicIntFloat> ComboEfficiencyBuffsIter()
	{
		int length = ComboEfficiencyBuffsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntFloat? dicIntFloat = ComboEfficiencyBuffs(i);
			if (dicIntFloat.HasValue)
			{
				yield return dicIntFloat.Value;
			}
		}
	}

	public Dictionary<int, string> CommonBuffIconMap()
	{
		return CommonBuffIconMapIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> CommonBuffIconMapIter()
	{
		int length = CommonBuffIconMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = CommonBuffIconMap(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public float[] DamageResultClassRatios()
	{
		return GetDamageResultClassRatiosArray();
	}

	public IEnumerable<float> DamageResultClassRatiosIter()
	{
		int length = DamageResultClassRatiosLength;
		for (int i = 0; i < length; i++)
		{
			yield return DamageResultClassRatios(i);
		}
	}

	public float[] DamageResultTeamRatios()
	{
		return GetDamageResultTeamRatiosArray();
	}

	public IEnumerable<float> DamageResultTeamRatiosIter()
	{
		int length = DamageResultTeamRatiosLength;
		for (int i = 0; i < length; i++)
		{
			yield return DamageResultTeamRatios(i);
		}
	}

	public float[] FeverBarDissolveRange()
	{
		return GetFeverBarDissolveRangeArray();
	}

	public IEnumerable<float> FeverBarDissolveRangeIter()
	{
		int length = FeverBarDissolveRangeLength;
		for (int i = 0; i < length; i++)
		{
			yield return FeverBarDissolveRange(i);
		}
	}

	public Dictionary<int, int> TipsTime()
	{
		return TipsTimeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> TipsTimeIter()
	{
		int length = TipsTimeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = TipsTime(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public float? GetComboEfficiencyBuffs(int key)
	{
		EnsureComboEfficiencyBuffsCacheIfNeeded();
		if (!ComboEfficiencyBuffsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetCommonBuffIconMap(int key)
	{
		EnsureCommonBuffIconMapCacheIfNeeded();
		if (!CommonBuffIconMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public int? GetTipsTime(int key)
	{
		EnsureTipsTimeCacheIfNeeded();
		if (!TipsTimeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureComboEfficiencyBuffsCacheIfNeeded()
	{
		if (ComboEfficiencyBuffsCache == null)
		{
			ComboEfficiencyBuffsCache = ComboEfficiencyBuffsIter().ToFrozenDictionary((DicIntFloat kvp) => kvp.Key, (DicIntFloat kvp) => kvp.Value);
		}
	}

	private void EnsureCommonBuffIconMapCacheIfNeeded()
	{
		if (CommonBuffIconMapCache == null)
		{
			CommonBuffIconMapCache = CommonBuffIconMapIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureTipsTimeCacheIfNeeded()
	{
		if (TipsTimeCache == null)
		{
			TipsTimeCache = TipsTimeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, float> GetComboEfficiencyBuffsFrozenDict()
	{
		EnsureComboEfficiencyBuffsCacheIfNeeded();
		return ComboEfficiencyBuffsCache;
	}

	public FrozenDictionary<int, string> GetCommonBuffIconMapFrozenDict()
	{
		EnsureCommonBuffIconMapCacheIfNeeded();
		return CommonBuffIconMapCache;
	}

	public FrozenDictionary<int, int> GetTipsTimeFrozenDict()
	{
		EnsureTipsTimeCacheIfNeeded();
		return TipsTimeCache;
	}
}
