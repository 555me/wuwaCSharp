using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct WanderingTrailsBGroup : IFlatbufferObject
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

	public int ZoneId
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

	public int QuestTreeNodeIdsLength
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

	public int QuestType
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

	public int FinishType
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

	public int AreaId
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

	public int SortId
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

	public int ShowItemsLength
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

	public string SeriesName
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string QuestImage
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int EstimateTime
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string FinishText
	{
		get
		{
			int num = __p.__offset(26);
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

	public static WanderingTrailsBGroup GetRootAsWanderingTrailsBGroup(ByteBuffer _bb)
	{
		return GetRootAsWanderingTrailsBGroup(_bb, default);
	}

	public static WanderingTrailsBGroup GetRootAsWanderingTrailsBGroup(ByteBuffer _bb, WanderingTrailsBGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public WanderingTrailsBGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int QuestTreeNodeIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQuestTreeNodeIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetQuestTreeNodeIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int ShowItems(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowItemsBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetShowItemsArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public Span<byte> GetSeriesNameBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetSeriesNameArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQuestImageBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetQuestImageArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFinishTextBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetFinishTextArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public int[] QuestTreeNodeIds()
	{
		return GetQuestTreeNodeIdsArray();
	}

	public IEnumerable<int> QuestTreeNodeIdsIter()
	{
		int length = QuestTreeNodeIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return QuestTreeNodeIds(i);
		}
	}

	public int[] ShowItems()
	{
		return GetShowItemsArray();
	}

	public IEnumerable<int> ShowItemsIter()
	{
		int length = ShowItemsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowItems(i);
		}
	}
}
