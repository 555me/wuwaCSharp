using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorFightBuffGate : IFlatbufferObject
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

	public int GateTemptId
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

	public int BuffEffectLength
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

	public int Height
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 100;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BornBuffLength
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

	public string DetailDesc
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

	public string Desc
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

	public int DescArgsLength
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

	public int AffectedByRate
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

	public int Type
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Quality
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MotorFightBuffGate GetRootAsMotorFightBuffGate(ByteBuffer _bb)
	{
		return GetRootAsMotorFightBuffGate(_bb, default);
	}

	public static MotorFightBuffGate GetRootAsMotorFightBuffGate(ByteBuffer _bb, MotorFightBuffGate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorFightBuffGate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BuffEffect(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffEffectBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetBuffEffectArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int BornBuff(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBornBuffBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetBornBuffArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetDetailDescBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDetailDescArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public string DescArgs(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int[] BornBuff()
	{
		return GetBornBuffArray();
	}

	public IEnumerable<int> BornBuffIter()
	{
		int length = BornBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return BornBuff(i);
		}
	}

	public int[] BuffEffect()
	{
		return GetBuffEffectArray();
	}

	public IEnumerable<int> BuffEffectIter()
	{
		int length = BuffEffectLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffEffect(i);
		}
	}

	public string[] DescArgs()
	{
		return DescArgsIter().ToArray();
	}

	public IEnumerable<string> DescArgsIter()
	{
		int length = DescArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
