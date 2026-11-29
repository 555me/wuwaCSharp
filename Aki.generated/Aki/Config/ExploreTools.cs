using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ExploreTools : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? AuthorizationCache;

	private FrozenDictionary<int, int>? CostCache;

	private FrozenDictionary<int, int>? SortCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PhantomSkillId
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

	public string Name
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SkillType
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

	public int RouletteTypeLength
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

	public bool CanEquip
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool AssemblyEquipButton
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CanAssemblyShow
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int UseType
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

	public bool InputLogReport
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string CurrentSkillInfo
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

	public int HelpId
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

	public string Icon
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BackGround
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BattleViewIcon
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SortId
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

	public int SortLength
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

	public bool AutoFill
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowUnlock
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SkillGroupId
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

	public int AccessPathLength
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsUseInPhantomTeam
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CostLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AuthorizationLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SummonConfigId
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string VideoPath
	{
		get
		{
			int num = __p.__offset(52);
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

	public static ExploreTools GetRootAsExploreTools(ByteBuffer _bb)
	{
		return GetRootAsExploreTools(_bb, default);
	}

	public static ExploreTools GetRootAsExploreTools(ByteBuffer _bb, ExploreTools obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ExploreTools __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public int RouletteType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRouletteTypeBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRouletteTypeArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetCurrentSkillInfoBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetCurrentSkillInfoArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBackGroundBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetBackGroundArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBattleViewIconBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetBattleViewIconArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public DicIntInt? Sort(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int AccessPath(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAccessPathBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetAccessPathArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public DicIntInt? Cost(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? Authorization(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetVideoPathBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetVideoPathArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public int[] AccessPath()
	{
		return GetAccessPathArray();
	}

	public IEnumerable<int> AccessPathIter()
	{
		int length = AccessPathLength;
		for (int i = 0; i < length; i++)
		{
			yield return AccessPath(i);
		}
	}

	public Dictionary<int, int> Authorization()
	{
		return AuthorizationIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> AuthorizationIter()
	{
		int length = AuthorizationLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Authorization(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> Cost()
	{
		return CostIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> CostIter()
	{
		int length = CostLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Cost(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] RouletteType()
	{
		return GetRouletteTypeArray();
	}

	public IEnumerable<int> RouletteTypeIter()
	{
		int length = RouletteTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return RouletteType(i);
		}
	}

	public Dictionary<int, int> Sort()
	{
		return SortIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SortIter()
	{
		int length = SortLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Sort(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetAuthorization(int key)
	{
		EnsureAuthorizationCacheIfNeeded();
		if (!AuthorizationCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetCost(int key)
	{
		EnsureCostCacheIfNeeded();
		if (!CostCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetSort(int key)
	{
		EnsureSortCacheIfNeeded();
		if (!SortCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureAuthorizationCacheIfNeeded()
	{
		if (AuthorizationCache == null)
		{
			AuthorizationCache = AuthorizationIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureCostCacheIfNeeded()
	{
		if (CostCache == null)
		{
			CostCache = CostIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureSortCacheIfNeeded()
	{
		if (SortCache == null)
		{
			SortCache = SortIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetAuthorizationFrozenDict()
	{
		EnsureAuthorizationCacheIfNeeded();
		return AuthorizationCache;
	}

	public FrozenDictionary<int, int> GetCostFrozenDict()
	{
		EnsureCostCacheIfNeeded();
		return CostCache;
	}

	public FrozenDictionary<int, int> GetSortFrozenDict()
	{
		EnsureSortCacheIfNeeded();
		return SortCache;
	}
}
