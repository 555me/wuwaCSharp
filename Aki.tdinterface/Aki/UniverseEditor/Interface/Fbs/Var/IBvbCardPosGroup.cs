using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardPosGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Pos0
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Pos1
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Pos2
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Pos3
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Pos4
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Pos5
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbCardPosGroup GetRootAsIBvbCardPosGroup(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardPosGroup(_bb, default);
	}

	public static IBvbCardPosGroup GetRootAsIBvbCardPosGroup(ByteBuffer _bb, IBvbCardPosGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardPosGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbCardPosGroup> CreateIBvbCardPosGroup(FlatBufferBuilder builder, bool Pos0 = false, bool Pos1 = false, bool Pos2 = false, bool Pos3 = false, bool Pos4 = false, bool Pos5 = false, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddNullMask(builder, NullMask);
		AddPos5(builder, Pos5);
		AddPos4(builder, Pos4);
		AddPos3(builder, Pos3);
		AddPos2(builder, Pos2);
		AddPos1(builder, Pos1);
		AddPos0(builder, Pos0);
		return EndIBvbCardPosGroup(builder);
	}

	public static void StartIBvbCardPosGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddPos0(FlatBufferBuilder builder, bool pos0)
	{
		builder.AddBool(0, pos0, false);
	}

	public static void AddPos1(FlatBufferBuilder builder, bool pos1)
	{
		builder.AddBool(1, pos1, false);
	}

	public static void AddPos2(FlatBufferBuilder builder, bool pos2)
	{
		builder.AddBool(2, pos2, false);
	}

	public static void AddPos3(FlatBufferBuilder builder, bool pos3)
	{
		builder.AddBool(3, pos3, false);
	}

	public static void AddPos4(FlatBufferBuilder builder, bool pos4)
	{
		builder.AddBool(4, pos4, false);
	}

	public static void AddPos5(FlatBufferBuilder builder, bool pos5)
	{
		builder.AddBool(5, pos5, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IBvbCardPosGroup> EndIBvbCardPosGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCardPosGroup>(builder.EndTable());
	}

	public IBvbCardPosGroupT UnPack()
	{
		IBvbCardPosGroupT bvbCardPosGroupT = new IBvbCardPosGroupT();
		UnPackTo(bvbCardPosGroupT);
		return bvbCardPosGroupT;
	}

	public void UnPackTo(IBvbCardPosGroupT _o)
	{
		_o.Pos0 = Pos0;
		_o.Pos1 = Pos1;
		_o.Pos2 = Pos2;
		_o.Pos3 = Pos3;
		_o.Pos4 = Pos4;
		_o.Pos5 = Pos5;
		_o.NullMask = NullMask;
	}

	public static Offset<IBvbCardPosGroup> Pack(FlatBufferBuilder builder, IBvbCardPosGroupT _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbCardPosGroup(builder, _o.Pos0, _o.Pos1, _o.Pos2, _o.Pos3, _o.Pos4, _o.Pos5, _o.NullMask);
	}
}
