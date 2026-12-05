using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct EncircleMapItem : IFlatbufferObject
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

	public EncircleHexType Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EncircleHexType.Plain;
			}
			return (EncircleHexType)__p.bb.GetSbyte(num + __p.bb_pos);
		}
	}

	public string Memo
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

	public string ResourcePath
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

	public string SpinePath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static EncircleMapItem GetRootAsEncircleMapItem(ByteBuffer _bb)
	{
		return GetRootAsEncircleMapItem(_bb, default);
	}

	public static EncircleMapItem GetRootAsEncircleMapItem(ByteBuffer _bb, EncircleMapItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public EncircleMapItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMemoBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMemoArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetResourcePathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetResourcePathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpinePathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSpinePathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}
}
