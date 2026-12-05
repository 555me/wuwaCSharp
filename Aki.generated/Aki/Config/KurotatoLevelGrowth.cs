using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoLevelGrowth : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, float>? PropertyGrowthCache;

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

	public int ActiveLeveld
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ActiveWaveId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PropertyGrowthLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static KurotatoLevelGrowth GetRootAsKurotatoLevelGrowth(ByteBuffer _bb)
	{
		return GetRootAsKurotatoLevelGrowth(_bb, default);
	}

	public static KurotatoLevelGrowth GetRootAsKurotatoLevelGrowth(ByteBuffer _bb, KurotatoLevelGrowth obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoLevelGrowth __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicStringFloat? PropertyGrowth(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringFloat).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, float> PropertyGrowth()
	{
		return PropertyGrowthIter().ToDictionary((DicStringFloat element) => element.Key, (DicStringFloat element) => element.Value);
	}

	public IEnumerable<DicStringFloat> PropertyGrowthIter()
	{
		int length = PropertyGrowthLength;
		for (int i = 0; i < length; i++)
		{
			DicStringFloat? dicStringFloat = PropertyGrowth(i);
			if (dicStringFloat.HasValue)
			{
				yield return dicStringFloat.Value;
			}
		}
	}

	public float? GetPropertyGrowth(string key)
	{
		EnsurePropertyGrowthCacheIfNeeded();
		if (!PropertyGrowthCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsurePropertyGrowthCacheIfNeeded()
	{
		if (PropertyGrowthCache == null)
		{
			PropertyGrowthCache = PropertyGrowthIter().ToFrozenDictionary((DicStringFloat kvp) => kvp.Key, (DicStringFloat kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, float> GetPropertyGrowthFrozenDict()
	{
		EnsurePropertyGrowthCacheIfNeeded();
		return PropertyGrowthCache;
	}
}
