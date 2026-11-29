using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct NewTowerWave : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? HandBookBuffCache;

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

	public int Level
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

	public int Round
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

	public int Wave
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

	public bool IsShowInView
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

	public int RecommendId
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

	public int KillScore
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 100;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MonsterLevel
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

	public int DamegaRate
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 1000000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MonsterId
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

	public string Icon
	{
		get
		{
			int num = __p.__offset(24);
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
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Desc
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

	public string SmallIcon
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

	public int BigIconLength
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

	public int TagIdListLength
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

	public string SmallIconInModeView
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

	public string BigIconInModeView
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

	public string SmallIconHandBook
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MonsterPortrait
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ElementId
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ShowBuffIdsLength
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

	public int HandBookBuffLength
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

	public int RecommendTeamFeatureLength
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float DamegaRateShow
	{
		get
		{
			int num = __p.__offset(52);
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

	public static NewTowerWave GetRootAsNewTowerWave(ByteBuffer _bb)
	{
		return GetRootAsNewTowerWave(_bb, default);
	}

	public static NewTowerWave GetRootAsNewTowerWave(ByteBuffer _bb, NewTowerWave obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public NewTowerWave __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallIconBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetSmallIconArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public string BigIcon(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int TagIdList(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagIdListBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetTagIdListArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public Span<byte> GetSmallIconInModeViewBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSmallIconInModeViewArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBigIconInModeViewBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetBigIconInModeViewArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallIconHandBookBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetSmallIconHandBookArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMonsterPortraitBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetMonsterPortraitArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public int ShowBuffIds(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowBuffIdsBytes()
	{
		return __p.__vector_as_span<int>(46, 4);
	}

	public int[] GetShowBuffIdsArray()
	{
		return __p.__vector_as_array<int>(46) ?? Array.Empty<int>();
	}

	public DicIntIntArray? HandBookBuff(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int RecommendTeamFeature(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendTeamFeatureBytes()
	{
		return __p.__vector_as_span<int>(50, 4);
	}

	public int[] GetRecommendTeamFeatureArray()
	{
		return __p.__vector_as_array<int>(50) ?? Array.Empty<int>();
	}

	public string[] BigIcon()
	{
		return BigIconIter().ToArray();
	}

	public IEnumerable<string> BigIconIter()
	{
		int length = BigIconLength;
		for (int i = 0; i < length; i++)
		{
			string text = BigIcon(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, IntArray> HandBookBuff()
	{
		return HandBookBuffIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> HandBookBuffIter()
	{
		int length = HandBookBuffLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = HandBookBuff(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public int[] RecommendTeamFeature()
	{
		return GetRecommendTeamFeatureArray();
	}

	public IEnumerable<int> RecommendTeamFeatureIter()
	{
		int length = RecommendTeamFeatureLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendTeamFeature(i);
		}
	}

	public int[] ShowBuffIds()
	{
		return GetShowBuffIdsArray();
	}

	public IEnumerable<int> ShowBuffIdsIter()
	{
		int length = ShowBuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowBuffIds(i);
		}
	}

	public int[] TagIdList()
	{
		return GetTagIdListArray();
	}

	public IEnumerable<int> TagIdListIter()
	{
		int length = TagIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return TagIdList(i);
		}
	}

	public IntArray? GetHandBookBuff(int key)
	{
		EnsureHandBookBuffCacheIfNeeded();
		if (!HandBookBuffCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureHandBookBuffCacheIfNeeded()
	{
		if (HandBookBuffCache == null)
		{
			HandBookBuffCache = HandBookBuffIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetHandBookBuffFrozenDict()
	{
		EnsureHandBookBuffCacheIfNeeded();
		return HandBookBuffCache;
	}
}
