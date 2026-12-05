using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TowerConfig : IFlatbufferObject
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

	public int Season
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

	public int Difficulty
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

	public int AreaNum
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

	public int Floor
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

	public int InstanceId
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

	public string AreaName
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

	public int Cost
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

	public int RecommendElementLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ShowMonstersLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ShowMonstersAndLevelLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ShowBuffsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RoleBuffLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MonsterBuffLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TargetLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TargetConfigLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string BgPath
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ItemBgPath
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TowerConfig GetRootAsTowerConfig(ByteBuffer _bb)
	{
		return GetRootAsTowerConfig(_bb, default);
	}

	public static TowerConfig GetRootAsTowerConfig(ByteBuffer _bb, TowerConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TowerConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAreaNameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetAreaNameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int RecommendElement(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendElementBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetRecommendElementArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int ShowMonsters(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowMonstersBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetShowMonstersArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public IntPair? ShowMonstersAndLevel(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(IntPair).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public long ShowBuffs(int j)
	{
		int num = __p.__offset(26);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetShowBuffsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(26, 8));
	}

	public long[] GetShowBuffsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(26) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long RoleBuff(int j)
	{
		int num = __p.__offset(28);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetRoleBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(28, 8));
	}

	public long[] GetRoleBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(28) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long MonsterBuff(int j)
	{
		int num = __p.__offset(30);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetMonsterBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(30, 8));
	}

	public long[] GetMonsterBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(30) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public int Target(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetTargetArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public int TargetConfig(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetConfigBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetTargetConfigArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public Span<byte> GetBgPathBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetBgPathArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetItemBgPathBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetItemBgPathArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public long[] MonsterBuff()
	{
		return GetMonsterBuffArray();
	}

	public IEnumerable<long> MonsterBuffIter()
	{
		int length = MonsterBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return MonsterBuff(i);
		}
	}

	public int[] RecommendElement()
	{
		return GetRecommendElementArray();
	}

	public IEnumerable<int> RecommendElementIter()
	{
		int length = RecommendElementLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendElement(i);
		}
	}

	public long[] RoleBuff()
	{
		return GetRoleBuffArray();
	}

	public IEnumerable<long> RoleBuffIter()
	{
		int length = RoleBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleBuff(i);
		}
	}

	public long[] ShowBuffs()
	{
		return GetShowBuffsArray();
	}

	public IEnumerable<long> ShowBuffsIter()
	{
		int length = ShowBuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowBuffs(i);
		}
	}

	public int[] ShowMonsters()
	{
		return GetShowMonstersArray();
	}

	public IEnumerable<int> ShowMonstersIter()
	{
		int length = ShowMonstersLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowMonsters(i);
		}
	}

	public IntPair[] ShowMonstersAndLevel()
	{
		return ShowMonstersAndLevelIter().ToArray();
	}

	public IEnumerable<IntPair> ShowMonstersAndLevelIter()
	{
		int length = ShowMonstersAndLevelLength;
		for (int i = 0; i < length; i++)
		{
			IntPair? intPair = ShowMonstersAndLevel(i);
			if (intPair.HasValue)
			{
				yield return intPair.Value;
			}
		}
	}

	public int[] Target()
	{
		return GetTargetArray();
	}

	public IEnumerable<int> TargetIter()
	{
		int length = TargetLength;
		for (int i = 0; i < length; i++)
		{
			yield return Target(i);
		}
	}

	public int[] TargetConfig()
	{
		return GetTargetConfigArray();
	}

	public IEnumerable<int> TargetConfigIter()
	{
		int length = TargetConfigLength;
		for (int i = 0; i < length; i++)
		{
			yield return TargetConfig(i);
		}
	}
}
