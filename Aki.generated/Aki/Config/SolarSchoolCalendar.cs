using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolCalendar : IFlatbufferObject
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

	public int DayIndex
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

	public int ActivityId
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

	public int ConditionGroupId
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

	public int InstanceConditionGroupId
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

	public int InstanceId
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

	public bool HasDayAction
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool HasDuskAction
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

	public int DawnActionsLength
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

	public int DayActionsLength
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

	public int NoonActionsLength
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

	public int DuskActionsLength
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

	public int NightActionsLength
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

	public string SkipDesc
	{
		get
		{
			int num = __p.__offset(30);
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

	public static SolarSchoolCalendar GetRootAsSolarSchoolCalendar(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolCalendar(_bb, default);
	}

	public static SolarSchoolCalendar GetRootAsSolarSchoolCalendar(ByteBuffer _bb, SolarSchoolCalendar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolCalendar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DawnActions(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDawnActionsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetDawnActionsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int DayActions(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDayActionsBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetDayActionsArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int NoonActions(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNoonActionsBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetNoonActionsArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int DuskActions(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDuskActionsBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetDuskActionsArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int NightActions(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNightActionsBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetNightActionsArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public Span<byte> GetSkipDescBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetSkipDescArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public int[] DawnActions()
	{
		return GetDawnActionsArray();
	}

	public IEnumerable<int> DawnActionsIter()
	{
		int length = DawnActionsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DawnActions(i);
		}
	}

	public int[] DayActions()
	{
		return GetDayActionsArray();
	}

	public IEnumerable<int> DayActionsIter()
	{
		int length = DayActionsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DayActions(i);
		}
	}

	public int[] DuskActions()
	{
		return GetDuskActionsArray();
	}

	public IEnumerable<int> DuskActionsIter()
	{
		int length = DuskActionsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DuskActions(i);
		}
	}

	public int[] NightActions()
	{
		return GetNightActionsArray();
	}

	public IEnumerable<int> NightActionsIter()
	{
		int length = NightActionsLength;
		for (int i = 0; i < length; i++)
		{
			yield return NightActions(i);
		}
	}

	public int[] NoonActions()
	{
		return GetNoonActionsArray();
	}

	public IEnumerable<int> NoonActionsIter()
	{
		int length = NoonActionsLength;
		for (int i = 0; i < length; i++)
		{
			yield return NoonActions(i);
		}
	}
}
