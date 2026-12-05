using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResTaskTheme : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? TabNamesCache;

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

	public int RoleImageLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TabNamesLength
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

	public static RogueResTaskTheme GetRootAsRogueResTaskTheme(ByteBuffer _bb)
	{
		return GetRootAsRogueResTaskTheme(_bb, default);
	}

	public static RogueResTaskTheme GetRootAsRogueResTaskTheme(ByteBuffer _bb, RogueResTaskTheme obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResTaskTheme __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RoleImage(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRoleImageBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRoleImageArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public DicIntString? TabNames(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] RoleImage()
	{
		return GetRoleImageArray();
	}

	public IEnumerable<int> RoleImageIter()
	{
		int length = RoleImageLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleImage(i);
		}
	}

	public Dictionary<int, string> TabNames()
	{
		return TabNamesIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TabNamesIter()
	{
		int length = TabNamesLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = TabNames(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetTabNames(int key)
	{
		EnsureTabNamesCacheIfNeeded();
		if (!TabNamesCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTabNamesCacheIfNeeded()
	{
		if (TabNamesCache == null)
		{
			TabNamesCache = TabNamesIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetTabNamesFrozenDict()
	{
		EnsureTabNamesCacheIfNeeded();
		return TabNamesCache;
	}
}
