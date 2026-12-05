using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DungeonPackInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DungeonId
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

	public string Umap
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

	public int OwnerBlockIdsLength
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

	public string BlockPakName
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

	public int ReachableBlockIdsLength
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

	public int ReachableUmapsLength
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

	public string Branch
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DungeonPackInfo GetRootAsDungeonPackInfo(ByteBuffer _bb)
	{
		return GetRootAsDungeonPackInfo(_bb, default);
	}

	public static DungeonPackInfo GetRootAsDungeonPackInfo(ByteBuffer _bb, DungeonPackInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DungeonPackInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetUmapBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetUmapArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public int OwnerBlockIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOwnerBlockIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetOwnerBlockIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetBlockPakNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBlockPakNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int ReachableBlockIds(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetReachableBlockIdsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetReachableBlockIdsArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public string ReachableUmaps(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetBranchBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetBranchArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int[] OwnerBlockIds()
	{
		return GetOwnerBlockIdsArray();
	}

	public IEnumerable<int> OwnerBlockIdsIter()
	{
		int length = OwnerBlockIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return OwnerBlockIds(i);
		}
	}

	public int[] ReachableBlockIds()
	{
		return GetReachableBlockIdsArray();
	}

	public IEnumerable<int> ReachableBlockIdsIter()
	{
		int length = ReachableBlockIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ReachableBlockIds(i);
		}
	}

	public string[] ReachableUmaps()
	{
		return ReachableUmapsIter().ToArray();
	}

	public IEnumerable<string> ReachableUmapsIter()
	{
		int length = ReachableUmapsLength;
		for (int i = 0; i < length; i++)
		{
			string text = ReachableUmaps(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
