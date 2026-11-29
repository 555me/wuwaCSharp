using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct EncircleMap : IFlatbufferObject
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

	public int MapID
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

	public int Column1Length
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

	public int Column2Length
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

	public int Column3Length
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

	public int Column4Length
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

	public int Column5Length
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

	public int Column6Length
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

	public int Column7Length
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Column8Length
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

	public int Column9Length
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Column10Length
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Column11Length
	{
		get
		{
			int num = __p.__offset(28);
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

	public static EncircleMap GetRootAsEncircleMap(ByteBuffer _bb)
	{
		return GetRootAsEncircleMap(_bb, default);
	}

	public static EncircleMap GetRootAsEncircleMap(ByteBuffer _bb, EncircleMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public EncircleMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Column1(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn1Bytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetColumn1Array()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int Column2(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn2Bytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetColumn2Array()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int Column3(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn3Bytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetColumn3Array()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int Column4(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn4Bytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetColumn4Array()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int Column5(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn5Bytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetColumn5Array()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int Column6(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn6Bytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetColumn6Array()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int Column7(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn7Bytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetColumn7Array()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int Column8(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn8Bytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetColumn8Array()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int Column9(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn9Bytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetColumn9Array()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int Column10(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn10Bytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetColumn10Array()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int Column11(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetColumn11Bytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetColumn11Array()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int[] Column1()
	{
		return GetColumn1Array();
	}

	public IEnumerable<int> Column1Iter()
	{
		int length = Column1Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column1(i);
		}
	}

	public int[] Column10()
	{
		return GetColumn10Array();
	}

	public IEnumerable<int> Column10Iter()
	{
		int length = Column10Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column10(i);
		}
	}

	public int[] Column11()
	{
		return GetColumn11Array();
	}

	public IEnumerable<int> Column11Iter()
	{
		int length = Column11Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column11(i);
		}
	}

	public int[] Column2()
	{
		return GetColumn2Array();
	}

	public IEnumerable<int> Column2Iter()
	{
		int length = Column2Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column2(i);
		}
	}

	public int[] Column3()
	{
		return GetColumn3Array();
	}

	public IEnumerable<int> Column3Iter()
	{
		int length = Column3Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column3(i);
		}
	}

	public int[] Column4()
	{
		return GetColumn4Array();
	}

	public IEnumerable<int> Column4Iter()
	{
		int length = Column4Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column4(i);
		}
	}

	public int[] Column5()
	{
		return GetColumn5Array();
	}

	public IEnumerable<int> Column5Iter()
	{
		int length = Column5Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column5(i);
		}
	}

	public int[] Column6()
	{
		return GetColumn6Array();
	}

	public IEnumerable<int> Column6Iter()
	{
		int length = Column6Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column6(i);
		}
	}

	public int[] Column7()
	{
		return GetColumn7Array();
	}

	public IEnumerable<int> Column7Iter()
	{
		int length = Column7Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column7(i);
		}
	}

	public int[] Column8()
	{
		return GetColumn8Array();
	}

	public IEnumerable<int> Column8Iter()
	{
		int length = Column8Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column8(i);
		}
	}

	public int[] Column9()
	{
		return GetColumn9Array();
	}

	public IEnumerable<int> Column9Iter()
	{
		int length = Column9Length;
		for (int i = 0; i < length; i++)
		{
			yield return Column9(i);
		}
	}
}
