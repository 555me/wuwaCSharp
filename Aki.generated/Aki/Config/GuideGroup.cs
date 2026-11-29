using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GuideGroup : IFlatbufferObject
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

	public int StepLength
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

	public int MultiPlatformStepLength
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

	public int OpenLimitActivityCondition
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

	public int OpenLimitCondition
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

	public int AutoOpenActivityCondition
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

	public int AutoOpenCondition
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

	public int LimitRepeatLength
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

	public int DungeonIdLength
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

	public int DungeonSetsLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DungeonTypesLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool ResetInDungeon
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int OnlineMode
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Priority
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PriorityBreakExcludeLength
	{
		get
		{
			int num = __p.__offset(32);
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

	public static GuideGroup GetRootAsGuideGroup(ByteBuffer _bb)
	{
		return GetRootAsGuideGroup(_bb, default);
	}

	public static GuideGroup GetRootAsGuideGroup(ByteBuffer _bb, GuideGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GuideGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Step(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetStepBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetStepArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int MultiPlatformStep(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMultiPlatformStepBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetMultiPlatformStepArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int LimitRepeat(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLimitRepeatBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetLimitRepeatArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int DungeonId(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDungeonIdBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetDungeonIdArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public string DungeonSets(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IntPair? DungeonTypes(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(IntPair).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int PriorityBreakExclude(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPriorityBreakExcludeBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetPriorityBreakExcludeArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public int[] DungeonId()
	{
		return GetDungeonIdArray();
	}

	public IEnumerable<int> DungeonIdIter()
	{
		int length = DungeonIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return DungeonId(i);
		}
	}

	public string[] DungeonSets()
	{
		return DungeonSetsIter().ToArray();
	}

	public IEnumerable<string> DungeonSetsIter()
	{
		int length = DungeonSetsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DungeonSets(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public IntPair[] DungeonTypes()
	{
		return DungeonTypesIter().ToArray();
	}

	public IEnumerable<IntPair> DungeonTypesIter()
	{
		int length = DungeonTypesLength;
		for (int i = 0; i < length; i++)
		{
			IntPair? intPair = DungeonTypes(i);
			if (intPair.HasValue)
			{
				yield return intPair.Value;
			}
		}
	}

	public int[] LimitRepeat()
	{
		return GetLimitRepeatArray();
	}

	public IEnumerable<int> LimitRepeatIter()
	{
		int length = LimitRepeatLength;
		for (int i = 0; i < length; i++)
		{
			yield return LimitRepeat(i);
		}
	}

	public int[] MultiPlatformStep()
	{
		return GetMultiPlatformStepArray();
	}

	public IEnumerable<int> MultiPlatformStepIter()
	{
		int length = MultiPlatformStepLength;
		for (int i = 0; i < length; i++)
		{
			yield return MultiPlatformStep(i);
		}
	}

	public int[] PriorityBreakExclude()
	{
		return GetPriorityBreakExcludeArray();
	}

	public IEnumerable<int> PriorityBreakExcludeIter()
	{
		int length = PriorityBreakExcludeLength;
		for (int i = 0; i < length; i++)
		{
			yield return PriorityBreakExclude(i);
		}
	}

	public int[] Step()
	{
		return GetStepArray();
	}

	public IEnumerable<int> StepIter()
	{
		int length = StepLength;
		for (int i = 0; i < length; i++)
		{
			yield return Step(i);
		}
	}
}
