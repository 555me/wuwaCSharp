using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorLvl : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? WorldLv2AttackCache;

	private FrozenDictionary<int, int>? WorldLv2MotorShieldCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Level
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

	public int Exp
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

	public int RewardId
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

	public int WorldLv2AttackLength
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

	public int Speed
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

	public int NitrogenSpeedValue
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

	public int NitrogenValue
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

	public int NitrogenRecoverRate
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

	public float NitrogenRecoverCoolDown
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int NitrogenConsumeRate
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MotorInitialShieldRate
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WorldLv2MotorShieldLength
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

	public int MotorShieldRecoverRate
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float MotorShieldCoolDown
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int SoaringEnergy
	{
		get
		{
			int num = __p.__offset(32);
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

	public static MotorLvl GetRootAsMotorLvl(ByteBuffer _bb)
	{
		return GetRootAsMotorLvl(_bb, default);
	}

	public static MotorLvl GetRootAsMotorLvl(ByteBuffer _bb, MotorLvl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorLvl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? WorldLv2Attack(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? WorldLv2MotorShield(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> WorldLv2Attack()
	{
		return WorldLv2AttackIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> WorldLv2AttackIter()
	{
		int length = WorldLv2AttackLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = WorldLv2Attack(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> WorldLv2MotorShield()
	{
		return WorldLv2MotorShieldIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> WorldLv2MotorShieldIter()
	{
		int length = WorldLv2MotorShieldLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = WorldLv2MotorShield(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetWorldLv2Attack(int key)
	{
		EnsureWorldLv2AttackCacheIfNeeded();
		if (!WorldLv2AttackCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetWorldLv2MotorShield(int key)
	{
		EnsureWorldLv2MotorShieldCacheIfNeeded();
		if (!WorldLv2MotorShieldCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureWorldLv2AttackCacheIfNeeded()
	{
		if (WorldLv2AttackCache == null)
		{
			WorldLv2AttackCache = WorldLv2AttackIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureWorldLv2MotorShieldCacheIfNeeded()
	{
		if (WorldLv2MotorShieldCache == null)
		{
			WorldLv2MotorShieldCache = WorldLv2MotorShieldIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetWorldLv2AttackFrozenDict()
	{
		EnsureWorldLv2AttackCacheIfNeeded();
		return WorldLv2AttackCache;
	}

	public FrozenDictionary<int, int> GetWorldLv2MotorShieldFrozenDict()
	{
		EnsureWorldLv2MotorShieldCacheIfNeeded();
		return WorldLv2MotorShieldCache;
	}
}
