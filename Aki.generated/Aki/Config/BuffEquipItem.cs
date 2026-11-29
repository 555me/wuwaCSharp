using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BuffEquipItem : IFlatbufferObject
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

	public int ItemId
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

	public int RoleId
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

	public int WearPos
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

	public int BuffsLength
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

	public string EquipTips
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

	public string UnEquipTips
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

	public bool EnableInUI
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BuffEquipItem GetRootAsBuffEquipItem(ByteBuffer _bb)
	{
		return GetRootAsBuffEquipItem(_bb, default);
	}

	public static BuffEquipItem GetRootAsBuffEquipItem(ByteBuffer _bb, BuffEquipItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BuffEquipItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long Buffs(int j)
	{
		int num = __p.__offset(12);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(12, 8));
	}

	public long[] GetBuffsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(12) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetEquipTipsBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetEquipTipsArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnEquipTipsBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetUnEquipTipsArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public long[] Buffs()
	{
		return GetBuffsArray();
	}

	public IEnumerable<long> BuffsIter()
	{
		int length = BuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Buffs(i);
		}
	}
}
