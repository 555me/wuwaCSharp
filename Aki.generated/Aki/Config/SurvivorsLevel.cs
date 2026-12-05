using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SurvivorsLevel : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? InstDescCache;

	private FrozenDictionary<int, string>? TargetDescCache;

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

	public int ActivityId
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

	public int InstId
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

	public int UnlockConditionId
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

	public bool EndlessMode
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int InitRolesLength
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

	public int InitWeaponsLength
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

	public int Diff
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

	public string Icon
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Name
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int InstDescLength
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

	public int TargetDescLength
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

	public int MonsterSpawnPointsLength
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

	public int ComboCfgId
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

	public int RewardIdLength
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

	public string BoundsPath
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

	public int LevelInfoType
	{
		get
		{
			int num = __p.__offset(36);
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

	public static SurvivorsLevel GetRootAsSurvivorsLevel(ByteBuffer _bb)
	{
		return GetRootAsSurvivorsLevel(_bb, default);
	}

	public static SurvivorsLevel GetRootAsSurvivorsLevel(ByteBuffer _bb, SurvivorsLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SurvivorsLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int InitRoles(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInitRolesBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetInitRolesArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int InitWeapons(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInitWeaponsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetInitWeaponsArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public DicIntString? InstDesc(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? TargetDesc(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int MonsterSpawnPoints(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMonsterSpawnPointsBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetMonsterSpawnPointsArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int RewardId(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardIdBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetRewardIdArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public Span<byte> GetBoundsPathBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetBoundsPathArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public int[] InitRoles()
	{
		return GetInitRolesArray();
	}

	public IEnumerable<int> InitRolesIter()
	{
		int length = InitRolesLength;
		for (int i = 0; i < length; i++)
		{
			yield return InitRoles(i);
		}
	}

	public int[] InitWeapons()
	{
		return GetInitWeaponsArray();
	}

	public IEnumerable<int> InitWeaponsIter()
	{
		int length = InitWeaponsLength;
		for (int i = 0; i < length; i++)
		{
			yield return InitWeapons(i);
		}
	}

	public Dictionary<int, string> InstDesc()
	{
		return InstDescIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> InstDescIter()
	{
		int length = InstDescLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = InstDesc(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] MonsterSpawnPoints()
	{
		return GetMonsterSpawnPointsArray();
	}

	public IEnumerable<int> MonsterSpawnPointsIter()
	{
		int length = MonsterSpawnPointsLength;
		for (int i = 0; i < length; i++)
		{
			yield return MonsterSpawnPoints(i);
		}
	}

	public int[] RewardId()
	{
		return GetRewardIdArray();
	}

	public IEnumerable<int> RewardIdIter()
	{
		int length = RewardIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return RewardId(i);
		}
	}

	public Dictionary<int, string> TargetDesc()
	{
		return TargetDescIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TargetDescIter()
	{
		int length = TargetDescLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = TargetDesc(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetInstDesc(int key)
	{
		EnsureInstDescCacheIfNeeded();
		if (!InstDescCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetTargetDesc(int key)
	{
		EnsureTargetDescCacheIfNeeded();
		if (!TargetDescCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureInstDescCacheIfNeeded()
	{
		if (InstDescCache == null)
		{
			InstDescCache = InstDescIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureTargetDescCacheIfNeeded()
	{
		if (TargetDescCache == null)
		{
			TargetDescCache = TargetDescIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetInstDescFrozenDict()
	{
		EnsureInstDescCacheIfNeeded();
		return InstDescCache;
	}

	public FrozenDictionary<int, string> GetTargetDescFrozenDict()
	{
		EnsureTargetDescCacheIfNeeded();
		return TargetDescCache;
	}
}
