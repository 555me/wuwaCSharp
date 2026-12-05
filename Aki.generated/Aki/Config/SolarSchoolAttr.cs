using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolAttr : IFlatbufferObject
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

	public int AttrType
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

	public string IconSmall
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

	public string YellowIconSmall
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

	public string IconReach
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

	public string IconNotReach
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

	public int RanksLength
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

	public int RankIconLength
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

	public int InitValue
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

	public int MinValue
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxValue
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

	public int DailyMax
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 9999;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SolarSchoolAttr GetRootAsSolarSchoolAttr(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolAttr(_bb, default);
	}

	public static SolarSchoolAttr GetRootAsSolarSchoolAttr(ByteBuffer _bb, SolarSchoolAttr obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolAttr __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetYellowIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetYellowIconSmallArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconReachBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetIconReachArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconNotReachBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetIconNotReachArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int Ranks(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRanksBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetRanksArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public string RankIcon(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] RankIcon()
	{
		return RankIconIter().ToArray();
	}

	public IEnumerable<string> RankIconIter()
	{
		int length = RankIconLength;
		for (int i = 0; i < length; i++)
		{
			string text = RankIcon(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] Ranks()
	{
		return GetRanksArray();
	}

	public IEnumerable<int> RanksIter()
	{
		int length = RanksLength;
		for (int i = 0; i < length; i++)
		{
			yield return Ranks(i);
		}
	}
}
