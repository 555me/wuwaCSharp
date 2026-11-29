using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct OverlayMap : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int OverlayMapId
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

	public int MapId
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

	public int GravityFlip
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string MapAddress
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

	public int MapPosLength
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

	public int Rotation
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

	public int WidthHeightLength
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

	public static OverlayMap GetRootAsOverlayMap(ByteBuffer _bb)
	{
		return GetRootAsOverlayMap(_bb, default);
	}

	public static OverlayMap GetRootAsOverlayMap(ByteBuffer _bb, OverlayMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public OverlayMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMapAddressBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMapAddressArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int MapPos(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMapPosBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetMapPosArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int WidthHeight(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWidthHeightBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetWidthHeightArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int[] MapPos()
	{
		return GetMapPosArray();
	}

	public IEnumerable<int> MapPosIter()
	{
		int length = MapPosLength;
		for (int i = 0; i < length; i++)
		{
			yield return MapPos(i);
		}
	}

	public int[] WidthHeight()
	{
		return GetWidthHeightArray();
	}

	public IEnumerable<int> WidthHeightIter()
	{
		int length = WidthHeightLength;
		for (int i = 0; i < length; i++)
		{
			yield return WidthHeight(i);
		}
	}
}
