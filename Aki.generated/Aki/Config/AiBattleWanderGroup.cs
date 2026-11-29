using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AiBattleWanderGroup : IFlatbufferObject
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

	public int DistanceRangeLength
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

	public int NearActionRatesLength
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

	public int MiddleActionRatesLength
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

	public int FarActionRatesLength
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

	public int TurnSpeedsLength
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

	public float RunTurnSpeed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 360f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public FloatRange? WanderTime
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

	public FloatRange? SumWanderTime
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

	public bool OnlyForward
	{
		get
		{
			int num = __p.__offset(22);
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

	public static AiBattleWanderGroup GetRootAsAiBattleWanderGroup(ByteBuffer _bb)
	{
		return GetRootAsAiBattleWanderGroup(_bb, default);
	}

	public static AiBattleWanderGroup GetRootAsAiBattleWanderGroup(ByteBuffer _bb, AiBattleWanderGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AiBattleWanderGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float DistanceRange(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetDistanceRangeBytes()
	{
		return __p.__vector_as_span<float>(6, 4);
	}

	public float[] GetDistanceRangeArray()
	{
		return __p.__vector_as_array<float>(6) ?? Array.Empty<float>();
	}

	public float NearActionRates(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetNearActionRatesBytes()
	{
		return __p.__vector_as_span<float>(8, 4);
	}

	public float[] GetNearActionRatesArray()
	{
		return __p.__vector_as_array<float>(8) ?? Array.Empty<float>();
	}

	public float MiddleActionRates(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetMiddleActionRatesBytes()
	{
		return __p.__vector_as_span<float>(10, 4);
	}

	public float[] GetMiddleActionRatesArray()
	{
		return __p.__vector_as_array<float>(10) ?? Array.Empty<float>();
	}

	public float FarActionRates(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetFarActionRatesBytes()
	{
		return __p.__vector_as_span<float>(12, 4);
	}

	public float[] GetFarActionRatesArray()
	{
		return __p.__vector_as_array<float>(12) ?? Array.Empty<float>();
	}

	public float TurnSpeeds(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetTurnSpeedsBytes()
	{
		return __p.__vector_as_span<float>(14, 4);
	}

	public float[] GetTurnSpeedsArray()
	{
		return __p.__vector_as_array<float>(14) ?? Array.Empty<float>();
	}

	public float[] DistanceRange()
	{
		return GetDistanceRangeArray();
	}

	public IEnumerable<float> DistanceRangeIter()
	{
		int length = DistanceRangeLength;
		for (int i = 0; i < length; i++)
		{
			yield return DistanceRange(i);
		}
	}

	public float[] FarActionRates()
	{
		return GetFarActionRatesArray();
	}

	public IEnumerable<float> FarActionRatesIter()
	{
		int length = FarActionRatesLength;
		for (int i = 0; i < length; i++)
		{
			yield return FarActionRates(i);
		}
	}

	public float[] MiddleActionRates()
	{
		return GetMiddleActionRatesArray();
	}

	public IEnumerable<float> MiddleActionRatesIter()
	{
		int length = MiddleActionRatesLength;
		for (int i = 0; i < length; i++)
		{
			yield return MiddleActionRates(i);
		}
	}

	public float[] NearActionRates()
	{
		return GetNearActionRatesArray();
	}

	public IEnumerable<float> NearActionRatesIter()
	{
		int length = NearActionRatesLength;
		for (int i = 0; i < length; i++)
		{
			yield return NearActionRates(i);
		}
	}

	public float[] TurnSpeeds()
	{
		return GetTurnSpeedsArray();
	}

	public IEnumerable<float> TurnSpeedsIter()
	{
		int length = TurnSpeedsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TurnSpeeds(i);
		}
	}
}
