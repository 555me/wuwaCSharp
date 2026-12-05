using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SurvivorsWeaponEvolve : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ConditionArgsCache;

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

	public int WeaponId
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

	public int Quality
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

	public int ConditionType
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

	public int ConditionArgsLength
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

	public string EvolveName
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

	public int UnlockDescLength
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

	public string Describe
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SurvivorsWeaponEvolve GetRootAsSurvivorsWeaponEvolve(ByteBuffer _bb)
	{
		return GetRootAsSurvivorsWeaponEvolve(_bb, default);
	}

	public static SurvivorsWeaponEvolve GetRootAsSurvivorsWeaponEvolve(ByteBuffer _bb, SurvivorsWeaponEvolve obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SurvivorsWeaponEvolve __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? ConditionArgs(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetEvolveNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetEvolveNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public string UnlockDesc(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetDescribeBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetDescribeArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> ConditionArgs()
	{
		return ConditionArgsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ConditionArgsIter()
	{
		int length = ConditionArgsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ConditionArgs(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public string[] UnlockDesc()
	{
		return UnlockDescIter().ToArray();
	}

	public IEnumerable<string> UnlockDescIter()
	{
		int length = UnlockDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = UnlockDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int? GetConditionArgs(int key)
	{
		EnsureConditionArgsCacheIfNeeded();
		if (!ConditionArgsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureConditionArgsCacheIfNeeded()
	{
		if (ConditionArgsCache == null)
		{
			ConditionArgsCache = ConditionArgsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetConditionArgsFrozenDict()
	{
		EnsureConditionArgsCacheIfNeeded();
		return ConditionArgsCache;
	}
}
