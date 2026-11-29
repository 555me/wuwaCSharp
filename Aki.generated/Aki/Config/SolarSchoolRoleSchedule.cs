using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolRoleSchedule : IFlatbufferObject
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

	public int MondayLength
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

	public int TuesdayLength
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

	public int WednesdayLength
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

	public int ThursdayLength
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

	public int FridayLength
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

	public int SaturdayLength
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

	public int SundayLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SolarSchoolRoleSchedule GetRootAsSolarSchoolRoleSchedule(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolRoleSchedule(_bb, default);
	}

	public static SolarSchoolRoleSchedule GetRootAsSolarSchoolRoleSchedule(ByteBuffer _bb, SolarSchoolRoleSchedule obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolRoleSchedule __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Monday(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMondayBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetMondayArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int Tuesday(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTuesdayBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetTuesdayArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int Wednesday(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWednesdayBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetWednesdayArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int Thursday(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetThursdayBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetThursdayArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int Friday(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFridayBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetFridayArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int Saturday(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSaturdayBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetSaturdayArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int Sunday(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSundayBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetSundayArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int[] Friday()
	{
		return GetFridayArray();
	}

	public IEnumerable<int> FridayIter()
	{
		int length = FridayLength;
		for (int i = 0; i < length; i++)
		{
			yield return Friday(i);
		}
	}

	public int[] Monday()
	{
		return GetMondayArray();
	}

	public IEnumerable<int> MondayIter()
	{
		int length = MondayLength;
		for (int i = 0; i < length; i++)
		{
			yield return Monday(i);
		}
	}

	public int[] Saturday()
	{
		return GetSaturdayArray();
	}

	public IEnumerable<int> SaturdayIter()
	{
		int length = SaturdayLength;
		for (int i = 0; i < length; i++)
		{
			yield return Saturday(i);
		}
	}

	public int[] Sunday()
	{
		return GetSundayArray();
	}

	public IEnumerable<int> SundayIter()
	{
		int length = SundayLength;
		for (int i = 0; i < length; i++)
		{
			yield return Sunday(i);
		}
	}

	public int[] Thursday()
	{
		return GetThursdayArray();
	}

	public IEnumerable<int> ThursdayIter()
	{
		int length = ThursdayLength;
		for (int i = 0; i < length; i++)
		{
			yield return Thursday(i);
		}
	}

	public int[] Tuesday()
	{
		return GetTuesdayArray();
	}

	public IEnumerable<int> TuesdayIter()
	{
		int length = TuesdayLength;
		for (int i = 0; i < length; i++)
		{
			yield return Tuesday(i);
		}
	}

	public int[] Wednesday()
	{
		return GetWednesdayArray();
	}

	public IEnumerable<int> WednesdayIter()
	{
		int length = WednesdayLength;
		for (int i = 0; i < length; i++)
		{
			yield return Wednesday(i);
		}
	}
}
