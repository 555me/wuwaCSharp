using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MapRoadWays : IFlatbufferObject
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

	public int MapId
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

	public int ShowDungeonListLength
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

	public int RoadBuildId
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

	public int UiPositionLength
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

	public float UiScale
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string ResourcePath
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int FogIdArrayLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MapRoadWays GetRootAsMapRoadWays(ByteBuffer _bb)
	{
		return GetRootAsMapRoadWays(_bb, default);
	}

	public static MapRoadWays GetRootAsMapRoadWays(ByteBuffer _bb, MapRoadWays obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MapRoadWays __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ShowDungeonList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowDungeonListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetShowDungeonListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public float UiPosition(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetUiPositionBytes()
	{
		return __p.__vector_as_span<float>(12, 4);
	}

	public float[] GetUiPositionArray()
	{
		return __p.__vector_as_array<float>(12) ?? Array.Empty<float>();
	}

	public Span<byte> GetResourcePathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetResourcePathArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int FogIdArray(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFogIdArrayBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetFogIdArrayArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int[] FogIdArray()
	{
		return GetFogIdArrayArray();
	}

	public IEnumerable<int> FogIdArrayIter()
	{
		int length = FogIdArrayLength;
		for (int i = 0; i < length; i++)
		{
			yield return FogIdArray(i);
		}
	}

	public int[] ShowDungeonList()
	{
		return GetShowDungeonListArray();
	}

	public IEnumerable<int> ShowDungeonListIter()
	{
		int length = ShowDungeonListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowDungeonList(i);
		}
	}

	public float[] UiPosition()
	{
		return GetUiPositionArray();
	}

	public IEnumerable<float> UiPositionIter()
	{
		int length = UiPositionLength;
		for (int i = 0; i < length; i++)
		{
			yield return UiPosition(i);
		}
	}
}
