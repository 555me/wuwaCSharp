using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SkillFollowerButton : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? AttributeIdTagMapCache;

	private FrozenDictionary<int, IntArray>? DisableSkillIdTagsCache;

	private FrozenDictionary<int, int>? DynamicEffectTagMapCache;

	private FrozenDictionary<int, int>? SkillIdTagMapCache;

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

	public int PbDataId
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

	public string Name
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ButtonType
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

	public int ActionType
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

	public int SkillId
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

	public int SkillIdTagMapLength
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

	public string SkillIcon
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SkillIconTagsLength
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

	public int DisableTagsLength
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

	public int DisableSkillIdTagsLength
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

	public bool IsVisible
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int NotOccupyTagsLength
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

	public int ElementId
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AttributeId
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

	public int MaxAttributeId
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AttributeIdTagMapLength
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

	public int AttributeEnableTagsLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsLongPressControlCamera
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int LongPressTime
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

	public int DynamicEffectTagMapLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CustomHandleId
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CustomHandleIdsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SkillFollowerButton GetRootAsSkillFollowerButton(ByteBuffer _bb)
	{
		return GetRootAsSkillFollowerButton(_bb, default);
	}

	public static SkillFollowerButton GetRootAsSkillFollowerButton(ByteBuffer _bb, SkillFollowerButton obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SkillFollowerButton __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public DicIntInt? SkillIdTagMap(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetSkillIconBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetSkillIconArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int SkillIconTags(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillIconTagsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetSkillIconTagsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int DisableTags(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDisableTagsBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetDisableTagsArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public DicIntIntArray? DisableSkillIdTags(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int NotOccupyTags(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNotOccupyTagsBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetNotOccupyTagsArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public DicIntIntArray? AttributeIdTagMap(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int AttributeEnableTags(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAttributeEnableTagsBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetAttributeEnableTagsArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public DicIntInt? DynamicEffectTagMap(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int CustomHandleIds(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCustomHandleIdsBytes()
	{
		return __p.__vector_as_span<int>(48, 4);
	}

	public int[] GetCustomHandleIdsArray()
	{
		return __p.__vector_as_array<int>(48) ?? Array.Empty<int>();
	}

	public int[] AttributeEnableTags()
	{
		return GetAttributeEnableTagsArray();
	}

	public IEnumerable<int> AttributeEnableTagsIter()
	{
		int length = AttributeEnableTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttributeEnableTags(i);
		}
	}

	public Dictionary<int, IntArray> AttributeIdTagMap()
	{
		return AttributeIdTagMapIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> AttributeIdTagMapIter()
	{
		int length = AttributeIdTagMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = AttributeIdTagMap(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public int[] CustomHandleIds()
	{
		return GetCustomHandleIdsArray();
	}

	public IEnumerable<int> CustomHandleIdsIter()
	{
		int length = CustomHandleIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return CustomHandleIds(i);
		}
	}

	public Dictionary<int, IntArray> DisableSkillIdTags()
	{
		return DisableSkillIdTagsIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> DisableSkillIdTagsIter()
	{
		int length = DisableSkillIdTagsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = DisableSkillIdTags(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public int[] DisableTags()
	{
		return GetDisableTagsArray();
	}

	public IEnumerable<int> DisableTagsIter()
	{
		int length = DisableTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DisableTags(i);
		}
	}

	public Dictionary<int, int> DynamicEffectTagMap()
	{
		return DynamicEffectTagMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DynamicEffectTagMapIter()
	{
		int length = DynamicEffectTagMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DynamicEffectTagMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] NotOccupyTags()
	{
		return GetNotOccupyTagsArray();
	}

	public IEnumerable<int> NotOccupyTagsIter()
	{
		int length = NotOccupyTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return NotOccupyTags(i);
		}
	}

	public int[] SkillIconTags()
	{
		return GetSkillIconTagsArray();
	}

	public IEnumerable<int> SkillIconTagsIter()
	{
		int length = SkillIconTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillIconTags(i);
		}
	}

	public Dictionary<int, int> SkillIdTagMap()
	{
		return SkillIdTagMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SkillIdTagMapIter()
	{
		int length = SkillIdTagMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SkillIdTagMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public IntArray? GetAttributeIdTagMap(int key)
	{
		EnsureAttributeIdTagMapCacheIfNeeded();
		if (!AttributeIdTagMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public IntArray? GetDisableSkillIdTags(int key)
	{
		EnsureDisableSkillIdTagsCacheIfNeeded();
		if (!DisableSkillIdTagsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetDynamicEffectTagMap(int key)
	{
		EnsureDynamicEffectTagMapCacheIfNeeded();
		if (!DynamicEffectTagMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetSkillIdTagMap(int key)
	{
		EnsureSkillIdTagMapCacheIfNeeded();
		if (!SkillIdTagMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureAttributeIdTagMapCacheIfNeeded()
	{
		if (AttributeIdTagMapCache == null)
		{
			AttributeIdTagMapCache = AttributeIdTagMapIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureDisableSkillIdTagsCacheIfNeeded()
	{
		if (DisableSkillIdTagsCache == null)
		{
			DisableSkillIdTagsCache = DisableSkillIdTagsIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureDynamicEffectTagMapCacheIfNeeded()
	{
		if (DynamicEffectTagMapCache == null)
		{
			DynamicEffectTagMapCache = DynamicEffectTagMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureSkillIdTagMapCacheIfNeeded()
	{
		if (SkillIdTagMapCache == null)
		{
			SkillIdTagMapCache = SkillIdTagMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetAttributeIdTagMapFrozenDict()
	{
		EnsureAttributeIdTagMapCacheIfNeeded();
		return AttributeIdTagMapCache;
	}

	public FrozenDictionary<int, IntArray> GetDisableSkillIdTagsFrozenDict()
	{
		EnsureDisableSkillIdTagsCacheIfNeeded();
		return DisableSkillIdTagsCache;
	}

	public FrozenDictionary<int, int> GetDynamicEffectTagMapFrozenDict()
	{
		EnsureDynamicEffectTagMapCacheIfNeeded();
		return DynamicEffectTagMapCache;
	}

	public FrozenDictionary<int, int> GetSkillIdTagMapFrozenDict()
	{
		EnsureSkillIdTagMapCacheIfNeeded();
		return SkillIdTagMapCache;
	}
}
