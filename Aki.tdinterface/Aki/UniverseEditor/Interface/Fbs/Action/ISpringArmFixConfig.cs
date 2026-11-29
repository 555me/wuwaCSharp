using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISpringArmFixConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool LeftRightFix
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

	public bool ForwardBackFix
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

	public bool UpDownFix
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ISpringArmFixConfig GetRootAsISpringArmFixConfig(ByteBuffer _bb)
	{
		return GetRootAsISpringArmFixConfig(_bb, default);
	}

	public static ISpringArmFixConfig GetRootAsISpringArmFixConfig(ByteBuffer _bb, ISpringArmFixConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpringArmFixConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpringArmFixConfig> CreateISpringArmFixConfig(FlatBufferBuilder builder, bool LeftRightFix = false, bool ForwardBackFix = false, bool UpDownFix = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNullMask(builder, NullMask);
		AddUpDownFix(builder, UpDownFix);
		AddForwardBackFix(builder, ForwardBackFix);
		AddLeftRightFix(builder, LeftRightFix);
		return EndISpringArmFixConfig(builder);
	}

	public static void StartISpringArmFixConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddLeftRightFix(FlatBufferBuilder builder, bool leftRightFix)
	{
		builder.AddBool(0, leftRightFix, false);
	}

	public static void AddForwardBackFix(FlatBufferBuilder builder, bool forwardBackFix)
	{
		builder.AddBool(1, forwardBackFix, false);
	}

	public static void AddUpDownFix(FlatBufferBuilder builder, bool upDownFix)
	{
		builder.AddBool(2, upDownFix, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISpringArmFixConfig> EndISpringArmFixConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpringArmFixConfig>(builder.EndTable());
	}

	public ISpringArmFixConfigT UnPack()
	{
		ISpringArmFixConfigT springArmFixConfigT = new ISpringArmFixConfigT();
		UnPackTo(springArmFixConfigT);
		return springArmFixConfigT;
	}

	public void UnPackTo(ISpringArmFixConfigT _o)
	{
		_o.LeftRightFix = LeftRightFix;
		_o.ForwardBackFix = ForwardBackFix;
		_o.UpDownFix = UpDownFix;
		_o.NullMask = NullMask;
	}

	public static Offset<ISpringArmFixConfig> Pack(FlatBufferBuilder builder, ISpringArmFixConfigT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpringArmFixConfig(builder, _o.LeftRightFix, _o.ForwardBackFix, _o.UpDownFix, _o.NullMask);
	}
}
