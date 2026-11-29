using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct NewPlayerSupportActivityV2 : IFlatbufferObject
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

	public int ContinueDays
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LivenessContinueDays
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

	public int LivenessBonusItemIdLength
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

	public int LivenessTimes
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

	public int PayGiftsLength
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

	public int PayGiftsContinueDays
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

	public int GachaIdsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GachaContinueDays
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WeekCardContinueDays
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WeekCardIdsLength
	{
		get
		{
			int num = __p.__offset(24);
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

	public static NewPlayerSupportActivityV2 GetRootAsNewPlayerSupportActivityV2(ByteBuffer _bb)
	{
		return GetRootAsNewPlayerSupportActivityV2(_bb, default);
	}

	public static NewPlayerSupportActivityV2 GetRootAsNewPlayerSupportActivityV2(ByteBuffer _bb, NewPlayerSupportActivityV2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public NewPlayerSupportActivityV2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LivenessBonusItemId(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLivenessBonusItemIdBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetLivenessBonusItemIdArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int PayGifts(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPayGiftsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetPayGiftsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int GachaIds(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGachaIdsBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetGachaIdsArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int WeekCardIds(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWeekCardIdsBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetWeekCardIdsArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int[] GachaIds()
	{
		return GetGachaIdsArray();
	}

	public IEnumerable<int> GachaIdsIter()
	{
		int length = GachaIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return GachaIds(i);
		}
	}

	public int[] LivenessBonusItemId()
	{
		return GetLivenessBonusItemIdArray();
	}

	public IEnumerable<int> LivenessBonusItemIdIter()
	{
		int length = LivenessBonusItemIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return LivenessBonusItemId(i);
		}
	}

	public int[] PayGifts()
	{
		return GetPayGiftsArray();
	}

	public IEnumerable<int> PayGiftsIter()
	{
		int length = PayGiftsLength;
		for (int i = 0; i < length; i++)
		{
			yield return PayGifts(i);
		}
	}

	public int[] WeekCardIds()
	{
		return GetWeekCardIdsArray();
	}

	public IEnumerable<int> WeekCardIdsIter()
	{
		int length = WeekCardIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return WeekCardIds(i);
		}
	}
}
