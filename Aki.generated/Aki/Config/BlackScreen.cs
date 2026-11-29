using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BlackScreen : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ShowAnimName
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

	public string HideAnimName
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BlackScreen GetRootAsBlackScreen(ByteBuffer _bb)
	{
		return GetRootAsBlackScreen(_bb, default);
	}

	public static BlackScreen GetRootAsBlackScreen(ByteBuffer _bb, BlackScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BlackScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetShowAnimNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetShowAnimNameArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHideAnimNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetHideAnimNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}
}
