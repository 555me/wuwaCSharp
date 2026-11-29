using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueHotEntryGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GroupId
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

	public int Group1Length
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

	public int Group2Length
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

	public int Group3Length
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

	public int Rate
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

	public string RateColor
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

	public string SettleIcon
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

	public string SettleTextColor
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

	public int SettleAudioState
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueHotEntryGroup GetRootAsRogueHotEntryGroup(ByteBuffer _bb)
	{
		return GetRootAsRogueHotEntryGroup(_bb, default);
	}

	public static RogueHotEntryGroup GetRootAsRogueHotEntryGroup(ByteBuffer _bb, RogueHotEntryGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueHotEntryGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Group1(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGroup1Bytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetGroup1Array()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int Group2(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGroup2Bytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetGroup2Array()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int Group3(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGroup3Bytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetGroup3Array()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetRateColorBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRateColorArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSettleIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetSettleIconArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSettleTextColorBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetSettleTextColorArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int[] Group1()
	{
		return GetGroup1Array();
	}

	public IEnumerable<int> Group1Iter()
	{
		int length = Group1Length;
		for (int i = 0; i < length; i++)
		{
			yield return Group1(i);
		}
	}

	public int[] Group2()
	{
		return GetGroup2Array();
	}

	public IEnumerable<int> Group2Iter()
	{
		int length = Group2Length;
		for (int i = 0; i < length; i++)
		{
			yield return Group2(i);
		}
	}

	public int[] Group3()
	{
		return GetGroup3Array();
	}

	public IEnumerable<int> Group3Iter()
	{
		int length = Group3Length;
		for (int i = 0; i < length; i++)
		{
			yield return Group3(i);
		}
	}
}
