using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoSpawn : IFlatbufferObject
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

	public int MonsterIdsLength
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

	public int WaypointIdsLength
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

	public int WaypointLoopLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static KurotatoSpawn GetRootAsKurotatoSpawn(ByteBuffer _bb)
	{
		return GetRootAsKurotatoSpawn(_bb, default);
	}

	public static KurotatoSpawn GetRootAsKurotatoSpawn(ByteBuffer _bb, KurotatoSpawn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoSpawn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int MonsterIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMonsterIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetMonsterIdsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int WaypointIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWaypointIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetWaypointIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public bool WaypointLoop(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return false;
		}
		return __p.bb.Get(__p.__vector(num) + j) != 0;
	}

	public Span<bool> GetWaypointLoopBytes()
	{
		return __p.__vector_as_span<bool>(10, 1);
	}

	public bool[] GetWaypointLoopArray()
	{
		return __p.__vector_as_array<bool>(10) ?? Array.Empty<bool>();
	}

	public int[] MonsterIds()
	{
		return GetMonsterIdsArray();
	}

	public IEnumerable<int> MonsterIdsIter()
	{
		int length = MonsterIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return MonsterIds(i);
		}
	}

	public int[] WaypointIds()
	{
		return GetWaypointIdsArray();
	}

	public IEnumerable<int> WaypointIdsIter()
	{
		int length = WaypointIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return WaypointIds(i);
		}
	}

	public bool[] WaypointLoop()
	{
		return GetWaypointLoopArray();
	}

	public IEnumerable<bool> WaypointLoopIter()
	{
		int length = WaypointLoopLength;
		for (int i = 0; i < length; i++)
		{
			yield return WaypointLoop(i);
		}
	}
}
