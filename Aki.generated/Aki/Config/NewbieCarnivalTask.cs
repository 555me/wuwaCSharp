using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct NewbieCarnivalTask : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TaskId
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

	public int TaskType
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

	public int ActivityId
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

	public string TaskName
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int JumpConditionGroupsLength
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

	public int JumpConditionGroup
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

	public int TaskReward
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

	public int JumpId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static NewbieCarnivalTask GetRootAsNewbieCarnivalTask(ByteBuffer _bb)
	{
		return GetRootAsNewbieCarnivalTask(_bb, default);
	}

	public static NewbieCarnivalTask GetRootAsNewbieCarnivalTask(ByteBuffer _bb, NewbieCarnivalTask obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public NewbieCarnivalTask __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTaskNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTaskNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int JumpConditionGroups(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetJumpConditionGroupsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetJumpConditionGroupsArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int[] JumpConditionGroups()
	{
		return GetJumpConditionGroupsArray();
	}

	public IEnumerable<int> JumpConditionGroupsIter()
	{
		int length = JumpConditionGroupsLength;
		for (int i = 0; i < length; i++)
		{
			yield return JumpConditionGroups(i);
		}
	}
}
