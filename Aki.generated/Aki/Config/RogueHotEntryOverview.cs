using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueHotEntryOverview : IFlatbufferObject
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

	public int ParamShowPercentLength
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

	public int DescLength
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

	public int SortId
	{
		get
		{
			int num = __p.__offset(12);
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

	public static RogueHotEntryOverview GetRootAsRogueHotEntryOverview(ByteBuffer _bb)
	{
		return GetRootAsRogueHotEntryOverview(_bb, default);
	}

	public static RogueHotEntryOverview GetRootAsRogueHotEntryOverview(ByteBuffer _bb, RogueHotEntryOverview obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueHotEntryOverview __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public bool ParamShowPercent(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return false;
		}
		return __p.bb.Get(__p.__vector(num) + j) != 0;
	}

	public Span<bool> GetParamShowPercentBytes()
	{
		return __p.__vector_as_span<bool>(8, 1);
	}

	public bool[] GetParamShowPercentArray()
	{
		return __p.__vector_as_array<bool>(8) ?? Array.Empty<bool>();
	}

	public string Desc(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] Desc()
	{
		return DescIter().ToArray();
	}

	public IEnumerable<string> DescIter()
	{
		int length = DescLength;
		for (int i = 0; i < length; i++)
		{
			string text = Desc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public bool[] ParamShowPercent()
	{
		return GetParamShowPercentArray();
	}

	public IEnumerable<bool> ParamShowPercentIter()
	{
		int length = ParamShowPercentLength;
		for (int i = 0; i < length; i++)
		{
			yield return ParamShowPercent(i);
		}
	}
}
