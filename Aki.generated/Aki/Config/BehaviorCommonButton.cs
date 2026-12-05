using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BehaviorCommonButton : IFlatbufferObject
{
	private Table __p;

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

	public int ButtonType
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

	public int ActionType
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

	public int SkillId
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

	public int SkillIdTagMapLength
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

	public int SkillIconsLength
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

	public int SkillIconTagsLength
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

	public int DisableTagsLength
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

	public int DisableSkillIdTagsLength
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

	public int VisibleTagsLength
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

	public int HiddenTagsLength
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

	public int DynamicEffectTagMapLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BehaviorCommonButton GetRootAsBehaviorCommonButton(ByteBuffer _bb)
	{
		return GetRootAsBehaviorCommonButton(_bb, default);
	}

	public static BehaviorCommonButton GetRootAsBehaviorCommonButton(ByteBuffer _bb, BehaviorCommonButton obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BehaviorCommonButton __assign(int _i, ByteBuffer _bb)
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

	public DicIntInt? SkillIdTagMap(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string SkillIcons(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int SkillIconTags(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillIconTagsBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetSkillIconTagsArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int DisableTags(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDisableTagsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetDisableTagsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public DicIntIntArray? DisableSkillIdTags(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int VisibleTags(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetVisibleTagsBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetVisibleTagsArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int HiddenTags(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHiddenTagsBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetHiddenTagsArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public DicIntInt? DynamicEffectTagMap(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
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

	public int[] HiddenTags()
	{
		return GetHiddenTagsArray();
	}

	public IEnumerable<int> HiddenTagsIter()
	{
		int length = HiddenTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return HiddenTags(i);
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

	public string[] SkillIcons()
	{
		return SkillIconsIter().ToArray();
	}

	public IEnumerable<string> SkillIconsIter()
	{
		int length = SkillIconsLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillIcons(i);
			if (text != null)
			{
				yield return text;
			}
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

	public int[] VisibleTags()
	{
		return GetVisibleTagsArray();
	}

	public IEnumerable<int> VisibleTagsIter()
	{
		int length = VisibleTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return VisibleTags(i);
		}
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
