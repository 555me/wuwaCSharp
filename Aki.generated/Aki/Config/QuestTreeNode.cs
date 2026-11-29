using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct QuestTreeNode : IFlatbufferObject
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

	public int ChapterId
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

	public int QuestArrayLength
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

	public int CompleteQuestIDLength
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

	public string Name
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

	public string QuestChapterName
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int QuestType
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

	public int NodeType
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

	public int MainQuestNode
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

	public int PreNodeLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NextNode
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

	public bool IsChapterEnding
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int IncludeNodesLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int UnlockConditionsLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ChapterName
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int AccessPath
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string AccessDesc
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool ShowQuestReward
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SortOrder
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Summary
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ImageSmall
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ImageSmallFemale
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ImageLarge
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ImageLargeFemale
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int RecallId
	{
		get
		{
			int num = __p.__offset(52);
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

	public static QuestTreeNode GetRootAsQuestTreeNode(ByteBuffer _bb)
	{
		return GetRootAsQuestTreeNode(_bb, default);
	}

	public static QuestTreeNode GetRootAsQuestTreeNode(ByteBuffer _bb, QuestTreeNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public QuestTreeNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int QuestArray(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQuestArrayBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetQuestArrayArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int CompleteQuestID(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCompleteQuestIDBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetCompleteQuestIDArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQuestChapterNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetQuestChapterNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int PreNode(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreNodeBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetPreNodeArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int IncludeNodes(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIncludeNodesBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetIncludeNodesArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int UnlockConditions(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnlockConditionsBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetUnlockConditionsArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public Span<byte> GetChapterNameBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetChapterNameArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAccessDescBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetAccessDescArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSummaryBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetSummaryArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetImageSmallBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetImageSmallArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetImageSmallFemaleBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetImageSmallFemaleArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetImageLargeBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetImageLargeArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetImageLargeFemaleBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetImageLargeFemaleArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public int[] CompleteQuestID()
	{
		return GetCompleteQuestIDArray();
	}

	public IEnumerable<int> CompleteQuestIDIter()
	{
		int length = CompleteQuestIDLength;
		for (int i = 0; i < length; i++)
		{
			yield return CompleteQuestID(i);
		}
	}

	public int[] IncludeNodes()
	{
		return GetIncludeNodesArray();
	}

	public IEnumerable<int> IncludeNodesIter()
	{
		int length = IncludeNodesLength;
		for (int i = 0; i < length; i++)
		{
			yield return IncludeNodes(i);
		}
	}

	public int[] PreNode()
	{
		return GetPreNodeArray();
	}

	public IEnumerable<int> PreNodeIter()
	{
		int length = PreNodeLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreNode(i);
		}
	}

	public int[] QuestArray()
	{
		return GetQuestArrayArray();
	}

	public IEnumerable<int> QuestArrayIter()
	{
		int length = QuestArrayLength;
		for (int i = 0; i < length; i++)
		{
			yield return QuestArray(i);
		}
	}

	public int[] UnlockConditions()
	{
		return GetUnlockConditionsArray();
	}

	public IEnumerable<int> UnlockConditionsIter()
	{
		int length = UnlockConditionsLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnlockConditions(i);
		}
	}
}
