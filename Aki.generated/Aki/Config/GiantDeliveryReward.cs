using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GiantDeliveryReward : IFlatbufferObject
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

	public int ItemIdsLength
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

	public int GoalLength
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

	public int DropIdsLength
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

	public int UnlockCondition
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

	public int MaxLevelCost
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

	public int MaxLevelDropId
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

	public int MaxStableValue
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

	public int MaxDeliveryCount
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

	public int AltarMarkId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GiantDeliveryReward GetRootAsGiantDeliveryReward(ByteBuffer _bb)
	{
		return GetRootAsGiantDeliveryReward(_bb, default);
	}

	public static GiantDeliveryReward GetRootAsGiantDeliveryReward(ByteBuffer _bb, GiantDeliveryReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GiantDeliveryReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ItemIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetItemIdsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int Goal(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGoalBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetGoalArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int DropIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDropIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetDropIdsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] DropIds()
	{
		return GetDropIdsArray();
	}

	public IEnumerable<int> DropIdsIter()
	{
		int length = DropIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DropIds(i);
		}
	}

	public int[] Goal()
	{
		return GetGoalArray();
	}

	public IEnumerable<int> GoalIter()
	{
		int length = GoalLength;
		for (int i = 0; i < length; i++)
		{
			yield return Goal(i);
		}
	}

	public int[] ItemIds()
	{
		return GetItemIdsArray();
	}

	public IEnumerable<int> ItemIdsIter()
	{
		int length = ItemIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ItemIds(i);
		}
	}
}
