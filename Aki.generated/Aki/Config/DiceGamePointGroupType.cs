using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DiceGamePointGroupType : IFlatbufferObject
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

	public int PointsLength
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

	public int PointsType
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

	public int SpecificCoreBadgeEquippedLength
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

	public string PointsName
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

	public int CombineID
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

	public int ShowType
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

	public string DicePointName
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

	public string PointName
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DiceGamePointGroupType GetRootAsDiceGamePointGroupType(ByteBuffer _bb)
	{
		return GetRootAsDiceGamePointGroupType(_bb, default);
	}

	public static DiceGamePointGroupType GetRootAsDiceGamePointGroupType(ByteBuffer _bb, DiceGamePointGroupType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DiceGamePointGroupType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Points(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPointsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPointsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int SpecificCoreBadgeEquipped(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpecificCoreBadgeEquippedBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetSpecificCoreBadgeEquippedArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetPointsNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetPointsNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDicePointNameBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetDicePointNameArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPointNameBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetPointNameArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public int[] Points()
	{
		return GetPointsArray();
	}

	public IEnumerable<int> PointsIter()
	{
		int length = PointsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Points(i);
		}
	}

	public int[] SpecificCoreBadgeEquipped()
	{
		return GetSpecificCoreBadgeEquippedArray();
	}

	public IEnumerable<int> SpecificCoreBadgeEquippedIter()
	{
		int length = SpecificCoreBadgeEquippedLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpecificCoreBadgeEquipped(i);
		}
	}
}
