using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct NewTowerParam : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? CostEnergyCache;

	private FrozenDictionary<int, int>? MaxEnergyCache;

	private FrozenDictionary<int, int>? SpecialUpRoleIdsCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CycleId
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

	public int SeasonId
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

	public int ActivityId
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

	public int TimerId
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

	public int ShowTimerId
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

	public int RoleCount
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DefaultMaxEnergy
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 10;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxEnergyLength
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

	public int DefaultCostEnergy
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 10;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CostEnergyLength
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

	public int EnhanceRoleIdsLength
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

	public int SpecialUpRoleIdsLength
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

	public int BurnableRoleIdsLength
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

	public int SpecialBuffTimes
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string CycleName
	{
		get
		{
			int num = __p.__offset(32);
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

	public static NewTowerParam GetRootAsNewTowerParam(ByteBuffer _bb)
	{
		return GetRootAsNewTowerParam(_bb, default);
	}

	public static NewTowerParam GetRootAsNewTowerParam(ByteBuffer _bb, NewTowerParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public NewTowerParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? MaxEnergy(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? CostEnergy(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int EnhanceRoleIds(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEnhanceRoleIdsBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetEnhanceRoleIdsArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public DicIntInt? SpecialUpRoleIds(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int BurnableRoleIds(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBurnableRoleIdsBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetBurnableRoleIdsArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public Span<byte> GetCycleNameBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetCycleNameArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public int[] BurnableRoleIds()
	{
		return GetBurnableRoleIdsArray();
	}

	public IEnumerable<int> BurnableRoleIdsIter()
	{
		int length = BurnableRoleIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BurnableRoleIds(i);
		}
	}

	public Dictionary<int, int> CostEnergy()
	{
		return CostEnergyIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> CostEnergyIter()
	{
		int length = CostEnergyLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = CostEnergy(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] EnhanceRoleIds()
	{
		return GetEnhanceRoleIdsArray();
	}

	public IEnumerable<int> EnhanceRoleIdsIter()
	{
		int length = EnhanceRoleIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return EnhanceRoleIds(i);
		}
	}

	public Dictionary<int, int> MaxEnergy()
	{
		return MaxEnergyIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> MaxEnergyIter()
	{
		int length = MaxEnergyLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = MaxEnergy(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> SpecialUpRoleIds()
	{
		return SpecialUpRoleIdsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SpecialUpRoleIdsIter()
	{
		int length = SpecialUpRoleIdsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SpecialUpRoleIds(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetCostEnergy(int key)
	{
		EnsureCostEnergyCacheIfNeeded();
		if (!CostEnergyCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetMaxEnergy(int key)
	{
		EnsureMaxEnergyCacheIfNeeded();
		if (!MaxEnergyCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetSpecialUpRoleIds(int key)
	{
		EnsureSpecialUpRoleIdsCacheIfNeeded();
		if (!SpecialUpRoleIdsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureCostEnergyCacheIfNeeded()
	{
		if (CostEnergyCache == null)
		{
			CostEnergyCache = CostEnergyIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureMaxEnergyCacheIfNeeded()
	{
		if (MaxEnergyCache == null)
		{
			MaxEnergyCache = MaxEnergyIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureSpecialUpRoleIdsCacheIfNeeded()
	{
		if (SpecialUpRoleIdsCache == null)
		{
			SpecialUpRoleIdsCache = SpecialUpRoleIdsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetCostEnergyFrozenDict()
	{
		EnsureCostEnergyCacheIfNeeded();
		return CostEnergyCache;
	}

	public FrozenDictionary<int, int> GetMaxEnergyFrozenDict()
	{
		EnsureMaxEnergyCacheIfNeeded();
		return MaxEnergyCache;
	}

	public FrozenDictionary<int, int> GetSpecialUpRoleIdsFrozenDict()
	{
		EnsureSpecialUpRoleIdsCacheIfNeeded();
		return SpecialUpRoleIdsCache;
	}
}
