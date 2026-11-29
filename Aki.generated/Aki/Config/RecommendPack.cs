using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RecommendPack : IFlatbufferObject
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

	public int FinishQuestLength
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

	public int UnfinishQuestLength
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

	public int SourceLength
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

	public int VideoLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RecommendPack GetRootAsRecommendPack(ByteBuffer _bb)
	{
		return GetRootAsRecommendPack(_bb, default);
	}

	public static RecommendPack GetRootAsRecommendPack(ByteBuffer _bb, RecommendPack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RecommendPack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int FinishQuest(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFinishQuestBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetFinishQuestArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int UnfinishQuest(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnfinishQuestBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetUnfinishQuestArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int Source(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSourceBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetSourceArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int Video(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetVideoBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetVideoArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int[] FinishQuest()
	{
		return GetFinishQuestArray();
	}

	public IEnumerable<int> FinishQuestIter()
	{
		int length = FinishQuestLength;
		for (int i = 0; i < length; i++)
		{
			yield return FinishQuest(i);
		}
	}

	public int[] Source()
	{
		return GetSourceArray();
	}

	public IEnumerable<int> SourceIter()
	{
		int length = SourceLength;
		for (int i = 0; i < length; i++)
		{
			yield return Source(i);
		}
	}

	public int[] UnfinishQuest()
	{
		return GetUnfinishQuestArray();
	}

	public IEnumerable<int> UnfinishQuestIter()
	{
		int length = UnfinishQuestLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnfinishQuest(i);
		}
	}

	public int[] Video()
	{
		return GetVideoArray();
	}

	public IEnumerable<int> VideoIter()
	{
		int length = VideoLength;
		for (int i = 0; i < length; i++)
		{
			yield return Video(i);
		}
	}
}
