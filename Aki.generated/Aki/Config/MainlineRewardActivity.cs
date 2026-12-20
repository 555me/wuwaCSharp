using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MainlineRewardActivity : IFlatbufferObject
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

	public int RewardListLength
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

	public int MainLineQuestIdsLength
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

	public int DirectTrainActivityId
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

	public string TextIdOnCompleted
	{
		get
		{
			int num = __p.__offset(12);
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

	public static MainlineRewardActivity GetRootAsMainlineRewardActivity(ByteBuffer _bb)
	{
		return GetRootAsMainlineRewardActivity(_bb, default);
	}

	public static MainlineRewardActivity GetRootAsMainlineRewardActivity(ByteBuffer _bb, MainlineRewardActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MainlineRewardActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RewardList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRewardListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int MainLineQuestIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMainLineQuestIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetMainLineQuestIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetTextIdOnCompletedBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTextIdOnCompletedArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public int[] MainLineQuestIds()
	{
		return GetMainLineQuestIdsArray();
	}

	public IEnumerable<int> MainLineQuestIdsIter()
	{
		int length = MainLineQuestIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return MainLineQuestIds(i);
		}
	}

	public int[] RewardList()
	{
		return GetRewardListArray();
	}

	public IEnumerable<int> RewardListIter()
	{
		int length = RewardListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RewardList(i);
		}
	}
}
