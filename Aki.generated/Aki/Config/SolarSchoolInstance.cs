using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolInstance : IFlatbufferObject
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

	public int InstanceType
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

	public string Name
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FestivalName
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

	public string OutBtnText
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

	public int OutFrameId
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

	public int EnterActionIdListLength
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

	public int MapActionIdListLength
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

	public int EndActionIdListLength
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

	public static SolarSchoolInstance GetRootAsSolarSchoolInstance(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolInstance(_bb, default);
	}

	public static SolarSchoolInstance GetRootAsSolarSchoolInstance(ByteBuffer _bb, SolarSchoolInstance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolInstance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFestivalNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetFestivalNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOutBtnTextBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetOutBtnTextArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int EnterActionIdList(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEnterActionIdListBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetEnterActionIdListArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int MapActionIdList(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMapActionIdListBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetMapActionIdListArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int EndActionIdList(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEndActionIdListBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetEndActionIdListArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int[] EndActionIdList()
	{
		return GetEndActionIdListArray();
	}

	public IEnumerable<int> EndActionIdListIter()
	{
		int length = EndActionIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return EndActionIdList(i);
		}
	}

	public int[] EnterActionIdList()
	{
		return GetEnterActionIdListArray();
	}

	public IEnumerable<int> EnterActionIdListIter()
	{
		int length = EnterActionIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return EnterActionIdList(i);
		}
	}

	public int[] MapActionIdList()
	{
		return GetMapActionIdListArray();
	}

	public IEnumerable<int> MapActionIdListIter()
	{
		int length = MapActionIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return MapActionIdList(i);
		}
	}
}
