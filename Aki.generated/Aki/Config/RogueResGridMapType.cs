using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResGridMapType : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, int>? DecorationPathCache;

	private FrozenDictionary<string, int>? GroundPathCache;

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

	public string MapType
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

	public int GroundPathLength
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

	public int DecorationPathLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraPathListLength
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

	public int ExtraOffsetListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueResGridMapType GetRootAsRogueResGridMapType(ByteBuffer _bb)
	{
		return GetRootAsRogueResGridMapType(_bb, default);
	}

	public static RogueResGridMapType GetRootAsRogueResGridMapType(ByteBuffer _bb, RogueResGridMapType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResGridMapType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMapTypeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMapTypeArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public DicStringInt? GroundPath(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringInt? DecorationPath(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string ExtraPathList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int ExtraOffsetList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExtraOffsetListBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetExtraOffsetListArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public Dictionary<string, int> DecorationPath()
	{
		return DecorationPathIter().ToDictionary((DicStringInt element) => element.Key, (DicStringInt element) => element.Value);
	}

	public IEnumerable<DicStringInt> DecorationPathIter()
	{
		int length = DecorationPathLength;
		for (int i = 0; i < length; i++)
		{
			DicStringInt? dicStringInt = DecorationPath(i);
			if (dicStringInt.HasValue)
			{
				yield return dicStringInt.Value;
			}
		}
	}

	public int[] ExtraOffsetList()
	{
		return GetExtraOffsetListArray();
	}

	public IEnumerable<int> ExtraOffsetListIter()
	{
		int length = ExtraOffsetListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExtraOffsetList(i);
		}
	}

	public string[] ExtraPathList()
	{
		return ExtraPathListIter().ToArray();
	}

	public IEnumerable<string> ExtraPathListIter()
	{
		int length = ExtraPathListLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraPathList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<string, int> GroundPath()
	{
		return GroundPathIter().ToDictionary((DicStringInt element) => element.Key, (DicStringInt element) => element.Value);
	}

	public IEnumerable<DicStringInt> GroundPathIter()
	{
		int length = GroundPathLength;
		for (int i = 0; i < length; i++)
		{
			DicStringInt? dicStringInt = GroundPath(i);
			if (dicStringInt.HasValue)
			{
				yield return dicStringInt.Value;
			}
		}
	}

	public int? GetDecorationPath(string key)
	{
		EnsureDecorationPathCacheIfNeeded();
		if (!DecorationPathCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetGroundPath(string key)
	{
		EnsureGroundPathCacheIfNeeded();
		if (!GroundPathCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDecorationPathCacheIfNeeded()
	{
		if (DecorationPathCache == null)
		{
			DecorationPathCache = DecorationPathIter().ToFrozenDictionary((DicStringInt kvp) => kvp.Key, (DicStringInt kvp) => kvp.Value);
		}
	}

	private void EnsureGroundPathCacheIfNeeded()
	{
		if (GroundPathCache == null)
		{
			GroundPathCache = GroundPathIter().ToFrozenDictionary((DicStringInt kvp) => kvp.Key, (DicStringInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, int> GetDecorationPathFrozenDict()
	{
		EnsureDecorationPathCacheIfNeeded();
		return DecorationPathCache;
	}

	public FrozenDictionary<string, int> GetGroundPathFrozenDict()
	{
		EnsureGroundPathCacheIfNeeded();
		return GroundPathCache;
	}
}
