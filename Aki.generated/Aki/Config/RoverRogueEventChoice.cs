using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoverRogueEventChoice : IFlatbufferObject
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

	public string Desc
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

	public int ParamsLength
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

	public string BriefDesc
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BriefDescParamsLength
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

	public static RoverRogueEventChoice GetRootAsRoverRogueEventChoice(ByteBuffer _bb)
	{
		return GetRootAsRoverRogueEventChoice(_bb, default);
	}

	public static RoverRogueEventChoice GetRootAsRoverRogueEventChoice(ByteBuffer _bb, RoverRogueEventChoice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoverRogueEventChoice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public string Params(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetBriefDescBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBriefDescArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public string BriefDescParams(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] BriefDescParams()
	{
		return BriefDescParamsIter().ToArray();
	}

	public IEnumerable<string> BriefDescParamsIter()
	{
		int length = BriefDescParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = BriefDescParams(i);
			if (text != null)
			{
				yield return text;
			}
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
}
