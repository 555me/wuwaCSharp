using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AiSenseGroup : IFlatbufferObject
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

	public FloatRange? LoseDelay
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AiSenseIdsLength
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

	public float ShareDis
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AiSenseGroup GetRootAsAiSenseGroup(ByteBuffer _bb)
	{
		return GetRootAsAiSenseGroup(_bb, default);
	}

	public static AiSenseGroup GetRootAsAiSenseGroup(ByteBuffer _bb, AiSenseGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AiSenseGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int AiSenseIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAiSenseIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetAiSenseIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int[] AiSenseIds()
	{
		return GetAiSenseIdsArray();
	}

	public IEnumerable<int> AiSenseIdsIter()
	{
		int length = AiSenseIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return AiSenseIds(i);
		}
	}
}
