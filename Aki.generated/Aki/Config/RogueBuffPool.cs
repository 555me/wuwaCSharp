using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueBuffPool : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? BuffElementCache;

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

	public long BuffId
	{
		get
		{
			int num = __p.__offset(6);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public int PerIdsLength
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

	public int EffectId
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

	public int PerkType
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

	public int Quality
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BuffElementLength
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

	public string BuffIcon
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

	public string BuffDesc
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

	public int BuffDescParamLength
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

	public string BuffDescSimple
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

	public string BuffName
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

	public int RoleId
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

	public int TrialRoleId
	{
		get
		{
			int num = __p.__offset(30);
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

	public static RogueBuffPool GetRootAsRogueBuffPool(ByteBuffer _bb)
	{
		return GetRootAsRogueBuffPool(_bb, default);
	}

	public static RogueBuffPool GetRootAsRogueBuffPool(ByteBuffer _bb, RogueBuffPool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueBuffPool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PerIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPerIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetPerIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public DicIntInt? BuffElement(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetBuffIconBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetBuffIconArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffDescBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetBuffDescArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public string BuffDescParam(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetBuffDescSimpleBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetBuffDescSimpleArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffNameBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetBuffNameArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public string[] BuffDescParam()
	{
		return BuffDescParamIter().ToArray();
	}

	public IEnumerable<string> BuffDescParamIter()
	{
		int length = BuffDescParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = BuffDescParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, int> BuffElement()
	{
		return BuffElementIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> BuffElementIter()
	{
		int length = BuffElementLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = BuffElement(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] PerIds()
	{
		return GetPerIdsArray();
	}

	public IEnumerable<int> PerIdsIter()
	{
		int length = PerIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return PerIds(i);
		}
	}

	public int? GetBuffElement(int key)
	{
		EnsureBuffElementCacheIfNeeded();
		if (!BuffElementCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBuffElementCacheIfNeeded()
	{
		if (BuffElementCache == null)
		{
			BuffElementCache = BuffElementIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetBuffElementFrozenDict()
	{
		EnsureBuffElementCacheIfNeeded();
		return BuffElementCache;
	}
}
