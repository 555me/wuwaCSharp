using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolEventCheckOpt : IFlatbufferObject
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

	public int GroupId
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

	public string DescKey
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int AttrRequireLength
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

	public int FocusAttrLength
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

	public int LowSuccessRate
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 3000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SuccessDescKey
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

	public string FailDescKey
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

	public int RewardSuccess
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

	public int RewardFail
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

	public int SuccessActionListLength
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

	public int FailActionListLength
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

	public int AddScore
	{
		get
		{
			int num = __p.__offset(28);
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

	public static SolarSchoolEventCheckOpt GetRootAsSolarSchoolEventCheckOpt(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolEventCheckOpt(_bb, default);
	}

	public static SolarSchoolEventCheckOpt GetRootAsSolarSchoolEventCheckOpt(ByteBuffer _bb, SolarSchoolEventCheckOpt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolEventCheckOpt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescKeyBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescKeyArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public int AttrRequire(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAttrRequireBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetAttrRequireArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int FocusAttr(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFocusAttrBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetFocusAttrArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetSuccessDescKeyBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetSuccessDescKeyArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFailDescKeyBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetFailDescKeyArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int SuccessActionList(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSuccessActionListBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetSuccessActionListArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int FailActionList(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFailActionListBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetFailActionListArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int[] AttrRequire()
	{
		return GetAttrRequireArray();
	}

	public IEnumerable<int> AttrRequireIter()
	{
		int length = AttrRequireLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttrRequire(i);
		}
	}

	public int[] FailActionList()
	{
		return GetFailActionListArray();
	}

	public IEnumerable<int> FailActionListIter()
	{
		int length = FailActionListLength;
		for (int i = 0; i < length; i++)
		{
			yield return FailActionList(i);
		}
	}

	public int[] FocusAttr()
	{
		return GetFocusAttrArray();
	}

	public IEnumerable<int> FocusAttrIter()
	{
		int length = FocusAttrLength;
		for (int i = 0; i < length; i++)
		{
			yield return FocusAttr(i);
		}
	}

	public int[] SuccessActionList()
	{
		return GetSuccessActionListArray();
	}

	public IEnumerable<int> SuccessActionListIter()
	{
		int length = SuccessActionListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SuccessActionList(i);
		}
	}
}
