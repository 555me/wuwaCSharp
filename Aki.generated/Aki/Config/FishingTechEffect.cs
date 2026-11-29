using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FishingTechEffect : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ConsumeCache;

	private FrozenDictionary<int, int>? ParamDicCache;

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

	public int Type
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

	public int ConsumeLength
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

	public string Desc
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

	public int ParamsLength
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

	public int ParamDicLength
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

	public int ShowParamsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FishingTechEffect GetRootAsFishingTechEffect(ByteBuffer _bb)
	{
		return GetRootAsFishingTechEffect(_bb, default);
	}

	public static FishingTechEffect GetRootAsFishingTechEffect(ByteBuffer _bb, FishingTechEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FishingTechEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? Consume(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int Params(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetParamsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetParamsArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public DicIntInt? ParamDic(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string ShowParams(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Dictionary<int, int> Consume()
	{
		return ConsumeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ConsumeIter()
	{
		int length = ConsumeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Consume(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> ParamDic()
	{
		return ParamDicIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ParamDicIter()
	{
		int length = ParamDicLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ParamDic(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] Params()
	{
		return GetParamsArray();
	}

	public IEnumerable<int> ParamsIter()
	{
		int length = ParamsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Params(i);
		}
	}

	public string[] ShowParams()
	{
		return ShowParamsIter().ToArray();
	}

	public IEnumerable<string> ShowParamsIter()
	{
		int length = ShowParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = ShowParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int? GetConsume(int key)
	{
		EnsureConsumeCacheIfNeeded();
		if (!ConsumeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetParamDic(int key)
	{
		EnsureParamDicCacheIfNeeded();
		if (!ParamDicCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureConsumeCacheIfNeeded()
	{
		if (ConsumeCache == null)
		{
			ConsumeCache = ConsumeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureParamDicCacheIfNeeded()
	{
		if (ParamDicCache == null)
		{
			ParamDicCache = ParamDicIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetConsumeFrozenDict()
	{
		EnsureConsumeCacheIfNeeded();
		return ConsumeCache;
	}

	public FrozenDictionary<int, int> GetParamDicFrozenDict()
	{
		EnsureParamDicCacheIfNeeded();
		return ParamDicCache;
	}
}
