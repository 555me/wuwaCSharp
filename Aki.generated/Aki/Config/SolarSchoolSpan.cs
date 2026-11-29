using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolSpan : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? ModifierParamsCache;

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

	public int StartDayIndex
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

	public int EndDayIndex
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

	public string ModifierType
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

	public int ModifierParamsLength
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

	public int Priority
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SolarSchoolSpan GetRootAsSolarSchoolSpan(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolSpan(_bb, default);
	}

	public static SolarSchoolSpan GetRootAsSolarSchoolSpan(ByteBuffer _bb, SolarSchoolSpan obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolSpan __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetModifierTypeBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetModifierTypeArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public DicStringString? ModifierParams(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, string> ModifierParams()
	{
		return ModifierParamsIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> ModifierParamsIter()
	{
		int length = ModifierParamsLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = ModifierParams(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetModifierParams(string key)
	{
		EnsureModifierParamsCacheIfNeeded();
		if (!ModifierParamsCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureModifierParamsCacheIfNeeded()
	{
		if (ModifierParamsCache == null)
		{
			ModifierParamsCache = ModifierParamsIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetModifierParamsFrozenDict()
	{
		EnsureModifierParamsCacheIfNeeded();
		return ModifierParamsCache;
	}
}
