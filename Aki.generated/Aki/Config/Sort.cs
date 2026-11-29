using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Sort : IFlatbufferObject
{
	private Table __p;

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

	public int FrontSortListLength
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

	public int BaseSortListLength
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

	public int AttributeSortListLength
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

	public int LastSortListLength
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

	public int LimitNum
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

	public int DataId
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

	public static Sort GetRootAsSort(ByteBuffer _bb)
	{
		return GetRootAsSort(_bb, default);
	}

	public static Sort GetRootAsSort(ByteBuffer _bb, Sort obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Sort __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int FrontSortList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFrontSortListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetFrontSortListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int BaseSortList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBaseSortListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetBaseSortListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int AttributeSortList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAttributeSortListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetAttributeSortListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int LastSortList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLastSortListBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetLastSortListArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int[] AttributeSortList()
	{
		return GetAttributeSortListArray();
	}

	public IEnumerable<int> AttributeSortListIter()
	{
		int length = AttributeSortListLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttributeSortList(i);
		}
	}

	public int[] BaseSortList()
	{
		return GetBaseSortListArray();
	}

	public IEnumerable<int> BaseSortListIter()
	{
		int length = BaseSortListLength;
		for (int i = 0; i < length; i++)
		{
			yield return BaseSortList(i);
		}
	}

	public int[] FrontSortList()
	{
		return GetFrontSortListArray();
	}

	public IEnumerable<int> FrontSortListIter()
	{
		int length = FrontSortListLength;
		for (int i = 0; i < length; i++)
		{
			yield return FrontSortList(i);
		}
	}

	public int[] LastSortList()
	{
		return GetLastSortListArray();
	}

	public IEnumerable<int> LastSortListIter()
	{
		int length = LastSortListLength;
		for (int i = 0; i < length; i++)
		{
			yield return LastSortList(i);
		}
	}
}
