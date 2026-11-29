using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhotoSetup : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? SubOptionsCache;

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

	public int ValueType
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

	public string Name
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

	public int Type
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

	public int OptionsLength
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

	public int DefaultOptionIndex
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

	public int DefaultDropDownIndex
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

	public int SubOptionsLength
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

	public int SubOptionBanType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ValueRangeLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsReverseSet
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float ChangeValue
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0.1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsShowRedDot
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLocalStorage
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int Digits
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

	public string Unit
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

	public bool IsShowInPS5
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsShowInXbox
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhotoSetup GetRootAsPhotoSetup(ByteBuffer _bb)
	{
		return GetRootAsPhotoSetup(_bb, default);
	}

	public static PhotoSetup GetRootAsPhotoSetup(ByteBuffer _bb, PhotoSetup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhotoSetup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public string Options(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntIntArray? SubOptions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public float ValueRange(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetValueRangeBytes()
	{
		return __p.__vector_as_span<float>(22, 4);
	}

	public float[] GetValueRangeArray()
	{
		return __p.__vector_as_array<float>(22) ?? Array.Empty<float>();
	}

	public Span<byte> GetUnitBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetUnitArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public string[] Options()
	{
		return OptionsIter().ToArray();
	}

	public IEnumerable<string> OptionsIter()
	{
		int length = OptionsLength;
		for (int i = 0; i < length; i++)
		{
			string text = Options(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, IntArray> SubOptions()
	{
		return SubOptionsIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> SubOptionsIter()
	{
		int length = SubOptionsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = SubOptions(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public float[] ValueRange()
	{
		return GetValueRangeArray();
	}

	public IEnumerable<float> ValueRangeIter()
	{
		int length = ValueRangeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ValueRange(i);
		}
	}

	public IntArray? GetSubOptions(int key)
	{
		EnsureSubOptionsCacheIfNeeded();
		if (!SubOptionsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureSubOptionsCacheIfNeeded()
	{
		if (SubOptionsCache == null)
		{
			SubOptionsCache = SubOptionsIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetSubOptionsFrozenDict()
	{
		EnsureSubOptionsCacheIfNeeded();
		return SubOptionsCache;
	}
}
