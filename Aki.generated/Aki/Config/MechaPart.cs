using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaPart : IFlatbufferObject
{
	private Table __p;

	private Dictionary<int, StringArray>? ZoneHighlightEffectsCache;

	private Dictionary<int, int>? ZoneMaterialIndexCache;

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

	public int PartTypeId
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

	public string Icon
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool DefaultFlag
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int QualityId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string QualityBg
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

	public int AddPropLength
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

	public bool SupportDyeColor
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool SupportChroma
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ConflictGroupIdsLength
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

	public int DefaultDyeColorsLength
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

	public int DefaultChroma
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

	public int DisabledDyeColorsLength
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

	public int DisabledChromasLength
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

	public int LimitModelsLength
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

	public int ModelIdsLength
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

	public int AttachmentModelIdsLength
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BuffsLength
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

	public int UiBuffsLength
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

	public string DefaultMaterial
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconMiddle
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconSmall
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TypeDescription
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

	public string BgDescription
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int RedDotDisableRule
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool ShowInBag
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string ObtainedShowDescription
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AttributesDescription
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float EntranceLineLength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EntranceLineHeight
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EntranceLineBendOffset
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EntranceCornerLineCardLine
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EntranceCornerLineSocketLine
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int ItemAccessLength
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ZoneHighlightEffectsLength
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ZoneMaterialIndexLength
	{
		get
		{
			int num = __p.__offset(78);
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

	public static MechaPart GetRootAsMechaPart(ByteBuffer _bb)
	{
		return GetRootAsMechaPart(_bb, default);
	}

	public static MechaPart GetRootAsMechaPart(ByteBuffer _bb, MechaPart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaPart __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQualityBgBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetQualityBgArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public ConfigPropValue? AddProp(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(ConfigPropValue).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int ConflictGroupIds(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConflictGroupIdsBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetConflictGroupIdsArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int DefaultDyeColors(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDefaultDyeColorsBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetDefaultDyeColorsArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int DisabledDyeColors(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDisabledDyeColorsBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetDisabledDyeColorsArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public int DisabledChromas(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDisabledChromasBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetDisabledChromasArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public int LimitModels(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLimitModelsBytes()
	{
		return __p.__vector_as_span<int>(36, 4);
	}

	public int[] GetLimitModelsArray()
	{
		return __p.__vector_as_array<int>(36) ?? Array.Empty<int>();
	}

	public int ModelIds(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetModelIdsBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetModelIdsArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public int AttachmentModelIds(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAttachmentModelIdsBytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetAttachmentModelIdsArray()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public long Buffs(int j)
	{
		int num = __p.__offset(42);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(42, 8));
	}

	public long[] GetBuffsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(42) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long UiBuffs(int j)
	{
		int num = __p.__offset(44);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetUiBuffsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(44, 8));
	}

	public long[] GetUiBuffsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(44) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetDefaultMaterialBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetDefaultMaterialArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public Span<byte> GetObtainedShowDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetObtainedShowDescriptionArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public int ItemAccess(int j)
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemAccessBytes()
	{
		return __p.__vector_as_span<int>(74, 4);
	}

	public int[] GetItemAccessArray()
	{
		return __p.__vector_as_array<int>(74) ?? Array.Empty<int>();
	}

	public DicIntStringArray? ZoneHighlightEffects(int j)
	{
		int num = __p.__offset(76);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntStringArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? ZoneMaterialIndex(int j)
	{
		int num = __p.__offset(78);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ConfigPropValue[] AddProp()
	{
		return AddPropIter().ToArray();
	}

	public IEnumerable<ConfigPropValue> AddPropIter()
	{
		int length = AddPropLength;
		for (int i = 0; i < length; i++)
		{
			ConfigPropValue? configPropValue = AddProp(i);
			if (configPropValue.HasValue)
			{
				yield return configPropValue.Value;
			}
		}
	}

	public int[] AttachmentModelIds()
	{
		return GetAttachmentModelIdsArray();
	}

	public IEnumerable<int> AttachmentModelIdsIter()
	{
		int length = AttachmentModelIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttachmentModelIds(i);
		}
	}

	public long[] Buffs()
	{
		return GetBuffsArray();
	}

	public IEnumerable<long> BuffsIter()
	{
		int length = BuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Buffs(i);
		}
	}

	public int[] ConflictGroupIds()
	{
		return GetConflictGroupIdsArray();
	}

	public IEnumerable<int> ConflictGroupIdsIter()
	{
		int length = ConflictGroupIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ConflictGroupIds(i);
		}
	}

	public int[] DefaultDyeColors()
	{
		return GetDefaultDyeColorsArray();
	}

	public IEnumerable<int> DefaultDyeColorsIter()
	{
		int length = DefaultDyeColorsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DefaultDyeColors(i);
		}
	}

	public int[] DisabledChromas()
	{
		return GetDisabledChromasArray();
	}

	public IEnumerable<int> DisabledChromasIter()
	{
		int length = DisabledChromasLength;
		for (int i = 0; i < length; i++)
		{
			yield return DisabledChromas(i);
		}
	}

	public int[] DisabledDyeColors()
	{
		return GetDisabledDyeColorsArray();
	}

	public IEnumerable<int> DisabledDyeColorsIter()
	{
		int length = DisabledDyeColorsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DisabledDyeColors(i);
		}
	}

	public int[] ItemAccess()
	{
		return GetItemAccessArray();
	}

	public IEnumerable<int> ItemAccessIter()
	{
		int length = ItemAccessLength;
		for (int i = 0; i < length; i++)
		{
			yield return ItemAccess(i);
		}
	}

	public int[] LimitModels()
	{
		return GetLimitModelsArray();
	}

	public IEnumerable<int> LimitModelsIter()
	{
		int length = LimitModelsLength;
		for (int i = 0; i < length; i++)
		{
			yield return LimitModels(i);
		}
	}

	public int[] ModelIds()
	{
		return GetModelIdsArray();
	}

	public IEnumerable<int> ModelIdsIter()
	{
		int length = ModelIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ModelIds(i);
		}
	}

	public long[] UiBuffs()
	{
		return GetUiBuffsArray();
	}

	public IEnumerable<long> UiBuffsIter()
	{
		int length = UiBuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return UiBuffs(i);
		}
	}

	public Dictionary<int, StringArray> ZoneHighlightEffects()
	{
		return ZoneHighlightEffectsIter().ToDictionary((DicIntStringArray element) => element.Key, (DicIntStringArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntStringArray> ZoneHighlightEffectsIter()
	{
		int length = ZoneHighlightEffectsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntStringArray? dicIntStringArray = ZoneHighlightEffects(i);
			if (dicIntStringArray.HasValue)
			{
				yield return dicIntStringArray.Value;
			}
		}
	}

	public Dictionary<int, int> ZoneMaterialIndex()
	{
		return ZoneMaterialIndexIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ZoneMaterialIndexIter()
	{
		int length = ZoneMaterialIndexLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ZoneMaterialIndex(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public StringArray? GetZoneHighlightEffects(int key)
	{
		EnsureZoneHighlightEffectsCacheIfNeeded();
		if (!ZoneHighlightEffectsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetZoneMaterialIndex(int key)
	{
		EnsureZoneMaterialIndexCacheIfNeeded();
		if (!ZoneMaterialIndexCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureZoneHighlightEffectsCacheIfNeeded()
	{
		if (ZoneHighlightEffectsCache == null)
		{
			ZoneHighlightEffectsCache = ZoneHighlightEffectsIter().ToDictionary((DicIntStringArray kvp) => kvp.Key, (DicIntStringArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureZoneMaterialIndexCacheIfNeeded()
	{
		if (ZoneMaterialIndexCache == null)
		{
			ZoneMaterialIndexCache = ZoneMaterialIndexIter().ToDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}
}
