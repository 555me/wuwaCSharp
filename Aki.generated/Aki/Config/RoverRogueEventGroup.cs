using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoverRogueEventGroup : IFlatbufferObject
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

	public int ChoicePoolLength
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

	public int Num
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoverRogueEventGroup GetRootAsRoverRogueEventGroup(ByteBuffer _bb)
	{
		return GetRootAsRoverRogueEventGroup(_bb, default);
	}

	public static RoverRogueEventGroup GetRootAsRoverRogueEventGroup(ByteBuffer _bb, RoverRogueEventGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoverRogueEventGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ChoicePool(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetChoicePoolBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetChoicePoolArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int[] ChoicePool()
	{
		return GetChoicePoolArray();
	}

	public IEnumerable<int> ChoicePoolIter()
	{
		int length = ChoicePoolLength;
		for (int i = 0; i < length; i++)
		{
			yield return ChoicePool(i);
		}
	}
}
