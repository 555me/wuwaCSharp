using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MoraleArea : IFlatbufferObject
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

	public int ExploreBoxLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string Name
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

	public int PlotIdListLength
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

	public string DescBigBgPath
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

	public string DescGridBgPath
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

	public int DescGridBgAddX
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string BuffLockDesc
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

	public string BuffActiveDesc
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

	public int BuffId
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

	public string MonsterIconPath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MoraleArea GetRootAsMoraleArea(ByteBuffer _bb)
	{
		return GetRootAsMoraleArea(_bb, default);
	}

	public static MoraleArea GetRootAsMoraleArea(ByteBuffer _bb, MoraleArea obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MoraleArea __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ExploreBox(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExploreBoxBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetExploreBoxArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public int PlotIdList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPlotIdListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetPlotIdListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetDescBigBgPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDescBigBgPathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescGridBgPathBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDescGridBgPathArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffLockDescBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetBuffLockDescArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffActiveDescBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetBuffActiveDescArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMonsterIconPathBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetMonsterIconPathArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public int[] ExploreBox()
	{
		return GetExploreBoxArray();
	}

	public IEnumerable<int> ExploreBoxIter()
	{
		int length = ExploreBoxLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExploreBox(i);
		}
	}

	public int[] PlotIdList()
	{
		return GetPlotIdListArray();
	}

	public IEnumerable<int> PlotIdListIter()
	{
		int length = PlotIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PlotIdList(i);
		}
	}
}
