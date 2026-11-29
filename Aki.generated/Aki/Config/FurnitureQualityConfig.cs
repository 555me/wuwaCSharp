using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FurnitureQualityConfig : IFlatbufferObject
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

	public string TipBgColor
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

	public string TipLineColor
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

	public string ScrollItemColor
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FurnitureQualityConfig GetRootAsFurnitureQualityConfig(ByteBuffer _bb)
	{
		return GetRootAsFurnitureQualityConfig(_bb, default);
	}

	public static FurnitureQualityConfig GetRootAsFurnitureQualityConfig(ByteBuffer _bb, FurnitureQualityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FurnitureQualityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTipBgColorBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTipBgColorArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTipLineColorBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTipLineColorArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetScrollItemColorBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetScrollItemColorArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}
}
