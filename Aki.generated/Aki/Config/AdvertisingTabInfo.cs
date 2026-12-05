using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AdvertisingTabInfo : IFlatbufferObject
{
	private Table __p;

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

	public string EntryButtonImage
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

	public string EntryButtonText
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

	public string TabTitle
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

	public string TabIcon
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

	public int SubTabIdListLength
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

	public static AdvertisingTabInfo GetRootAsAdvertisingTabInfo(ByteBuffer _bb)
	{
		return GetRootAsAdvertisingTabInfo(_bb, default);
	}

	public static AdvertisingTabInfo GetRootAsAdvertisingTabInfo(ByteBuffer _bb, AdvertisingTabInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AdvertisingTabInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEntryButtonImageBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetEntryButtonImageArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEntryButtonTextBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetEntryButtonTextArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTabTitleBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTabTitleArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTabIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTabIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int SubTabIdList(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSubTabIdListBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetSubTabIdListArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int[] SubTabIdList()
	{
		return GetSubTabIdListArray();
	}

	public IEnumerable<int> SubTabIdListIter()
	{
		int length = SubTabIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SubTabIdList(i);
		}
	}
}
