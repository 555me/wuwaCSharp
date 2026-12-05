using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ActivityTimeShow : IFlatbufferObject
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

	public int RedIntervalLength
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

	public int YellowIntervalLength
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

	public int WhiteIntervalLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ActivityTimeShow GetRootAsActivityTimeShow(ByteBuffer _bb)
	{
		return GetRootAsActivityTimeShow(_bb, default);
	}

	public static ActivityTimeShow GetRootAsActivityTimeShow(ByteBuffer _bb, ActivityTimeShow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ActivityTimeShow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RedInterval(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRedIntervalBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRedIntervalArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int YellowInterval(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetYellowIntervalBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetYellowIntervalArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int WhiteInterval(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWhiteIntervalBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetWhiteIntervalArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] RedInterval()
	{
		return GetRedIntervalArray();
	}

	public IEnumerable<int> RedIntervalIter()
	{
		int length = RedIntervalLength;
		for (int i = 0; i < length; i++)
		{
			yield return RedInterval(i);
		}
	}

	public int[] WhiteInterval()
	{
		return GetWhiteIntervalArray();
	}

	public IEnumerable<int> WhiteIntervalIter()
	{
		int length = WhiteIntervalLength;
		for (int i = 0; i < length; i++)
		{
			yield return WhiteInterval(i);
		}
	}

	public int[] YellowInterval()
	{
		return GetYellowIntervalArray();
	}

	public IEnumerable<int> YellowIntervalIter()
	{
		int length = YellowIntervalLength;
		for (int i = 0; i < length; i++)
		{
			yield return YellowInterval(i);
		}
	}
}
