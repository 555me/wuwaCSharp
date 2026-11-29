using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FunctionOpenViewLimit : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FunctionOpenViewLimit GetRootAsFunctionOpenViewLimit(ByteBuffer _bb)
	{
		return GetRootAsFunctionOpenViewLimit(_bb, default);
	}

	public static FunctionOpenViewLimit GetRootAsFunctionOpenViewLimit(ByteBuffer _bb, FunctionOpenViewLimit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FunctionOpenViewLimit __assign(int _i, ByteBuffer _bb)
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
