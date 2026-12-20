using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaScoreConfig : IFlatbufferObject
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

	public int GroupId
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

	public int ScoreEventType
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

	public int FrameEventType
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

	public int FrameEventId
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

	public string TagName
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

	public int TagScoreType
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

	public int TriggerInterval
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ScoreValue
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UiStyleType
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string WwiseEventName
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MechaScoreConfig GetRootAsMechaScoreConfig(ByteBuffer _bb)
	{
		return GetRootAsMechaScoreConfig(_bb, default);
	}

	public static MechaScoreConfig GetRootAsMechaScoreConfig(ByteBuffer _bb, MechaScoreConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaScoreConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTagNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTagNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetWwiseEventNameBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetWwiseEventNameArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}
}
