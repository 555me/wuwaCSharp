using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct QuestBranchPageConfig : IFlatbufferObject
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

	public int BranchLength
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

	public int QuestNodesLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static QuestBranchPageConfig GetRootAsQuestBranchPageConfig(ByteBuffer _bb)
	{
		return GetRootAsQuestBranchPageConfig(_bb, default);
	}

	public static QuestBranchPageConfig GetRootAsQuestBranchPageConfig(ByteBuffer _bb, QuestBranchPageConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public QuestBranchPageConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Branch(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBranchBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetBranchArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public IntVector2D? QuestNodes(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IntVector2D).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] Branch()
	{
		return GetBranchArray();
	}

	public IEnumerable<int> BranchIter()
	{
		int length = BranchLength;
		for (int i = 0; i < length; i++)
		{
			yield return Branch(i);
		}
	}

	public IntVector2D[] QuestNodes()
	{
		return QuestNodesIter().ToArray();
	}

	public IEnumerable<IntVector2D> QuestNodesIter()
	{
		int length = QuestNodesLength;
		for (int i = 0; i < length; i++)
		{
			IntVector2D? intVector2D = QuestNodes(i);
			if (intVector2D.HasValue)
			{
				yield return intVector2D.Value;
			}
		}
	}
}
