using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolBuffEffect : IFlatbufferObject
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

	public int BehaviorIdLength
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

	public int Type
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

	public int Value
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

	public bool IsShowInBehavior
	{
		get
		{
			int num = __p.__offset(12);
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

	public static SolarSchoolBuffEffect GetRootAsSolarSchoolBuffEffect(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolBuffEffect(_bb, default);
	}

	public static SolarSchoolBuffEffect GetRootAsSolarSchoolBuffEffect(ByteBuffer _bb, SolarSchoolBuffEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolBuffEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BehaviorId(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBehaviorIdBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetBehaviorIdArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int[] BehaviorId()
	{
		return GetBehaviorIdArray();
	}

	public IEnumerable<int> BehaviorIdIter()
	{
		int length = BehaviorIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return BehaviorId(i);
		}
	}
}
