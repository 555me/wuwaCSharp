using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Ornament : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? UiCameraBlendCache;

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

	public int QualityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RoleSkinIdsLength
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

	public bool DefaultOrnament
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int OrGroupId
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

	public string Name
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ObtainedShowDescription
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

	public string AttributesDescription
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

	public string ShopPreviewSubTitle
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

	public string TypeDescription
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

	public int ItemAccessLength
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

	public int SortIndex
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RedDotDisableRule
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

	public bool ShowInBag
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Icon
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

	public string IconMiddle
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

	public string IconSmall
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

	public string PreviewTextureInBuyView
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

	public int ModelIdLength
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

	public int UiCameraLength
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

	public int UiCameraBlendLength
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

	public bool AllowUiCameraRotate
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string UiCameraConfig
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

	public string UiCameraOffsetConfig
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

	public int HideUiCameraLength
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool AllowHideUiCameraRotate
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string HideUiCameraConfig
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HideUiCameraOffsetConfig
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

	public int OrnamentBuffLength
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OrnamentUiBuffLength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool HideInUi
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int UiRoleState
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsNewTag
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowUseButton
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string PreviewTextureInPayShop
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PopPreviewTexture
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TitleName
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SubDecName
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int UiModelEquipTagsLength
	{
		get
		{
			int num = __p.__offset(82);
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

	public static Ornament GetRootAsOrnament(ByteBuffer _bb)
	{
		return GetRootAsOrnament(_bb, default);
	}

	public static Ornament GetRootAsOrnament(ByteBuffer _bb, Ornament obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Ornament __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RoleSkinIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRoleSkinIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetRoleSkinIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetObtainedShowDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetObtainedShowDescriptionArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShopPreviewSubTitleBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetShopPreviewSubTitleArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public int ItemAccess(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemAccessBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetItemAccessArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPreviewTextureInBuyViewBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetPreviewTextureInBuyViewArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public int ModelId(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetModelIdBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetModelIdArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public string UiCamera(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntString? UiCameraBlend(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetUiCameraConfigBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetUiCameraConfigArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUiCameraOffsetConfigBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetUiCameraOffsetConfigArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public string HideUiCamera(int j)
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetHideUiCameraConfigBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetHideUiCameraConfigArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHideUiCameraOffsetConfigBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetHideUiCameraOffsetConfigArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public long OrnamentBuff(int j)
	{
		int num = __p.__offset(62);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetOrnamentBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(62, 8));
	}

	public long[] GetOrnamentBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(62) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long OrnamentUiBuff(int j)
	{
		int num = __p.__offset(64);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetOrnamentUiBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(64, 8));
	}

	public long[] GetOrnamentUiBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(64) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetPreviewTextureInPayShopBytes()
	{
		return __p.__vector_as_span<byte>(74, 1);
	}

	public byte[] GetPreviewTextureInPayShopArray()
	{
		return __p.__vector_as_array<byte>(74) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPopPreviewTextureBytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetPopPreviewTextureArray()
	{
		return __p.__vector_as_array<byte>(76) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleNameBytes()
	{
		return __p.__vector_as_span<byte>(78, 1);
	}

	public byte[] GetTitleNameArray()
	{
		return __p.__vector_as_array<byte>(78) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSubDecNameBytes()
	{
		return __p.__vector_as_span<byte>(80, 1);
	}

	public byte[] GetSubDecNameArray()
	{
		return __p.__vector_as_array<byte>(80) ?? Array.Empty<byte>();
	}

	public string UiModelEquipTags(int j)
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] HideUiCamera()
	{
		return HideUiCameraIter().ToArray();
	}

	public IEnumerable<string> HideUiCameraIter()
	{
		int length = HideUiCameraLength;
		for (int i = 0; i < length; i++)
		{
			string text = HideUiCamera(i);
			if (text != null)
			{
				yield return text;
			}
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

	public int[] ModelId()
	{
		return GetModelIdArray();
	}

	public IEnumerable<int> ModelIdIter()
	{
		int length = ModelIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return ModelId(i);
		}
	}

	public long[] OrnamentBuff()
	{
		return GetOrnamentBuffArray();
	}

	public IEnumerable<long> OrnamentBuffIter()
	{
		int length = OrnamentBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return OrnamentBuff(i);
		}
	}

	public long[] OrnamentUiBuff()
	{
		return GetOrnamentUiBuffArray();
	}

	public IEnumerable<long> OrnamentUiBuffIter()
	{
		int length = OrnamentUiBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return OrnamentUiBuff(i);
		}
	}

	public int[] RoleSkinIds()
	{
		return GetRoleSkinIdsArray();
	}

	public IEnumerable<int> RoleSkinIdsIter()
	{
		int length = RoleSkinIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleSkinIds(i);
		}
	}

	public string[] UiCamera()
	{
		return UiCameraIter().ToArray();
	}

	public IEnumerable<string> UiCameraIter()
	{
		int length = UiCameraLength;
		for (int i = 0; i < length; i++)
		{
			string text = UiCamera(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, string> UiCameraBlend()
	{
		return UiCameraBlendIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> UiCameraBlendIter()
	{
		int length = UiCameraBlendLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = UiCameraBlend(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string[] UiModelEquipTags()
	{
		return UiModelEquipTagsIter().ToArray();
	}

	public IEnumerable<string> UiModelEquipTagsIter()
	{
		int length = UiModelEquipTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = UiModelEquipTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string? GetUiCameraBlend(int key)
	{
		EnsureUiCameraBlendCacheIfNeeded();
		if (!UiCameraBlendCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureUiCameraBlendCacheIfNeeded()
	{
		if (UiCameraBlendCache == null)
		{
			UiCameraBlendCache = UiCameraBlendIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetUiCameraBlendFrozenDict()
	{
		EnsureUiCameraBlendCacheIfNeeded();
		return UiCameraBlendCache;
	}
}
