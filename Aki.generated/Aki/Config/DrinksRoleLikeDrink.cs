using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DrinksRoleLikeDrink : IFlatbufferObject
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

	public bool LikeStatus
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int LinkDrinkBaseLength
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

	public int DrinkLikePoint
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

	public int LinkOrnamentLength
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

	public int OrnamentLikePoint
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

	public string OrnamentHintId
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

	public int LinkBatchingLength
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

	public int BatchingLikePoint
	{
		get
		{
			int num = __p.__offset(20);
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

	public static DrinksRoleLikeDrink GetRootAsDrinksRoleLikeDrink(ByteBuffer _bb)
	{
		return GetRootAsDrinksRoleLikeDrink(_bb, default);
	}

	public static DrinksRoleLikeDrink GetRootAsDrinksRoleLikeDrink(ByteBuffer _bb, DrinksRoleLikeDrink obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DrinksRoleLikeDrink __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LinkDrinkBase(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLinkDrinkBaseBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetLinkDrinkBaseArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int LinkOrnament(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLinkOrnamentBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetLinkOrnamentArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetOrnamentHintIdBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetOrnamentHintIdArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int LinkBatching(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLinkBatchingBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetLinkBatchingArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int[] LinkBatching()
	{
		return GetLinkBatchingArray();
	}

	public IEnumerable<int> LinkBatchingIter()
	{
		int length = LinkBatchingLength;
		for (int i = 0; i < length; i++)
		{
			yield return LinkBatching(i);
		}
	}

	public int[] LinkDrinkBase()
	{
		return GetLinkDrinkBaseArray();
	}

	public IEnumerable<int> LinkDrinkBaseIter()
	{
		int length = LinkDrinkBaseLength;
		for (int i = 0; i < length; i++)
		{
			yield return LinkDrinkBase(i);
		}
	}

	public int[] LinkOrnament()
	{
		return GetLinkOrnamentArray();
	}

	public IEnumerable<int> LinkOrnamentIter()
	{
		int length = LinkOrnamentLength;
		for (int i = 0; i < length; i++)
		{
			yield return LinkOrnament(i);
		}
	}
}
