using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BoxType : IFlatbufferObject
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

	public string Mark
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int StartState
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

	public int IdleStateLength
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

	public int IdleStartStateLength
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

	public int DeathState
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

	public float OpenTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BoxType GetRootAsBoxType(ByteBuffer _bb)
	{
		return GetRootAsBoxType(_bb, default);
	}

	public static BoxType GetRootAsBoxType(ByteBuffer _bb, BoxType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BoxType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMarkBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMarkArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public int IdleState(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIdleStateBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetIdleStateArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int IdleStartState(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIdleStartStateBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetIdleStartStateArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int[] IdleStartState()
	{
		return GetIdleStartStateArray();
	}

	public IEnumerable<int> IdleStartStateIter()
	{
		int length = IdleStartStateLength;
		for (int i = 0; i < length; i++)
		{
			yield return IdleStartState(i);
		}
	}

	public int[] IdleState()
	{
		return GetIdleStateArray();
	}

	public IEnumerable<int> IdleStateIter()
	{
		int length = IdleStateLength;
		for (int i = 0; i < length; i++)
		{
			yield return IdleState(i);
		}
	}
}
