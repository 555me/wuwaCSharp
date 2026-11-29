using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoDeathrattle : IFlatbufferObject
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

	public int Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SpawnDropsLength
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

	public int SpawnDropProbability
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 100;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SpawnMonstersLength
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

	public int SpawnEntityRadius
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 100;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float SpawnEntityDelay
	{
		get
		{
			int num = __p.__offset(16);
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

	public static KurotatoDeathrattle GetRootAsKurotatoDeathrattle(ByteBuffer _bb)
	{
		return GetRootAsKurotatoDeathrattle(_bb, default);
	}

	public static KurotatoDeathrattle GetRootAsKurotatoDeathrattle(ByteBuffer _bb, KurotatoDeathrattle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoDeathrattle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SpawnDrops(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpawnDropsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetSpawnDropsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int SpawnMonsters(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpawnMonstersBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetSpawnMonstersArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int[] SpawnDrops()
	{
		return GetSpawnDropsArray();
	}

	public IEnumerable<int> SpawnDropsIter()
	{
		int length = SpawnDropsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpawnDrops(i);
		}
	}

	public int[] SpawnMonsters()
	{
		return GetSpawnMonstersArray();
	}

	public IEnumerable<int> SpawnMonstersIter()
	{
		int length = SpawnMonstersLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpawnMonsters(i);
		}
	}
}
