using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhotoTab : IFlatbufferObject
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

	public int SortId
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

	public int PhotoSubTabListLength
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

	public string DetalPanelResId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhotoTab GetRootAsPhotoTab(ByteBuffer _bb)
	{
		return GetRootAsPhotoTab(_bb, default);
	}

	public static PhotoTab GetRootAsPhotoTab(ByteBuffer _bb, PhotoTab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhotoTab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int PhotoSubTabList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPhotoSubTabListBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetPhotoSubTabListArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetDetalPanelResIdBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDetalPanelResIdArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int[] PhotoSubTabList()
	{
		return GetPhotoSubTabListArray();
	}

	public IEnumerable<int> PhotoSubTabListIter()
	{
		int length = PhotoSubTabListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PhotoSubTabList(i);
		}
	}
}
