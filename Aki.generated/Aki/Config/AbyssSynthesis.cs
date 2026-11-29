using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AbyssSynthesis : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? DecomposeInfoCache;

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

	public int Quality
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

	public int DecomposeInfoLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AbyssSynthesis GetRootAsAbyssSynthesis(ByteBuffer _bb)
	{
		return GetRootAsAbyssSynthesis(_bb, default);
	}

	public static AbyssSynthesis GetRootAsAbyssSynthesis(ByteBuffer _bb, AbyssSynthesis obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AbyssSynthesis __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? DecomposeInfo(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> DecomposeInfo()
	{
		return DecomposeInfoIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DecomposeInfoIter()
	{
		int length = DecomposeInfoLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DecomposeInfo(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetDecomposeInfo(int key)
	{
		EnsureDecomposeInfoCacheIfNeeded();
		if (!DecomposeInfoCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDecomposeInfoCacheIfNeeded()
	{
		if (DecomposeInfoCache == null)
		{
			DecomposeInfoCache = DecomposeInfoIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetDecomposeInfoFrozenDict()
	{
		EnsureDecomposeInfoCacheIfNeeded();
		return DecomposeInfoCache;
	}
}
