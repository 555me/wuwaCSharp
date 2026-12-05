using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ExchangeReward : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? CostCache;

	private FrozenDictionary<int, IntIntMap>? PreviewRewardCache;

	private FrozenDictionary<int, int>? RewardIdCache;

	private FrozenDictionary<int, int>? RewardIdCalabashCache;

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

	public int SharedId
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

	public int MaxCount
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

	public int CostLength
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

	public int RewardIdLength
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

	public int RewardIdCalabashLength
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

	public int PreviewRewardLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ExchangeReward GetRootAsExchangeReward(ByteBuffer _bb)
	{
		return GetRootAsExchangeReward(_bb, default);
	}

	public static ExchangeReward GetRootAsExchangeReward(ByteBuffer _bb, ExchangeReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ExchangeReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? Cost(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? RewardId(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? RewardIdCalabash(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntIntMap? PreviewReward(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntIntMap).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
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

	public Dictionary<int, IntIntMap> PreviewReward()
	{
		return PreviewRewardIter().ToDictionary((DicIntIntIntMap element) => element.Key, (DicIntIntIntMap element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntIntMap> PreviewRewardIter()
	{
		int length = PreviewRewardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntIntMap? dicIntIntIntMap = PreviewReward(i);
			if (dicIntIntIntMap.HasValue)
			{
				yield return dicIntIntIntMap.Value;
			}
		}
	}

	public Dictionary<int, int> RewardId()
	{
		return RewardIdIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RewardIdIter()
	{
		int length = RewardIdLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RewardId(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> RewardIdCalabash()
	{
		return RewardIdCalabashIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RewardIdCalabashIter()
	{
		int length = RewardIdCalabashLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RewardIdCalabash(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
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

	public IntIntMap? GetPreviewReward(int key)
	{
		EnsurePreviewRewardCacheIfNeeded();
		if (!PreviewRewardCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetRewardId(int key)
	{
		EnsureRewardIdCacheIfNeeded();
		if (!RewardIdCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetRewardIdCalabash(int key)
	{
		EnsureRewardIdCalabashCacheIfNeeded();
		if (!RewardIdCalabashCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureCostCacheIfNeeded()
	{
		if (CostCache == null)
		{
			CostCache = CostIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePreviewRewardCacheIfNeeded()
	{
		if (PreviewRewardCache == null)
		{
			PreviewRewardCache = PreviewRewardIter().ToFrozenDictionary((DicIntIntIntMap kvp) => kvp.Key, (DicIntIntIntMap kvp) => kvp.Value.Value);
		}
	}

	private void EnsureRewardIdCacheIfNeeded()
	{
		if (RewardIdCache == null)
		{
			RewardIdCache = RewardIdIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureRewardIdCalabashCacheIfNeeded()
	{
		if (RewardIdCalabashCache == null)
		{
			RewardIdCalabashCache = RewardIdCalabashIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetCostFrozenDict()
	{
		EnsureCostCacheIfNeeded();
		return CostCache;
	}

	public FrozenDictionary<int, IntIntMap> GetPreviewRewardFrozenDict()
	{
		EnsurePreviewRewardCacheIfNeeded();
		return PreviewRewardCache;
	}

	public FrozenDictionary<int, int> GetRewardIdFrozenDict()
	{
		EnsureRewardIdCacheIfNeeded();
		return RewardIdCache;
	}

	public FrozenDictionary<int, int> GetRewardIdCalabashFrozenDict()
	{
		EnsureRewardIdCalabashCacheIfNeeded();
		return RewardIdCalabashCache;
	}
}
