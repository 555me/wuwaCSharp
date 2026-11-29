using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct VehicleRidingRoles : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? SkinTemplatesCache;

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

	public string Description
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

	public int CreatorId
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

	public int TemplateId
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

	public int SkinTemplatesLength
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

	public int RegionId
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

	public static VehicleRidingRoles GetRootAsVehicleRidingRoles(ByteBuffer _bb)
	{
		return GetRootAsVehicleRidingRoles(_bb, default);
	}

	public static VehicleRidingRoles GetRootAsVehicleRidingRoles(ByteBuffer _bb, VehicleRidingRoles obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public VehicleRidingRoles __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public DicIntInt? SkinTemplates(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> SkinTemplates()
	{
		return SkinTemplatesIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SkinTemplatesIter()
	{
		int length = SkinTemplatesLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SkinTemplates(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetSkinTemplates(int key)
	{
		EnsureSkinTemplatesCacheIfNeeded();
		if (!SkinTemplatesCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureSkinTemplatesCacheIfNeeded()
	{
		if (SkinTemplatesCache == null)
		{
			SkinTemplatesCache = SkinTemplatesIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetSkinTemplatesFrozenDict()
	{
		EnsureSkinTemplatesCacheIfNeeded();
		return SkinTemplatesCache;
	}
}
