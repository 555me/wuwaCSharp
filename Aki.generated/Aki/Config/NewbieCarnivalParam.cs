using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct NewbieCarnivalParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActivityId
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

	public int RolesLength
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

	public int PayGiftsLength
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

	public int GachaIdsLength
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

	public int RoleTask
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

	public int AllCount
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

	public int ItemId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static NewbieCarnivalParam GetRootAsNewbieCarnivalParam(ByteBuffer _bb)
	{
		return GetRootAsNewbieCarnivalParam(_bb, default);
	}

	public static NewbieCarnivalParam GetRootAsNewbieCarnivalParam(ByteBuffer _bb, NewbieCarnivalParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public NewbieCarnivalParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Roles(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRolesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRolesArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int PayGifts(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPayGiftsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetPayGiftsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int GachaIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGachaIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetGachaIdsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] GachaIds()
	{
		return GetGachaIdsArray();
	}

	public IEnumerable<int> GachaIdsIter()
	{
		int length = GachaIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return GachaIds(i);
		}
	}

	public int[] PayGifts()
	{
		return GetPayGiftsArray();
	}

	public IEnumerable<int> PayGiftsIter()
	{
		int length = PayGiftsLength;
		for (int i = 0; i < length; i++)
		{
			yield return PayGifts(i);
		}
	}

	public int[] Roles()
	{
		return GetRolesArray();
	}

	public IEnumerable<int> RolesIter()
	{
		int length = RolesLength;
		for (int i = 0; i < length; i++)
		{
			yield return Roles(i);
		}
	}
}
