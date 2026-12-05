using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleQualityInfo : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? SpiloverCompensateCache;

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

	public string QualityColor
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

	public string Image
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

	public string GachaQualityImage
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

	public int SpiloverCompensateLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleQualityInfo GetRootAsRoleQualityInfo(ByteBuffer _bb)
	{
		return GetRootAsRoleQualityInfo(_bb, default);
	}

	public static RoleQualityInfo GetRootAsRoleQualityInfo(ByteBuffer _bb, RoleQualityInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleQualityInfo __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetQualityColorBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetQualityColorArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetImageBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetImageArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGachaQualityImageBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetGachaQualityImageArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public DicIntInt? SpiloverCompensate(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> SpiloverCompensate()
	{
		return SpiloverCompensateIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SpiloverCompensateIter()
	{
		int length = SpiloverCompensateLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SpiloverCompensate(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetSpiloverCompensate(int key)
	{
		EnsureSpiloverCompensateCacheIfNeeded();
		if (!SpiloverCompensateCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureSpiloverCompensateCacheIfNeeded()
	{
		if (SpiloverCompensateCache == null)
		{
			SpiloverCompensateCache = SpiloverCompensateIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetSpiloverCompensateFrozenDict()
	{
		EnsureSpiloverCompensateCacheIfNeeded();
		return SpiloverCompensateCache;
	}
}
