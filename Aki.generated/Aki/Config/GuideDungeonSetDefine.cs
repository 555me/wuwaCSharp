using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GuideDungeonSetDefine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string StrId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DungeonIdListLength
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

	public int DungeonTypeSetListLength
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

	public int ExcludeIdListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GuideDungeonSetDefine GetRootAsGuideDungeonSetDefine(ByteBuffer _bb)
	{
		return GetRootAsGuideDungeonSetDefine(_bb, default);
	}

	public static GuideDungeonSetDefine GetRootAsGuideDungeonSetDefine(ByteBuffer _bb, GuideDungeonSetDefine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GuideDungeonSetDefine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStrIdBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStrIdArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}

	public int DungeonIdList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDungeonIdListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetDungeonIdListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int DungeonTypeSetList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDungeonTypeSetListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetDungeonTypeSetListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int ExcludeIdList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExcludeIdListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetExcludeIdListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] DungeonIdList()
	{
		return GetDungeonIdListArray();
	}

	public IEnumerable<int> DungeonIdListIter()
	{
		int length = DungeonIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return DungeonIdList(i);
		}
	}

	public int[] DungeonTypeSetList()
	{
		return GetDungeonTypeSetListArray();
	}

	public IEnumerable<int> DungeonTypeSetListIter()
	{
		int length = DungeonTypeSetListLength;
		for (int i = 0; i < length; i++)
		{
			yield return DungeonTypeSetList(i);
		}
	}

	public int[] ExcludeIdList()
	{
		return GetExcludeIdListArray();
	}

	public IEnumerable<int> ExcludeIdListIter()
	{
		int length = ExcludeIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExcludeIdList(i);
		}
	}
}
