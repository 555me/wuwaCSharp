using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ImmersiveMouse : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ViewName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int AutoHideTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 3000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float DeadZone
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0.1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ImmersiveMouse GetRootAsImmersiveMouse(ByteBuffer _bb)
	{
		return GetRootAsImmersiveMouse(_bb, default);
	}

	public static ImmersiveMouse GetRootAsImmersiveMouse(ByteBuffer _bb, ImmersiveMouse obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ImmersiveMouse __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetViewNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetViewNameArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}
}
