using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoBroadcast : IFlatbufferObject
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

	public string GroupStageCheerText1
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

	public string GroupStageCheerText2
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

	public string GroupStageChampText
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

	public string AdvanceStageCheerText1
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

	public string AdvanceStageCheerText2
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

	public string AdvanceStageChampText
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

	public string ShowMatchText
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ShowMatchChampText
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FinalStageCheerText1
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FinalStageCheerText2
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FinalStageChampText
	{
		get
		{
			int num = __p.__offset(26);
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

	public static DangoBroadcast GetRootAsDangoBroadcast(ByteBuffer _bb)
	{
		return GetRootAsDangoBroadcast(_bb, default);
	}

	public static DangoBroadcast GetRootAsDangoBroadcast(ByteBuffer _bb, DangoBroadcast obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoBroadcast __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGroupStageCheerText1Bytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetGroupStageCheerText1Array()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGroupStageCheerText2Bytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetGroupStageCheerText2Array()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGroupStageChampTextBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetGroupStageChampTextArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAdvanceStageCheerText1Bytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetAdvanceStageCheerText1Array()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAdvanceStageCheerText2Bytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetAdvanceStageCheerText2Array()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAdvanceStageChampTextBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetAdvanceStageChampTextArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShowMatchTextBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetShowMatchTextArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShowMatchChampTextBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetShowMatchChampTextArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFinalStageCheerText1Bytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetFinalStageCheerText1Array()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFinalStageCheerText2Bytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetFinalStageCheerText2Array()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFinalStageChampTextBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetFinalStageChampTextArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}
}
