using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleDevPhantomJumpGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PhantomId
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

	public int PhantomJumpIdLength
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

	public int PriorityLevel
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleDevPhantomJumpGroup GetRootAsRoleDevPhantomJumpGroup(ByteBuffer _bb)
	{
		return GetRootAsRoleDevPhantomJumpGroup(_bb, default);
	}

	public static RoleDevPhantomJumpGroup GetRootAsRoleDevPhantomJumpGroup(ByteBuffer _bb, RoleDevPhantomJumpGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleDevPhantomJumpGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PhantomJumpId(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPhantomJumpIdBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPhantomJumpIdArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int[] PhantomJumpId()
	{
		return GetPhantomJumpIdArray();
	}

	public IEnumerable<int> PhantomJumpIdIter()
	{
		int length = PhantomJumpIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return PhantomJumpId(i);
		}
	}
}
