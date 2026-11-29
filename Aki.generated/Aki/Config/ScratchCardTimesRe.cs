using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ScratchCardTimesRe : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TaskId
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

	public string TaskName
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

	public int TaskType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string TaskTypeName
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

	public int TaskReward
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

	public int TaskParamsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RefreshTimesLimit
	{
		get
		{
			int num = __p.__offset(16);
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

	public static ScratchCardTimesRe GetRootAsScratchCardTimesRe(ByteBuffer _bb)
	{
		return GetRootAsScratchCardTimesRe(_bb, default);
	}

	public static ScratchCardTimesRe GetRootAsScratchCardTimesRe(ByteBuffer _bb, ScratchCardTimesRe obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ScratchCardTimesRe __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTaskNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTaskNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTaskTypeNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTaskTypeNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int TaskParams(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTaskParamsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetTaskParamsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int[] TaskParams()
	{
		return GetTaskParamsArray();
	}

	public IEnumerable<int> TaskParamsIter()
	{
		int length = TaskParamsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TaskParams(i);
		}
	}
}
