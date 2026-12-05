using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Dice : IFlatbufferObject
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

	public string Icon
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

	public int Num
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

	public string DicePointOneIcon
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

	public string DicePointTwoIcon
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

	public string DicePointThreeIcon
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

	public string DicePointFourIcon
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

	public string DicePointFiveIcon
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

	public string DicePointSixIcon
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

	public string DiceBackgroundIcon
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RollDiceBackgroundIcon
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

	public string DiceColor
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DiceNumColor
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DiceHighLightColor
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int FacesNum
	{
		get
		{
			int num = __p.__offset(32);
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

	public static Dice GetRootAsDice(ByteBuffer _bb)
	{
		return GetRootAsDice(_bb, default);
	}

	public static Dice GetRootAsDice(ByteBuffer _bb, Dice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Dice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDicePointOneIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDicePointOneIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDicePointTwoIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDicePointTwoIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDicePointThreeIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDicePointThreeIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDicePointFourIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDicePointFourIconArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDicePointFiveIconBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetDicePointFiveIconArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDicePointSixIconBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDicePointSixIconArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDiceBackgroundIconBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetDiceBackgroundIconArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRollDiceBackgroundIconBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetRollDiceBackgroundIconArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDiceColorBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetDiceColorArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDiceNumColorBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetDiceNumColorArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDiceHighLightColorBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetDiceHighLightColorArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}
}
