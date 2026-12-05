using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DragonPool : IFlatbufferObject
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

	public int CoreId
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

	public int GoalLength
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

	public int DropIdsLength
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

	public int DarkCoastDeliveryListLength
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

	public bool AutoTake
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CanLevelUpTipsLength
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

	public int QuestId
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

	public int PlotStateListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DragonPool GetRootAsDragonPool(ByteBuffer _bb)
	{
		return GetRootAsDragonPool(_bb, default);
	}

	public static DragonPool GetRootAsDragonPool(ByteBuffer _bb, DragonPool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DragonPool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Goal(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGoalBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetGoalArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int DropIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDropIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetDropIdsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int DarkCoastDeliveryList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDarkCoastDeliveryListBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetDarkCoastDeliveryListArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public string CanLevelUpTips(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int PlotStateList(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPlotStateListBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetPlotStateListArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public string[] CanLevelUpTips()
	{
		return CanLevelUpTipsIter().ToArray();
	}

	public IEnumerable<string> CanLevelUpTipsIter()
	{
		int length = CanLevelUpTipsLength;
		for (int i = 0; i < length; i++)
		{
			string text = CanLevelUpTips(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] DarkCoastDeliveryList()
	{
		return GetDarkCoastDeliveryListArray();
	}

	public IEnumerable<int> DarkCoastDeliveryListIter()
	{
		int length = DarkCoastDeliveryListLength;
		for (int i = 0; i < length; i++)
		{
			yield return DarkCoastDeliveryList(i);
		}
	}

	public int[] DropIds()
	{
		return GetDropIdsArray();
	}

	public IEnumerable<int> DropIdsIter()
	{
		int length = DropIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DropIds(i);
		}
	}

	public int[] Goal()
	{
		return GetGoalArray();
	}

	public IEnumerable<int> GoalIter()
	{
		int length = GoalLength;
		for (int i = 0; i < length; i++)
		{
			yield return Goal(i);
		}
	}

	public int[] PlotStateList()
	{
		return GetPlotStateListArray();
	}

	public IEnumerable<int> PlotStateListIter()
	{
		int length = PlotStateListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PlotStateList(i);
		}
	}
}
