using Google.FlatBuffers;

namespace Aki.Config;

public struct AiAlert : IFlatbufferObject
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

	public float BaseIncrease
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 500f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DecreaseByDist
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0.25f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxDist
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return -1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ForwardAngle
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 45f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BackwardRate
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0.25f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BaseDecrease
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 25f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int AlertnessType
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

	public int ShowDist
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 3000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AiAlert GetRootAsAiAlert(ByteBuffer _bb)
	{
		return GetRootAsAiAlert(_bb, default);
	}

	public static AiAlert GetRootAsAiAlert(ByteBuffer _bb, AiAlert obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AiAlert __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
