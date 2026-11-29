using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DrinksParam : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? WaterHighProcessMapCache;

	private FrozenDictionary<int, int>? WaterMaskCenterOffsetMapCache;

	private FrozenDictionary<int, int>? WaterMaskWidthMapCache;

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

	public int MainColorPaletteLength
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

	public int WaterHighProcessMapLength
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

	public int WaterMaskCenterOffsetMapLength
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

	public int WaterMaskWidthMapLength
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

	public int WaterLineColorLength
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

	public int WaterColorHighLength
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

	public int WaterColorMiddleLength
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

	public int WaterColorDownLength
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

	public int UpColorAddLength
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

	public int UpLightColorLength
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

	public int ColorMidHighProcess
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 1100000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ColorMidHighWidth
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 1000000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ColorDownMidProcess
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 1100000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ColorDownMidWidth
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 1000000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UpLightMaskProcess
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return -150000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WaterRoughness
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 500000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WaterMetallic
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

	public int FresnelColorAddLength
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

	public int FresnelRangeWater
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 2200000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RefractIntensity
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 1000000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BubbleIntensity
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

	public int BubbleSpeed
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return -150000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DrinksParam GetRootAsDrinksParam(ByteBuffer _bb)
	{
		return GetRootAsDrinksParam(_bb, default);
	}

	public static DrinksParam GetRootAsDrinksParam(ByteBuffer _bb, DrinksParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DrinksParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int MainColorPalette(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMainColorPaletteBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetMainColorPaletteArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public DicIntInt? WaterHighProcessMap(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? WaterMaskCenterOffsetMap(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? WaterMaskWidthMap(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int WaterLineColor(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWaterLineColorBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetWaterLineColorArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int WaterColorHigh(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWaterColorHighBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetWaterColorHighArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int WaterColorMiddle(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWaterColorMiddleBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetWaterColorMiddleArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int WaterColorDown(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWaterColorDownBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetWaterColorDownArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int UpColorAdd(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUpColorAddBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetUpColorAddArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int UpLightColor(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUpLightColorBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetUpLightColorArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int FresnelColorAdd(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFresnelColorAddBytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetFresnelColorAddArray()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public int[] FresnelColorAdd()
	{
		return GetFresnelColorAddArray();
	}

	public IEnumerable<int> FresnelColorAddIter()
	{
		int length = FresnelColorAddLength;
		for (int i = 0; i < length; i++)
		{
			yield return FresnelColorAdd(i);
		}
	}

	public int[] MainColorPalette()
	{
		return GetMainColorPaletteArray();
	}

	public IEnumerable<int> MainColorPaletteIter()
	{
		int length = MainColorPaletteLength;
		for (int i = 0; i < length; i++)
		{
			yield return MainColorPalette(i);
		}
	}

	public int[] UpColorAdd()
	{
		return GetUpColorAddArray();
	}

	public IEnumerable<int> UpColorAddIter()
	{
		int length = UpColorAddLength;
		for (int i = 0; i < length; i++)
		{
			yield return UpColorAdd(i);
		}
	}

	public int[] UpLightColor()
	{
		return GetUpLightColorArray();
	}

	public IEnumerable<int> UpLightColorIter()
	{
		int length = UpLightColorLength;
		for (int i = 0; i < length; i++)
		{
			yield return UpLightColor(i);
		}
	}

	public int[] WaterColorDown()
	{
		return GetWaterColorDownArray();
	}

	public IEnumerable<int> WaterColorDownIter()
	{
		int length = WaterColorDownLength;
		for (int i = 0; i < length; i++)
		{
			yield return WaterColorDown(i);
		}
	}

	public int[] WaterColorHigh()
	{
		return GetWaterColorHighArray();
	}

	public IEnumerable<int> WaterColorHighIter()
	{
		int length = WaterColorHighLength;
		for (int i = 0; i < length; i++)
		{
			yield return WaterColorHigh(i);
		}
	}

	public int[] WaterColorMiddle()
	{
		return GetWaterColorMiddleArray();
	}

	public IEnumerable<int> WaterColorMiddleIter()
	{
		int length = WaterColorMiddleLength;
		for (int i = 0; i < length; i++)
		{
			yield return WaterColorMiddle(i);
		}
	}

	public Dictionary<int, int> WaterHighProcessMap()
	{
		return WaterHighProcessMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> WaterHighProcessMapIter()
	{
		int length = WaterHighProcessMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = WaterHighProcessMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] WaterLineColor()
	{
		return GetWaterLineColorArray();
	}

	public IEnumerable<int> WaterLineColorIter()
	{
		int length = WaterLineColorLength;
		for (int i = 0; i < length; i++)
		{
			yield return WaterLineColor(i);
		}
	}

	public Dictionary<int, int> WaterMaskCenterOffsetMap()
	{
		return WaterMaskCenterOffsetMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> WaterMaskCenterOffsetMapIter()
	{
		int length = WaterMaskCenterOffsetMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = WaterMaskCenterOffsetMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> WaterMaskWidthMap()
	{
		return WaterMaskWidthMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> WaterMaskWidthMapIter()
	{
		int length = WaterMaskWidthMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = WaterMaskWidthMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetWaterHighProcessMap(int key)
	{
		EnsureWaterHighProcessMapCacheIfNeeded();
		if (!WaterHighProcessMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetWaterMaskCenterOffsetMap(int key)
	{
		EnsureWaterMaskCenterOffsetMapCacheIfNeeded();
		if (!WaterMaskCenterOffsetMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetWaterMaskWidthMap(int key)
	{
		EnsureWaterMaskWidthMapCacheIfNeeded();
		if (!WaterMaskWidthMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureWaterHighProcessMapCacheIfNeeded()
	{
		if (WaterHighProcessMapCache == null)
		{
			WaterHighProcessMapCache = WaterHighProcessMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureWaterMaskCenterOffsetMapCacheIfNeeded()
	{
		if (WaterMaskCenterOffsetMapCache == null)
		{
			WaterMaskCenterOffsetMapCache = WaterMaskCenterOffsetMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureWaterMaskWidthMapCacheIfNeeded()
	{
		if (WaterMaskWidthMapCache == null)
		{
			WaterMaskWidthMapCache = WaterMaskWidthMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetWaterHighProcessMapFrozenDict()
	{
		EnsureWaterHighProcessMapCacheIfNeeded();
		return WaterHighProcessMapCache;
	}

	public FrozenDictionary<int, int> GetWaterMaskCenterOffsetMapFrozenDict()
	{
		EnsureWaterMaskCenterOffsetMapCacheIfNeeded();
		return WaterMaskCenterOffsetMapCache;
	}

	public FrozenDictionary<int, int> GetWaterMaskWidthMapFrozenDict()
	{
		EnsureWaterMaskWidthMapCacheIfNeeded();
		return WaterMaskWidthMapCache;
	}
}
