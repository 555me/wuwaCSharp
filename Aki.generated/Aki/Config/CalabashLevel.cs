using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct CalabashLevel : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? BuffDescriptionMapCache;

	private FrozenDictionary<int, int>? QualityDropWeightCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Level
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

	public int LevelUpExp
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

	public int LevelUpCondition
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

	public int TempCatchGain
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LowCostTempCatchGain
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int IntensifyCaptureGuarantee
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LowCostIntensifyCaptureGuarantee
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BuffIdsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string BuffDescription
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelUpDescription
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string QualityDescription
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BuffDescriptionMapLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Cost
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

	public int RewardId
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 4301;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int QualityDropWeightLength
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

	public string ReachTextChangeColor
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ReachTextOutlineColor
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ReachTextOutlineSize
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string TexPatternStatePath
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TexAddLight
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static CalabashLevel GetRootAsCalabashLevel(ByteBuffer _bb)
	{
		return GetRootAsCalabashLevel(_bb, default);
	}

	public static CalabashLevel GetRootAsCalabashLevel(ByteBuffer _bb, CalabashLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public CalabashLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BuffIds(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffIdsBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetBuffIdsArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public Span<byte> GetBuffDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetBuffDescriptionArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelUpDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetLevelUpDescriptionArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQualityDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetQualityDescriptionArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public DicIntInt? BuffDescriptionMap(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? QualityDropWeight(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetReachTextChangeColorBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetReachTextChangeColorArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetReachTextOutlineColorBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetReachTextOutlineColorArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTexPatternStatePathBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetTexPatternStatePathArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTexAddLightBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetTexAddLightArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> BuffDescriptionMap()
	{
		return BuffDescriptionMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> BuffDescriptionMapIter()
	{
		int length = BuffDescriptionMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = BuffDescriptionMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] BuffIds()
	{
		return GetBuffIdsArray();
	}

	public IEnumerable<int> BuffIdsIter()
	{
		int length = BuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffIds(i);
		}
	}

	public Dictionary<int, int> QualityDropWeight()
	{
		return QualityDropWeightIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> QualityDropWeightIter()
	{
		int length = QualityDropWeightLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = QualityDropWeight(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetBuffDescriptionMap(int key)
	{
		EnsureBuffDescriptionMapCacheIfNeeded();
		if (!BuffDescriptionMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetQualityDropWeight(int key)
	{
		EnsureQualityDropWeightCacheIfNeeded();
		if (!QualityDropWeightCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBuffDescriptionMapCacheIfNeeded()
	{
		if (BuffDescriptionMapCache == null)
		{
			BuffDescriptionMapCache = BuffDescriptionMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureQualityDropWeightCacheIfNeeded()
	{
		if (QualityDropWeightCache == null)
		{
			QualityDropWeightCache = QualityDropWeightIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetBuffDescriptionMapFrozenDict()
	{
		EnsureBuffDescriptionMapCacheIfNeeded();
		return BuffDescriptionMapCache;
	}

	public FrozenDictionary<int, int> GetQualityDropWeightFrozenDict()
	{
		EnsureQualityDropWeightCacheIfNeeded();
		return QualityDropWeightCache;
	}
}
