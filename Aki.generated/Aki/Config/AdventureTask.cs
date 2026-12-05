using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AdventureTask : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? JumpToCache;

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

	public int ChapterId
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

	public string TaskText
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

	public int RecordIdLength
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

	public int NeedProgress
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DropIds
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PathId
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

	public int JumpToLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AdventureTask GetRootAsAdventureTask(ByteBuffer _bb)
	{
		return GetRootAsAdventureTask(_bb, default);
	}

	public static AdventureTask GetRootAsAdventureTask(ByteBuffer _bb, AdventureTask obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AdventureTask __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTaskTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTaskTextArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public int RecordId(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecordIdBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRecordIdArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public DicIntString? JumpTo(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, string> JumpTo()
	{
		return JumpToIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> JumpToIter()
	{
		int length = JumpToLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = JumpTo(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] RecordId()
	{
		return GetRecordIdArray();
	}

	public IEnumerable<int> RecordIdIter()
	{
		int length = RecordIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecordId(i);
		}
	}

	public string? GetJumpTo(int key)
	{
		EnsureJumpToCacheIfNeeded();
		if (!JumpToCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureJumpToCacheIfNeeded()
	{
		if (JumpToCache == null)
		{
			JumpToCache = JumpToIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetJumpToFrozenDict()
	{
		EnsureJumpToCacheIfNeeded();
		return JumpToCache;
	}
}
