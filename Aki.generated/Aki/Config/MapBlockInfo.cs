using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MapBlockInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BlockId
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

	public string PakName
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

	public string BlockDatalayer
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

	public string RegionName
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

	public int RegionBoxesLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MapBlockInfo GetRootAsMapBlockInfo(ByteBuffer _bb)
	{
		return GetRootAsMapBlockInfo(_bb, default);
	}

	public static MapBlockInfo GetRootAsMapBlockInfo(ByteBuffer _bb, MapBlockInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MapBlockInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPakNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPakNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBlockDatalayerBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBlockDatalayerArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRegionNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetRegionNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public IntVector2D? RegionBoxes(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IntVector2D).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IntVector2D[] RegionBoxes()
	{
		return RegionBoxesIter().ToArray();
	}

	public IEnumerable<IntVector2D> RegionBoxesIter()
	{
		int length = RegionBoxesLength;
		for (int i = 0; i < length; i++)
		{
			IntVector2D? intVector2D = RegionBoxes(i);
			if (intVector2D.HasValue)
			{
				yield return intVector2D.Value;
			}
		}
	}
}
