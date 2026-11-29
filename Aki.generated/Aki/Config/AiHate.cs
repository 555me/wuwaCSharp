using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AiHate : IFlatbufferObject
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

	public float BaseHatred
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DecreaseRate
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0.8f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DecreaseTimeLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 5000f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DecreaseTimeCd
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 10000f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IncreaseRateWhenDecreasing
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MinClearTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 1000f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public FloatRange? DisengageDistanceRange
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? DisengageTimeRange
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? DisengageHeightRange
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? DisengageHeightRangeMax
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? DisengageBornDistance
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float MaxMoveFromBorn
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return -1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string ExcludeTag
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SwornHatredTag
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SyncFrom
	{
		get
		{
			int num = __p.__offset(34);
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

	public static AiHate GetRootAsAiHate(ByteBuffer _bb)
	{
		return GetRootAsAiHate(_bb, default);
	}

	public static AiHate GetRootAsAiHate(ByteBuffer _bb, AiHate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AiHate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetExcludeTagBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetExcludeTagArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSwornHatredTagBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetSwornHatredTagArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}
}
