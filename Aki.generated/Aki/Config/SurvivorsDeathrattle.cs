using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SurvivorsDeathrattle : IFlatbufferObject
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

	public int NearbyMonsterRadius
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

	public int NearbyMonsterBuffsLength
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

	public int PolluteRadius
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

	public int SpawnMonstersLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpawnGoldenCoinsLength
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

	public int DropGold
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

	public int Effect
	{
		get
		{
			int num = __p.__offset(20);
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

	public static SurvivorsDeathrattle GetRootAsSurvivorsDeathrattle(ByteBuffer _bb)
	{
		return GetRootAsSurvivorsDeathrattle(_bb, default);
	}

	public static SurvivorsDeathrattle GetRootAsSurvivorsDeathrattle(ByteBuffer _bb, SurvivorsDeathrattle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SurvivorsDeathrattle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int NearbyMonsterBuffs(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNearbyMonsterBuffsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetNearbyMonsterBuffsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int SpawnMonsters(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpawnMonstersBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetSpawnMonstersArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int SpawnGoldenCoins(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpawnGoldenCoinsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetSpawnGoldenCoinsArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int[] NearbyMonsterBuffs()
	{
		return GetNearbyMonsterBuffsArray();
	}

	public IEnumerable<int> NearbyMonsterBuffsIter()
	{
		int length = NearbyMonsterBuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return NearbyMonsterBuffs(i);
		}
	}

	public int[] SpawnGoldenCoins()
	{
		return GetSpawnGoldenCoinsArray();
	}

	public IEnumerable<int> SpawnGoldenCoinsIter()
	{
		int length = SpawnGoldenCoinsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpawnGoldenCoins(i);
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
