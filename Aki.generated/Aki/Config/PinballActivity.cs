using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PinballActivity : IFlatbufferObject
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

	public int ActivityId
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

	public int ShopId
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

	public int TitleTipId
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

	public int RecommendTaskId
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

	public int DailyLevelFuncId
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

	public int RoleFuncId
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

	public int ShopFuncId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DefaultDailyRandomId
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

	public int ExpItemId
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

	public int WeaponFragmentId
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MainAttrShowListLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AttrShowListLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BattleAttrShowListLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ForceKickBallTime
	{
		get
		{
			int num = __p.__offset(32);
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

	public static PinballActivity GetRootAsPinballActivity(ByteBuffer _bb)
	{
		return GetRootAsPinballActivity(_bb, default);
	}

	public static PinballActivity GetRootAsPinballActivity(ByteBuffer _bb, PinballActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PinballActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int MainAttrShowList(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMainAttrShowListBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetMainAttrShowListArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int AttrShowList(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAttrShowListBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetAttrShowListArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int BattleAttrShowList(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBattleAttrShowListBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetBattleAttrShowListArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public int[] AttrShowList()
	{
		return GetAttrShowListArray();
	}

	public IEnumerable<int> AttrShowListIter()
	{
		int length = AttrShowListLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttrShowList(i);
		}
	}

	public int[] BattleAttrShowList()
	{
		return GetBattleAttrShowListArray();
	}

	public IEnumerable<int> BattleAttrShowListIter()
	{
		int length = BattleAttrShowListLength;
		for (int i = 0; i < length; i++)
		{
			yield return BattleAttrShowList(i);
		}
	}

	public int[] MainAttrShowList()
	{
		return GetMainAttrShowListArray();
	}

	public IEnumerable<int> MainAttrShowListIter()
	{
		int length = MainAttrShowListLength;
		for (int i = 0; i < length; i++)
		{
			yield return MainAttrShowList(i);
		}
	}
}
