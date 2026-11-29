using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueWeeklyBuffDesc : IFlatbufferObject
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

	public string BuffDsec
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

	public int BuffDsecParamLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueWeeklyBuffDesc GetRootAsRogueWeeklyBuffDesc(ByteBuffer _bb)
	{
		return GetRootAsRogueWeeklyBuffDesc(_bb, default);
	}

	public static RogueWeeklyBuffDesc GetRootAsRogueWeeklyBuffDesc(ByteBuffer _bb, RogueWeeklyBuffDesc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueWeeklyBuffDesc __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBuffDsecBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBuffDsecArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public string BuffDsecParam(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] BuffDsecParam()
	{
		return BuffDsecParamIter().ToArray();
	}

	public IEnumerable<string> BuffDsecParamIter()
	{
		int length = BuffDsecParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = BuffDsecParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
