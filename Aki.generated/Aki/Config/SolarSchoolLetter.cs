using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolLetter : IFlatbufferObject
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

	public int PageListLength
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

	public int PageStart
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

	public int PageEnd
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

	public int StartAnimStyle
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SolarSchoolLetter GetRootAsSolarSchoolLetter(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolLetter(_bb, default);
	}

	public static SolarSchoolLetter GetRootAsSolarSchoolLetter(ByteBuffer _bb, SolarSchoolLetter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolLetter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PageList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPageListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPageListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int[] PageList()
	{
		return GetPageListArray();
	}

	public IEnumerable<int> PageListIter()
	{
		int length = PageListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PageList(i);
		}
	}
}
