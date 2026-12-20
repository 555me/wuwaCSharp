using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaHudLongPressBar : IFlatbufferObject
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

	public string StartTag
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

	public long BuffId
	{
		get
		{
			int num = __p.__offset(8);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public int Priority
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string BarText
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

	public string FinishTag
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

	public int Direction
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MechaHudLongPressBar GetRootAsMechaHudLongPressBar(ByteBuffer _bb)
	{
		return GetRootAsMechaHudLongPressBar(_bb, default);
	}

	public static MechaHudLongPressBar GetRootAsMechaHudLongPressBar(ByteBuffer _bb, MechaHudLongPressBar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaHudLongPressBar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStartTagBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStartTagArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBarTextBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetBarTextArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFinishTagBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetFinishTagArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}
}
