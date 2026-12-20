using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaSkinShow : IFlatbufferObject
{
	private Table __p;

	private Dictionary<string, int>? ItemCountCache;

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
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FreeItem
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

	public int ItemCountLength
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

	public string Icon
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

	public string MechaIcon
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

	public string MechaDetailIcon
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

	public string Name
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

	public string TypeDescription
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

	public string Desc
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MechaSkinShow GetRootAsMechaSkinShow(ByteBuffer _bb)
	{
		return GetRootAsMechaSkinShow(_bb, default);
	}

	public static MechaSkinShow GetRootAsMechaSkinShow(ByteBuffer _bb, MechaSkinShow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaSkinShow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicStringInt? ItemCount(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMechaIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetMechaIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMechaDetailIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetMechaDetailIconArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Dictionary<string, int> ItemCount()
	{
		return ItemCountIter().ToDictionary((DicStringInt element) => element.Key, (DicStringInt element) => element.Value);
	}

	public IEnumerable<DicStringInt> ItemCountIter()
	{
		int length = ItemCountLength;
		for (int i = 0; i < length; i++)
		{
			DicStringInt? dicStringInt = ItemCount(i);
			if (dicStringInt.HasValue)
			{
				yield return dicStringInt.Value;
			}
		}
	}

	public int? GetItemCount(string key)
	{
		EnsureItemCountCacheIfNeeded();
		if (!ItemCountCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureItemCountCacheIfNeeded()
	{
		if (ItemCountCache == null)
		{
			ItemCountCache = ItemCountIter().ToDictionary((DicStringInt kvp) => kvp.Key, (DicStringInt kvp) => kvp.Value);
		}
	}
}
