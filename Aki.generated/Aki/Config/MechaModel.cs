using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaModel : IFlatbufferObject
{
	private Table __p;

	private Dictionary<int, int>? DefaultPartItemCache;

	private Dictionary<int, int>? PaintUiCameraCache;

	private Dictionary<int, int>? PartUiCameraCache;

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

	public string Icon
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

	public string ModelSprite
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

	public int OnEnterVoicePoolLength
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

	public int OnDiySuccessVoicePoolLength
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

	public int BanDiyPartTypeLength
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

	public int BindToRole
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

	public int UiMeshId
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

	public string UiScenePerformanceABP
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

	public int PreviewUiCamera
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

	public int DiyUiCamera
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DiyPresetUiCamera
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

	public int DefaultPartItemLength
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

	public int PartUiCameraLength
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

	public int PaintMultiUiCamera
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

	public int PaintUiCameraLength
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

	public string LevelUpCameraViewName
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

	public int QualityId
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string IconMiddle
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

	public string IconSmall
	{
		get
		{
			int num = __p.__offset(44);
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
			int num = __p.__offset(46);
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
			int num = __p.__offset(48);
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
			int num = __p.__offset(50);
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
			int num = __p.__offset(52);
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
			int num = __p.__offset(54);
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
			int num = __p.__offset(56);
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
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ManouevreTraitName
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

	public string ManouevreTraitDescription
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

	public string ManouevreTraitIcon
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ManouevreTraitVideoPath
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int PartEntranceSlotsLength
	{
		get
		{
			int num = __p.__offset(68);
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

	public static MechaModel GetRootAsMechaModel(ByteBuffer _bb)
	{
		return GetRootAsMechaModel(_bb, default);
	}

	public static MechaModel GetRootAsMechaModel(ByteBuffer _bb, MechaModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaModel __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetModelSpriteBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetModelSpriteArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public string OnEnterVoicePool(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string OnDiySuccessVoicePool(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int BanDiyPartType(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBanDiyPartTypeBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetBanDiyPartTypeArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public Span<byte> GetUiScenePerformanceABPBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetUiScenePerformanceABPArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public DicIntInt? DefaultPartItem(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? PartUiCamera(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? PaintUiCamera(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetLevelUpCameraViewNameBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetLevelUpCameraViewNameArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetObtainedShowDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetObtainedShowDescriptionArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public int ItemAccess(int j)
	{
		int num = __p.__offset(58);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemAccessBytes()
	{
		return __p.__vector_as_span<int>(58, 4);
	}

	public int[] GetItemAccessArray()
	{
		return __p.__vector_as_array<int>(58) ?? Array.Empty<int>();
	}

	public Span<byte> GetManouevreTraitNameBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetManouevreTraitNameArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetManouevreTraitDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetManouevreTraitDescriptionArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public Span<byte> GetManouevreTraitIconBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetManouevreTraitIconArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public Span<byte> GetManouevreTraitVideoPathBytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetManouevreTraitVideoPathArray()
	{
		return __p.__vector_as_array<byte>(66) ?? Array.Empty<byte>();
	}

	public int PartEntranceSlots(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPartEntranceSlotsBytes()
	{
		return __p.__vector_as_span<int>(68, 4);
	}

	public int[] GetPartEntranceSlotsArray()
	{
		return __p.__vector_as_array<int>(68) ?? Array.Empty<int>();
	}

	public int[] BanDiyPartType()
	{
		return GetBanDiyPartTypeArray();
	}

	public IEnumerable<int> BanDiyPartTypeIter()
	{
		int length = BanDiyPartTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return BanDiyPartType(i);
		}
	}

	public Dictionary<int, int> DefaultPartItem()
	{
		return DefaultPartItemIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DefaultPartItemIter()
	{
		int length = DefaultPartItemLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DefaultPartItem(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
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

	public string[] OnDiySuccessVoicePool()
	{
		return OnDiySuccessVoicePoolIter().ToArray();
	}

	public IEnumerable<string> OnDiySuccessVoicePoolIter()
	{
		int length = OnDiySuccessVoicePoolLength;
		for (int i = 0; i < length; i++)
		{
			string text = OnDiySuccessVoicePool(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] OnEnterVoicePool()
	{
		return OnEnterVoicePoolIter().ToArray();
	}

	public IEnumerable<string> OnEnterVoicePoolIter()
	{
		int length = OnEnterVoicePoolLength;
		for (int i = 0; i < length; i++)
		{
			string text = OnEnterVoicePool(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, int> PaintUiCamera()
	{
		return PaintUiCameraIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> PaintUiCameraIter()
	{
		int length = PaintUiCameraLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = PaintUiCamera(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] PartEntranceSlots()
	{
		return GetPartEntranceSlotsArray();
	}

	public IEnumerable<int> PartEntranceSlotsIter()
	{
		int length = PartEntranceSlotsLength;
		for (int i = 0; i < length; i++)
		{
			yield return PartEntranceSlots(i);
		}
	}

	public Dictionary<int, int> PartUiCamera()
	{
		return PartUiCameraIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> PartUiCameraIter()
	{
		int length = PartUiCameraLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = PartUiCamera(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetDefaultPartItem(int key)
	{
		EnsureDefaultPartItemCacheIfNeeded();
		if (!DefaultPartItemCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetPaintUiCamera(int key)
	{
		EnsurePaintUiCameraCacheIfNeeded();
		if (!PaintUiCameraCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetPartUiCamera(int key)
	{
		EnsurePartUiCameraCacheIfNeeded();
		if (!PartUiCameraCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDefaultPartItemCacheIfNeeded()
	{
		if (DefaultPartItemCache == null)
		{
			DefaultPartItemCache = DefaultPartItemIter().ToDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePaintUiCameraCacheIfNeeded()
	{
		if (PaintUiCameraCache == null)
		{
			PaintUiCameraCache = PaintUiCameraIter().ToDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePartUiCameraCacheIfNeeded()
	{
		if (PartUiCameraCache == null)
		{
			PartUiCameraCache = PartUiCameraIter().ToDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}
}
