using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RougeResPopularEntrie : IFlatbufferObject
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

	public int Category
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

	public int Rate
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

	public int InstsLength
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

	public string Icon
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

	public string Title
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

	public string Describe
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DescriptionParamLength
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

	public static RougeResPopularEntrie GetRootAsRougeResPopularEntrie(ByteBuffer _bb)
	{
		return GetRootAsRougeResPopularEntrie(_bb, default);
	}

	public static RougeResPopularEntrie GetRootAsRougeResPopularEntrie(ByteBuffer _bb, RougeResPopularEntrie obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RougeResPopularEntrie __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Insts(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInstsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetInstsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescribeBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescribeArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public string DescriptionParam(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] DescriptionParam()
	{
		return DescriptionParamIter().ToArray();
	}

	public IEnumerable<string> DescriptionParamIter()
	{
		int length = DescriptionParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescriptionParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] Insts()
	{
		return GetInstsArray();
	}

	public IEnumerable<int> InstsIter()
	{
		int length = InstsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Insts(i);
		}
	}
}
