using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Tetris : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? TargetResultCache;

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

	public int ActivityId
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

	public int GroupId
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

	public int UnlockId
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

	public int Mode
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

	public int TargetResultLength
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

	public int TargetResultsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OpenDay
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

	public int DropId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BlockNum
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string TotalLevelName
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

	public string LevelName
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelDes
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ReduceDiffCntLength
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

	public int TakeBackCnt
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HelpId
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FlowIdLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ConditionGroup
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

	public bool EnableRotation
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TetrisRotationConfig? RotationConfig
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return default(TetrisRotationConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TetrisBombConfig? BombConfig
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return default(TetrisBombConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool NeedRecord
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Tetris GetRootAsTetris(ByteBuffer _bb)
	{
		return GetRootAsTetris(_bb, default);
	}

	public static Tetris GetRootAsTetris(ByteBuffer _bb, Tetris obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Tetris __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? TargetResult(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IntIntMap? TargetResults(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IntIntMap).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetTotalLevelNameBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetTotalLevelNameArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelNameBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetLevelNameArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelDesBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetLevelDesArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public int ReduceDiffCnt(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetReduceDiffCntBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetReduceDiffCntArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public string FlowId(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] FlowId()
	{
		return FlowIdIter().ToArray();
	}

	public IEnumerable<string> FlowIdIter()
	{
		int length = FlowIdLength;
		for (int i = 0; i < length; i++)
		{
			string text = FlowId(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ReduceDiffCnt()
	{
		return GetReduceDiffCntArray();
	}

	public IEnumerable<int> ReduceDiffCntIter()
	{
		int length = ReduceDiffCntLength;
		for (int i = 0; i < length; i++)
		{
			yield return ReduceDiffCnt(i);
		}
	}

	public Dictionary<int, int> TargetResult()
	{
		return TargetResultIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> TargetResultIter()
	{
		int length = TargetResultLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = TargetResult(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public IntIntMap[] TargetResults()
	{
		return TargetResultsIter().ToArray();
	}

	public IEnumerable<IntIntMap> TargetResultsIter()
	{
		int length = TargetResultsLength;
		for (int i = 0; i < length; i++)
		{
			IntIntMap? intIntMap = TargetResults(i);
			if (intIntMap.HasValue)
			{
				yield return intIntMap.Value;
			}
		}
	}

	public int? GetTargetResult(int key)
	{
		EnsureTargetResultCacheIfNeeded();
		if (!TargetResultCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTargetResultCacheIfNeeded()
	{
		if (TargetResultCache == null)
		{
			TargetResultCache = TargetResultIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetTargetResultFrozenDict()
	{
		EnsureTargetResultCacheIfNeeded();
		return TargetResultCache;
	}
}
