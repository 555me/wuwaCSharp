using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AiPatrol : IFlatbufferObject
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

	public bool CirclePatrol
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string PathSpline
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

	public bool IsNavigation
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int StartIndex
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

	public float LimitNpcDistance
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1000f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float TurnSpeed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 180f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool Loop
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float EndDistance
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 50f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Sampling
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool ContainZ
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AiPatrol GetRootAsAiPatrol(ByteBuffer _bb)
	{
		return GetRootAsAiPatrol(_bb, default);
	}

	public static AiPatrol GetRootAsAiPatrol(ByteBuffer _bb, AiPatrol obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AiPatrol __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathSplineBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPathSplineArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}
}
