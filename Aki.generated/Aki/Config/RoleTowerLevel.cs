using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleTowerLevel : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? InitTokenDictCache;

	private FrozenDictionary<int, int>? MaxEnergyCache;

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

	public int GroupId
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

	public int MainRoleId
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

	public int FloorGroupId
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

	public int InstId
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

	public int PerLevelsLength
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

	public int SortId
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

	public int TrialMainRoleId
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

	public int AssistRoleIdsLength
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

	public int TrialAssistRoleIdsLength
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

	public int OpenTime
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

	public int DefaultMaxEnergy
	{
		get
		{
			int num = __p.__offset(26);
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
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InitTokenDictLength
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

	public int InitTime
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

	public string RoleTowerLevelIcon
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string VideoName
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

	public string VideoPath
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

	public int HelpId
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RoleTowerRankRewardItemId
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string RoleTowerRankRewardItemDes
	{
		get
		{
			int num = __p.__offset(44);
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

	public static RoleTowerLevel GetRootAsRoleTowerLevel(ByteBuffer _bb)
	{
		return GetRootAsRoleTowerLevel(_bb, default);
	}

	public static RoleTowerLevel GetRootAsRoleTowerLevel(ByteBuffer _bb, RoleTowerLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleTowerLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PerLevels(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPerLevelsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetPerLevelsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int AssistRoleIds(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAssistRoleIdsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetAssistRoleIdsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int TrialAssistRoleIds(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTrialAssistRoleIdsBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetTrialAssistRoleIdsArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public DicIntInt? MaxEnergy(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? InitTokenDict(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetRoleTowerLevelIconBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetRoleTowerLevelIconArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVideoNameBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetVideoNameArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVideoPathBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetVideoPathArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleTowerRankRewardItemDesBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetRoleTowerRankRewardItemDesArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public int[] AssistRoleIds()
	{
		return GetAssistRoleIdsArray();
	}

	public IEnumerable<int> AssistRoleIdsIter()
	{
		int length = AssistRoleIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return AssistRoleIds(i);
		}
	}

	public Dictionary<int, int> InitTokenDict()
	{
		return InitTokenDictIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> InitTokenDictIter()
	{
		int length = InitTokenDictLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = InitTokenDict(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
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

	public int[] PerLevels()
	{
		return GetPerLevelsArray();
	}

	public IEnumerable<int> PerLevelsIter()
	{
		int length = PerLevelsLength;
		for (int i = 0; i < length; i++)
		{
			yield return PerLevels(i);
		}
	}

	public int[] TrialAssistRoleIds()
	{
		return GetTrialAssistRoleIdsArray();
	}

	public IEnumerable<int> TrialAssistRoleIdsIter()
	{
		int length = TrialAssistRoleIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TrialAssistRoleIds(i);
		}
	}

	public int? GetInitTokenDict(int key)
	{
		EnsureInitTokenDictCacheIfNeeded();
		if (!InitTokenDictCache.TryGetValue(key, out var value))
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

	private void EnsureInitTokenDictCacheIfNeeded()
	{
		if (InitTokenDictCache == null)
		{
			InitTokenDictCache = InitTokenDictIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureMaxEnergyCacheIfNeeded()
	{
		if (MaxEnergyCache == null)
		{
			MaxEnergyCache = MaxEnergyIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetInitTokenDictFrozenDict()
	{
		EnsureInitTokenDictCacheIfNeeded();
		return InitTokenDictCache;
	}

	public FrozenDictionary<int, int> GetMaxEnergyFrozenDict()
	{
		EnsureMaxEnergyCacheIfNeeded();
		return MaxEnergyCache;
	}
}
