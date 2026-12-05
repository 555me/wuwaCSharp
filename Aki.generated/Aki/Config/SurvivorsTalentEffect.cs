using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SurvivorsTalentEffect : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ConsumeCache;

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

	public int Effect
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

	public int ShowType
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

	public int UnlockItemLength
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

	public string Title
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

	public string Tag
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

	public string Desc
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

	public int DescParamsLength
	{
		get
		{
			int num = __p.__offset(20);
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

	public static SurvivorsTalentEffect GetRootAsSurvivorsTalentEffect(ByteBuffer _bb)
	{
		return GetRootAsSurvivorsTalentEffect(_bb, default);
	}

	public static SurvivorsTalentEffect GetRootAsSurvivorsTalentEffect(ByteBuffer _bb, SurvivorsTalentEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SurvivorsTalentEffect __assign(int _i, ByteBuffer _bb)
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

	public int UnlockItem(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnlockItemBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetUnlockItemArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTagBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetTagArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public string DescParams(int j)
	{
		int num = __p.__offset(20);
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

	public string[] DescParams()
	{
		return DescParamsIter().ToArray();
	}

	public IEnumerable<string> DescParamsIter()
	{
		int length = DescParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] UnlockItem()
	{
		return GetUnlockItemArray();
	}

	public IEnumerable<int> UnlockItemIter()
	{
		int length = UnlockItemLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnlockItem(i);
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

	private void EnsureConsumeCacheIfNeeded()
	{
		if (ConsumeCache == null)
		{
			ConsumeCache = ConsumeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetConsumeFrozenDict()
	{
		EnsureConsumeCacheIfNeeded();
		return ConsumeCache;
	}
}
