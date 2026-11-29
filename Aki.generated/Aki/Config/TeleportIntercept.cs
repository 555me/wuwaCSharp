using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TeleportIntercept : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InterceptId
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

	public int EntityConfigId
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

	public int Type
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

	public int OptionIndex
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

	public int CurInstConfigId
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

	public int TargetMapConfigId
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

	public int TargetPositionLength
	{
		get
		{
			int num = __p.__offset(16);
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

	public static TeleportIntercept GetRootAsTeleportIntercept(ByteBuffer _bb)
	{
		return GetRootAsTeleportIntercept(_bb, default);
	}

	public static TeleportIntercept GetRootAsTeleportIntercept(ByteBuffer _bb, TeleportIntercept obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TeleportIntercept __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int TargetPosition(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetPositionBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetTargetPositionArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int[] TargetPosition()
	{
		return GetTargetPositionArray();
	}

	public IEnumerable<int> TargetPositionIter()
	{
		int length = TargetPositionLength;
		for (int i = 0; i < length; i++)
		{
			yield return TargetPosition(i);
		}
	}
}
