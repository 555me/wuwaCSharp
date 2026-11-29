using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct InfrV2TreeBuild : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? FireExpRewardCache;

	private FrozenDictionary<int, int>? RequirementCache;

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

	public int MarkId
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

	public int AreaId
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

	public int DungeonId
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

	public int ConditionId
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

	public int PreQuest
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

	public int LockJumpId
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

	public int JumpId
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

	public int BuildQuest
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

	public int BuildConditionQuestId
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

	public int RequirementLength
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

	public int FireExpRewardLength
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

	public int FinishConditionLength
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

	public int QuestAccessPathLength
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

	public int ItemNumLength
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

	public string Name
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

	public string Description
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

	public string InfoPicturePath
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

	public static InfrV2TreeBuild GetRootAsInfrV2TreeBuild(ByteBuffer _bb)
	{
		return GetRootAsInfrV2TreeBuild(_bb, default);
	}

	public static InfrV2TreeBuild GetRootAsInfrV2TreeBuild(ByteBuffer _bb, InfrV2TreeBuild obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public InfrV2TreeBuild __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? Requirement(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? FireExpReward(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int FinishCondition(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFinishConditionBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetFinishConditionArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int QuestAccessPath(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQuestAccessPathBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetQuestAccessPathArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public int ItemNum(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemNumBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetItemNumArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetInfoPicturePathBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetInfoPicturePathArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public int[] FinishCondition()
	{
		return GetFinishConditionArray();
	}

	public IEnumerable<int> FinishConditionIter()
	{
		int length = FinishConditionLength;
		for (int i = 0; i < length; i++)
		{
			yield return FinishCondition(i);
		}
	}

	public Dictionary<int, int> FireExpReward()
	{
		return FireExpRewardIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> FireExpRewardIter()
	{
		int length = FireExpRewardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = FireExpReward(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] ItemNum()
	{
		return GetItemNumArray();
	}

	public IEnumerable<int> ItemNumIter()
	{
		int length = ItemNumLength;
		for (int i = 0; i < length; i++)
		{
			yield return ItemNum(i);
		}
	}

	public int[] QuestAccessPath()
	{
		return GetQuestAccessPathArray();
	}

	public IEnumerable<int> QuestAccessPathIter()
	{
		int length = QuestAccessPathLength;
		for (int i = 0; i < length; i++)
		{
			yield return QuestAccessPath(i);
		}
	}

	public Dictionary<int, int> Requirement()
	{
		return RequirementIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RequirementIter()
	{
		int length = RequirementLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Requirement(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetFireExpReward(int key)
	{
		EnsureFireExpRewardCacheIfNeeded();
		if (!FireExpRewardCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetRequirement(int key)
	{
		EnsureRequirementCacheIfNeeded();
		if (!RequirementCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureFireExpRewardCacheIfNeeded()
	{
		if (FireExpRewardCache == null)
		{
			FireExpRewardCache = FireExpRewardIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureRequirementCacheIfNeeded()
	{
		if (RequirementCache == null)
		{
			RequirementCache = RequirementIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetFireExpRewardFrozenDict()
	{
		EnsureFireExpRewardCacheIfNeeded();
		return FireExpRewardCache;
	}

	public FrozenDictionary<int, int> GetRequirementFrozenDict()
	{
		EnsureRequirementCacheIfNeeded();
		return RequirementCache;
	}
}
