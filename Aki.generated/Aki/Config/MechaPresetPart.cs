using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaPresetPart : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? DyeZoneColorsCache;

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

	public int PresetId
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

	public int PartTypeId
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

	public int PartId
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

	public int DyeZoneColorsLength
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

	public int ChromaId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MechaPresetPart GetRootAsMechaPresetPart(ByteBuffer _bb)
	{
		return GetRootAsMechaPresetPart(_bb, default);
	}

	public static MechaPresetPart GetRootAsMechaPresetPart(ByteBuffer _bb, MechaPresetPart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaPresetPart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? DyeZoneColors(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> DyeZoneColors()
	{
		return DyeZoneColorsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DyeZoneColorsIter()
	{
		int length = DyeZoneColorsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DyeZoneColors(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetDyeZoneColors(int key)
	{
		EnsureDyeZoneColorsCacheIfNeeded();
		if (!DyeZoneColorsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDyeZoneColorsCacheIfNeeded()
	{
		if (DyeZoneColorsCache == null)
		{
			DyeZoneColorsCache = DyeZoneColorsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetDyeZoneColorsFrozenDict()
	{
		EnsureDyeZoneColorsCacheIfNeeded();
		return DyeZoneColorsCache;
	}
}
