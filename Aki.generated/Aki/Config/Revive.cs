using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Revive : IFlatbufferObject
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

	public int ReviveTimes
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

	public int UseItemId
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

	public int ReviveDelayLength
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

	public string DeathBp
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

	public string WindowBp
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

	public string ReviveTitle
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

	public string ReviveContent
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

	public string ReviveSequencePath
	{
		get
		{
			int num = __p.__offset(20);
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

	public static Revive GetRootAsRevive(ByteBuffer _bb)
	{
		return GetRootAsRevive(_bb, default);
	}

	public static Revive GetRootAsRevive(ByteBuffer _bb, Revive obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Revive __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ReviveDelay(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetReviveDelayBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetReviveDelayArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetDeathBpBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDeathBpArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetWindowBpBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetWindowBpArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetReviveTitleBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetReviveTitleArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetReviveContentBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetReviveContentArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetReviveSequencePathBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetReviveSequencePathArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public int[] ReviveDelay()
	{
		return GetReviveDelayArray();
	}

	public IEnumerable<int> ReviveDelayIter()
	{
		int length = ReviveDelayLength;
		for (int i = 0; i < length; i++)
		{
			yield return ReviveDelay(i);
		}
	}
}
