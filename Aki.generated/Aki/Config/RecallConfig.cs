using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RecallConfig : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? DungeonIdMapCache;

	private FrozenDictionary<int, int>? RecallLevelsCache;

	private FrozenDictionary<int, int>? RecallQuestsCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RecallId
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

	public int NeedFinishQuestIdsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int QuestIdsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecallQuestsLength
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

	public int ExitGuideQuestId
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

	public int DungeonEntranceId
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

	public int DungeonIdsLength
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

	public int DungeonIdMapLength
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

	public int LevelPlayIdsLength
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

	public int RecallLevelsLength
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

	public int EntryTagsLength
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

	public int FunctionIdsLength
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

	public string QuestName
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

	public string ChapterName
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

	public string SmallChapterName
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

	public string AreaTexture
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

	public int FunctionViewTextureLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LoadingId
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int VideoDownLoadVersion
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

	public int BlockListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RecallConfig GetRootAsRecallConfig(ByteBuffer _bb)
	{
		return GetRootAsRecallConfig(_bb, default);
	}

	public static RecallConfig GetRootAsRecallConfig(ByteBuffer _bb, RecallConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RecallConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int NeedFinishQuestIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNeedFinishQuestIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetNeedFinishQuestIdsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int QuestIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQuestIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetQuestIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public DicIntInt? RecallQuests(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int DungeonIds(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDungeonIdsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetDungeonIdsArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public DicIntInt? DungeonIdMap(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int LevelPlayIds(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelPlayIdsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetLevelPlayIdsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public DicIntInt? RecallLevels(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string EntryTags(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int FunctionIds(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFunctionIdsBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetFunctionIdsArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public Span<byte> GetQuestNameBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetQuestNameArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetChapterNameBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetChapterNameArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallChapterNameBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetSmallChapterNameArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAreaTextureBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetAreaTextureArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public string FunctionViewTexture(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int BlockList(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBlockListBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetBlockListArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public int[] BlockList()
	{
		return GetBlockListArray();
	}

	public IEnumerable<int> BlockListIter()
	{
		int length = BlockListLength;
		for (int i = 0; i < length; i++)
		{
			yield return BlockList(i);
		}
	}

	public Dictionary<int, int> DungeonIdMap()
	{
		return DungeonIdMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DungeonIdMapIter()
	{
		int length = DungeonIdMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DungeonIdMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] DungeonIds()
	{
		return GetDungeonIdsArray();
	}

	public IEnumerable<int> DungeonIdsIter()
	{
		int length = DungeonIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DungeonIds(i);
		}
	}

	public string[] EntryTags()
	{
		return EntryTagsIter().ToArray();
	}

	public IEnumerable<string> EntryTagsIter()
	{
		int length = EntryTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = EntryTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] FunctionIds()
	{
		return GetFunctionIdsArray();
	}

	public IEnumerable<int> FunctionIdsIter()
	{
		int length = FunctionIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return FunctionIds(i);
		}
	}

	public string[] FunctionViewTexture()
	{
		return FunctionViewTextureIter().ToArray();
	}

	public IEnumerable<string> FunctionViewTextureIter()
	{
		int length = FunctionViewTextureLength;
		for (int i = 0; i < length; i++)
		{
			string text = FunctionViewTexture(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] LevelPlayIds()
	{
		return GetLevelPlayIdsArray();
	}

	public IEnumerable<int> LevelPlayIdsIter()
	{
		int length = LevelPlayIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return LevelPlayIds(i);
		}
	}

	public int[] NeedFinishQuestIds()
	{
		return GetNeedFinishQuestIdsArray();
	}

	public IEnumerable<int> NeedFinishQuestIdsIter()
	{
		int length = NeedFinishQuestIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return NeedFinishQuestIds(i);
		}
	}

	public int[] QuestIds()
	{
		return GetQuestIdsArray();
	}

	public IEnumerable<int> QuestIdsIter()
	{
		int length = QuestIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return QuestIds(i);
		}
	}

	public Dictionary<int, int> RecallLevels()
	{
		return RecallLevelsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RecallLevelsIter()
	{
		int length = RecallLevelsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RecallLevels(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> RecallQuests()
	{
		return RecallQuestsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RecallQuestsIter()
	{
		int length = RecallQuestsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RecallQuests(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetDungeonIdMap(int key)
	{
		EnsureDungeonIdMapCacheIfNeeded();
		if (!DungeonIdMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetRecallLevels(int key)
	{
		EnsureRecallLevelsCacheIfNeeded();
		if (!RecallLevelsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetRecallQuests(int key)
	{
		EnsureRecallQuestsCacheIfNeeded();
		if (!RecallQuestsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDungeonIdMapCacheIfNeeded()
	{
		if (DungeonIdMapCache == null)
		{
			DungeonIdMapCache = DungeonIdMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureRecallLevelsCacheIfNeeded()
	{
		if (RecallLevelsCache == null)
		{
			RecallLevelsCache = RecallLevelsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureRecallQuestsCacheIfNeeded()
	{
		if (RecallQuestsCache == null)
		{
			RecallQuestsCache = RecallQuestsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetDungeonIdMapFrozenDict()
	{
		EnsureDungeonIdMapCacheIfNeeded();
		return DungeonIdMapCache;
	}

	public FrozenDictionary<int, int> GetRecallLevelsFrozenDict()
	{
		EnsureRecallLevelsCacheIfNeeded();
		return RecallLevelsCache;
	}

	public FrozenDictionary<int, int> GetRecallQuestsFrozenDict()
	{
		EnsureRecallQuestsCacheIfNeeded();
		return RecallQuestsCache;
	}
}
