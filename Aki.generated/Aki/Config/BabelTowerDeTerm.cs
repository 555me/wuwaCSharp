using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BabelTowerDeTerm : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? DifficultPreLevelStarCache;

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

	public int GroupId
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

	public int DifficultPreLevelLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DifficultPreLevelStarLength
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

	public int Star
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

	public int Line
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Texture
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

	public string NameText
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

	public string DesText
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BabelTowerDeTerm GetRootAsBabelTowerDeTerm(ByteBuffer _bb)
	{
		return GetRootAsBabelTowerDeTerm(_bb, default);
	}

	public static BabelTowerDeTerm GetRootAsBabelTowerDeTerm(ByteBuffer _bb, BabelTowerDeTerm obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BabelTowerDeTerm __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DifficultPreLevel(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDifficultPreLevelBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetDifficultPreLevelArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public DicIntInt? DifficultPreLevelStar(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetTextureBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetTextureArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameTextBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetNameTextArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDesTextBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDesTextArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public int[] DifficultPreLevel()
	{
		return GetDifficultPreLevelArray();
	}

	public IEnumerable<int> DifficultPreLevelIter()
	{
		int length = DifficultPreLevelLength;
		for (int i = 0; i < length; i++)
		{
			yield return DifficultPreLevel(i);
		}
	}

	public Dictionary<int, int> DifficultPreLevelStar()
	{
		return DifficultPreLevelStarIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DifficultPreLevelStarIter()
	{
		int length = DifficultPreLevelStarLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DifficultPreLevelStar(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetDifficultPreLevelStar(int key)
	{
		EnsureDifficultPreLevelStarCacheIfNeeded();
		if (!DifficultPreLevelStarCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDifficultPreLevelStarCacheIfNeeded()
	{
		if (DifficultPreLevelStarCache == null)
		{
			DifficultPreLevelStarCache = DifficultPreLevelStarIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetDifficultPreLevelStarFrozenDict()
	{
		EnsureDifficultPreLevelStarCacheIfNeeded();
		return DifficultPreLevelStarCache;
	}
}
