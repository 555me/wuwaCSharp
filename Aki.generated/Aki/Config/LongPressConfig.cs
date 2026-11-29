using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LongPressConfig : IFlatbufferObject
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

	public int PressTimeLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TriggerTimeLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AudioIntervalLimit
	{
		get
		{
			int num = __p.__offset(10);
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

	public static LongPressConfig GetRootAsLongPressConfig(ByteBuffer _bb)
	{
		return GetRootAsLongPressConfig(_bb, default);
	}

	public static LongPressConfig GetRootAsLongPressConfig(ByteBuffer _bb, LongPressConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LongPressConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PressTime(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPressTimeBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPressTimeArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int TriggerTime(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTriggerTimeBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetTriggerTimeArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int[] PressTime()
	{
		return GetPressTimeArray();
	}

	public IEnumerable<int> PressTimeIter()
	{
		int length = PressTimeLength;
		for (int i = 0; i < length; i++)
		{
			yield return PressTime(i);
		}
	}

	public int[] TriggerTime()
	{
		return GetTriggerTimeArray();
	}

	public IEnumerable<int> TriggerTimeIter()
	{
		int length = TriggerTimeLength;
		for (int i = 0; i < length; i++)
		{
			yield return TriggerTime(i);
		}
	}
}
