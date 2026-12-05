using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AbyssSettle : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? TitleCache;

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

	public string BattleScoreName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsTotalRatio
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string BaseTitle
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

	public int TitleLength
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

	public static AbyssSettle GetRootAsAbyssSettle(ByteBuffer _bb)
	{
		return GetRootAsAbyssSettle(_bb, default);
	}

	public static AbyssSettle GetRootAsAbyssSettle(ByteBuffer _bb, AbyssSettle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AbyssSettle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBattleScoreNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBattleScoreNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBaseTitleBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBaseTitleArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public DicIntString? Title(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, string> Title()
	{
		return TitleIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TitleIter()
	{
		int length = TitleLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = Title(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetTitle(int key)
	{
		EnsureTitleCacheIfNeeded();
		if (!TitleCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTitleCacheIfNeeded()
	{
		if (TitleCache == null)
		{
			TitleCache = TitleIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetTitleFrozenDict()
	{
		EnsureTitleCacheIfNeeded();
		return TitleCache;
	}
}
