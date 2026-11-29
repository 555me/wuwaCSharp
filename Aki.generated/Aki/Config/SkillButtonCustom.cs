using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SkillButtonCustom : IFlatbufferObject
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

	public int Type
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

	public int TagIdsLength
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

	public int BuffIdsLength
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

	public int ParamsLength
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

	public static SkillButtonCustom GetRootAsSkillButtonCustom(ByteBuffer _bb)
	{
		return GetRootAsSkillButtonCustom(_bb, default);
	}

	public static SkillButtonCustom GetRootAsSkillButtonCustom(ByteBuffer _bb, SkillButtonCustom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SkillButtonCustom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int TagIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetTagIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public long BuffIds(int j)
	{
		int num = __p.__offset(10);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(10, 8));
	}

	public long[] GetBuffIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(10) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public string Params(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public long[] BuffIds()
	{
		return GetBuffIdsArray();
	}

	public IEnumerable<long> BuffIdsIter()
	{
		int length = BuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffIds(i);
		}
	}

	public string[] Params()
	{
		return ParamsIter().ToArray();
	}

	public IEnumerable<string> ParamsIter()
	{
		int length = ParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = Params(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] TagIds()
	{
		return GetTagIdsArray();
	}

	public IEnumerable<int> TagIdsIter()
	{
		int length = TagIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TagIds(i);
		}
	}
}
