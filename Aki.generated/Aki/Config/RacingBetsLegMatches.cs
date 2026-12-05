using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RacingBetsLegMatches : IFlatbufferObject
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

	public int MatchId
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

	public string Name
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

	public string SimpleName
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

	public string ShortName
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

	public int Type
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

	public int EndPoint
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

	public int DiceTypeListLength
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

	public int OrganListLength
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

	public int ShowOrganListLength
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

	public string BtnBgPath
	{
		get
		{
			int num = __p.__offset(24);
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

	public static RacingBetsLegMatches GetRootAsRacingBetsLegMatches(ByteBuffer _bb)
	{
		return GetRootAsRacingBetsLegMatches(_bb, default);
	}

	public static RacingBetsLegMatches GetRootAsRacingBetsLegMatches(ByteBuffer _bb, RacingBetsLegMatches obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RacingBetsLegMatches __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSimpleNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSimpleNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShortNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetShortNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public int DiceTypeList(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDiceTypeListBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetDiceTypeListArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public string OrganList(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int ShowOrganList(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowOrganListBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetShowOrganListArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public Span<byte> GetBtnBgPathBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetBtnBgPathArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public int[] DiceTypeList()
	{
		return GetDiceTypeListArray();
	}

	public IEnumerable<int> DiceTypeListIter()
	{
		int length = DiceTypeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return DiceTypeList(i);
		}
	}

	public string[] OrganList()
	{
		return OrganListIter().ToArray();
	}

	public IEnumerable<string> OrganListIter()
	{
		int length = OrganListLength;
		for (int i = 0; i < length; i++)
		{
			string text = OrganList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ShowOrganList()
	{
		return GetShowOrganListArray();
	}

	public IEnumerable<int> ShowOrganListIter()
	{
		int length = ShowOrganListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowOrganList(i);
		}
	}
}
