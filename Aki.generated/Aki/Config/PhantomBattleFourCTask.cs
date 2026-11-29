using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomBattleFourCTask : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CardId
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

	public string CoreDesc
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TaskDesc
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

	public int ConditionListLength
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

	public int TaskDescConditionId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomBattleFourCTask GetRootAsPhantomBattleFourCTask(ByteBuffer _bb)
	{
		return GetRootAsPhantomBattleFourCTask(_bb, default);
	}

	public static PhantomBattleFourCTask GetRootAsPhantomBattleFourCTask(ByteBuffer _bb, PhantomBattleFourCTask obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomBattleFourCTask __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCoreDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCoreDescArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTaskDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTaskDescArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public int ConditionList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConditionListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetConditionListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] ConditionList()
	{
		return GetConditionListArray();
	}

	public IEnumerable<int> ConditionListIter()
	{
		int length = ConditionListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ConditionList(i);
		}
	}
}
