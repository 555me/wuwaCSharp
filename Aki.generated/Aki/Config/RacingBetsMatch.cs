using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RacingBetsMatch : IFlatbufferObject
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

	public int SeasonId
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

	public string Name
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

	public int GroupMatchListLength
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

	public int AdvancedDangoIdSourceGroupMatchListLength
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

	public int AdvancedDangoIdTargetGroupMatchListLength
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

	public int FarewellMatchId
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

	public static RacingBetsMatch GetRootAsRacingBetsMatch(ByteBuffer _bb)
	{
		return GetRootAsRacingBetsMatch(_bb, default);
	}

	public static RacingBetsMatch GetRootAsRacingBetsMatch(ByteBuffer _bb, RacingBetsMatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RacingBetsMatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public int GroupMatchList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGroupMatchListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetGroupMatchListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int AdvancedDangoIdSourceGroupMatchList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAdvancedDangoIdSourceGroupMatchListBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetAdvancedDangoIdSourceGroupMatchListArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int AdvancedDangoIdTargetGroupMatchList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAdvancedDangoIdTargetGroupMatchListBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetAdvancedDangoIdTargetGroupMatchListArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int[] AdvancedDangoIdSourceGroupMatchList()
	{
		return GetAdvancedDangoIdSourceGroupMatchListArray();
	}

	public IEnumerable<int> AdvancedDangoIdSourceGroupMatchListIter()
	{
		int length = AdvancedDangoIdSourceGroupMatchListLength;
		for (int i = 0; i < length; i++)
		{
			yield return AdvancedDangoIdSourceGroupMatchList(i);
		}
	}

	public int[] AdvancedDangoIdTargetGroupMatchList()
	{
		return GetAdvancedDangoIdTargetGroupMatchListArray();
	}

	public IEnumerable<int> AdvancedDangoIdTargetGroupMatchListIter()
	{
		int length = AdvancedDangoIdTargetGroupMatchListLength;
		for (int i = 0; i < length; i++)
		{
			yield return AdvancedDangoIdTargetGroupMatchList(i);
		}
	}

	public int[] GroupMatchList()
	{
		return GetGroupMatchListArray();
	}

	public IEnumerable<int> GroupMatchListIter()
	{
		int length = GroupMatchListLength;
		for (int i = 0; i < length; i++)
		{
			yield return GroupMatchList(i);
		}
	}
}
