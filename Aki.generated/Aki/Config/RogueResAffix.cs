using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResAffix : IFlatbufferObject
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

	public int BuffIdLength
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

	public string AffixDesc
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

	public int AffixDescParamLength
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

	public string AffixDescSimple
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueResAffix GetRootAsRogueResAffix(ByteBuffer _bb)
	{
		return GetRootAsRogueResAffix(_bb, default);
	}

	public static RogueResAffix GetRootAsRogueResAffix(ByteBuffer _bb, RogueResAffix obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResAffix __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long BuffId(int j)
	{
		int num = __p.__offset(6);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffIdBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(6, 8));
	}

	public long[] GetBuffIdArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(6) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetAffixDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAffixDescArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public string AffixDescParam(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetAffixDescSimpleBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetAffixDescSimpleArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public string[] AffixDescParam()
	{
		return AffixDescParamIter().ToArray();
	}

	public IEnumerable<string> AffixDescParamIter()
	{
		int length = AffixDescParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = AffixDescParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public long[] BuffId()
	{
		return GetBuffIdArray();
	}

	public IEnumerable<long> BuffIdIter()
	{
		int length = BuffIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffId(i);
		}
	}
}
