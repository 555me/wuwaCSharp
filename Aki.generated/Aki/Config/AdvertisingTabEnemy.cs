using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AdvertisingTabEnemy : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? VisionEffectMapCache;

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

	public int Type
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

	public string ThumbnailText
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

	public string ThumbnailPic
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

	public string Title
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

	public string SubTitle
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

	public string Description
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

	public string MainPic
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

	public string EnemyDescription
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

	public string VisionDescription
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

	public int VisionFetterListLength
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

	public int VisionFetterColorListLength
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

	public int VisionFetterIconListLength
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

	public int VisionEffectMapLength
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

	public string SuitCoreSprite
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

	public string SuitCoreBgSprite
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

	public string SuitOuterBgTexture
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

	public string SuitNiagaraColor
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

	public static AdvertisingTabEnemy GetRootAsAdvertisingTabEnemy(ByteBuffer _bb)
	{
		return GetRootAsAdvertisingTabEnemy(_bb, default);
	}

	public static AdvertisingTabEnemy GetRootAsAdvertisingTabEnemy(ByteBuffer _bb, AdvertisingTabEnemy obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AdvertisingTabEnemy __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetThumbnailTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetThumbnailTextArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetThumbnailPicBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetThumbnailPicArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSubTitleBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSubTitleArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMainPicBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetMainPicArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEnemyDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetEnemyDescriptionArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVisionDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetVisionDescriptionArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public int VisionFetterList(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetVisionFetterListBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetVisionFetterListArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public string VisionFetterColorList(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string VisionFetterIconList(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntString? VisionEffectMap(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetSuitCoreSpriteBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetSuitCoreSpriteArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSuitCoreBgSpriteBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetSuitCoreBgSpriteArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSuitOuterBgTextureBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSuitOuterBgTextureArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSuitNiagaraColorBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetSuitNiagaraColorArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Dictionary<int, string> VisionEffectMap()
	{
		return VisionEffectMapIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> VisionEffectMapIter()
	{
		int length = VisionEffectMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = VisionEffectMap(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string[] VisionFetterColorList()
	{
		return VisionFetterColorListIter().ToArray();
	}

	public IEnumerable<string> VisionFetterColorListIter()
	{
		int length = VisionFetterColorListLength;
		for (int i = 0; i < length; i++)
		{
			string text = VisionFetterColorList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] VisionFetterIconList()
	{
		return VisionFetterIconListIter().ToArray();
	}

	public IEnumerable<string> VisionFetterIconListIter()
	{
		int length = VisionFetterIconListLength;
		for (int i = 0; i < length; i++)
		{
			string text = VisionFetterIconList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] VisionFetterList()
	{
		return GetVisionFetterListArray();
	}

	public IEnumerable<int> VisionFetterListIter()
	{
		int length = VisionFetterListLength;
		for (int i = 0; i < length; i++)
		{
			yield return VisionFetterList(i);
		}
	}

	public string? GetVisionEffectMap(int key)
	{
		EnsureVisionEffectMapCacheIfNeeded();
		if (!VisionEffectMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureVisionEffectMapCacheIfNeeded()
	{
		if (VisionEffectMapCache == null)
		{
			VisionEffectMapCache = VisionEffectMapIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetVisionEffectMapFrozenDict()
	{
		EnsureVisionEffectMapCacheIfNeeded();
		return VisionEffectMapCache;
	}
}
