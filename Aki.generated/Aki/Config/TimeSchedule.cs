using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TimeSchedule : IFlatbufferObject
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

	public string TimeScheduleTag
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

	public string StartTime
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

	public int PositionLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RotationLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BehaviorTree
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string CommonBtOverride
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SplineEntityUid
	{
		get
		{
			int num = __p.__offset(18);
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

	public static TimeSchedule GetRootAsTimeSchedule(ByteBuffer _bb)
	{
		return GetRootAsTimeSchedule(_bb, default);
	}

	public static TimeSchedule GetRootAsTimeSchedule(ByteBuffer _bb, TimeSchedule obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TimeSchedule __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTimeScheduleTagBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTimeScheduleTagArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetStartTimeBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetStartTimeArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public float Position(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetPositionBytes()
	{
		return __p.__vector_as_span<float>(10, 4);
	}

	public float[] GetPositionArray()
	{
		return __p.__vector_as_array<float>(10) ?? Array.Empty<float>();
	}

	public float Rotation(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRotationBytes()
	{
		return __p.__vector_as_span<float>(12, 4);
	}

	public float[] GetRotationArray()
	{
		return __p.__vector_as_array<float>(12) ?? Array.Empty<float>();
	}

	public Span<byte> GetCommonBtOverrideBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetCommonBtOverrideArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSplineEntityUidBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetSplineEntityUidArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public float[] Position()
	{
		return GetPositionArray();
	}

	public IEnumerable<float> PositionIter()
	{
		int length = PositionLength;
		for (int i = 0; i < length; i++)
		{
			yield return Position(i);
		}
	}

	public float[] Rotation()
	{
		return GetRotationArray();
	}

	public IEnumerable<float> RotationIter()
	{
		int length = RotationLength;
		for (int i = 0; i < length; i++)
		{
			yield return Rotation(i);
		}
	}
}
