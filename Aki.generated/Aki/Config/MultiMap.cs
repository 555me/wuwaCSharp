using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MultiMap : IFlatbufferObject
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

	public int GroupId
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

	public int MapId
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

	public int GravityFlip
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Floor
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MapTilePathLength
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

	public int MiniMapTilePathLength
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

	public int AreaLength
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

	public int MarkLength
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

	public int ConditionId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string FloorName
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FloorIcon
	{
		get
		{
			int num = __p.__offset(26);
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

	public static MultiMap GetRootAsMultiMap(ByteBuffer _bb)
	{
		return GetRootAsMultiMap(_bb, default);
	}

	public static MultiMap GetRootAsMultiMap(ByteBuffer _bb, MultiMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MultiMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string MapTilePath(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string MiniMapTilePath(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int Area(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAreaBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetAreaArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int Mark(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMarkBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetMarkArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public Span<byte> GetFloorNameBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetFloorNameArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFloorIconBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetFloorIconArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public int[] Area()
	{
		return GetAreaArray();
	}

	public IEnumerable<int> AreaIter()
	{
		int length = AreaLength;
		for (int i = 0; i < length; i++)
		{
			yield return Area(i);
		}
	}

	public string[] MapTilePath()
	{
		return MapTilePathIter().ToArray();
	}

	public IEnumerable<string> MapTilePathIter()
	{
		int length = MapTilePathLength;
		for (int i = 0; i < length; i++)
		{
			string text = MapTilePath(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] Mark()
	{
		return GetMarkArray();
	}

	public IEnumerable<int> MarkIter()
	{
		int length = MarkLength;
		for (int i = 0; i < length; i++)
		{
			yield return Mark(i);
		}
	}

	public string[] MiniMapTilePath()
	{
		return MiniMapTilePathIter().ToArray();
	}

	public IEnumerable<string> MiniMapTilePathIter()
	{
		int length = MiniMapTilePathLength;
		for (int i = 0; i < length; i++)
		{
			string text = MiniMapTilePath(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
