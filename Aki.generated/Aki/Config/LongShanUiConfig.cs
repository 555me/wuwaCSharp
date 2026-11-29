using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LongShanUiConfig : IFlatbufferObject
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

	public string SubViewId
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

	public string MainViewId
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

	public string RewardViewId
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

	public string OpenTipId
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

	public static LongShanUiConfig GetRootAsLongShanUiConfig(ByteBuffer _bb)
	{
		return GetRootAsLongShanUiConfig(_bb, default);
	}

	public static LongShanUiConfig GetRootAsLongShanUiConfig(ByteBuffer _bb, LongShanUiConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LongShanUiConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSubViewIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSubViewIdArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMainViewIdBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMainViewIdArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRewardViewIdBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetRewardViewIdArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOpenTipIdBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetOpenTipIdArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}
}
