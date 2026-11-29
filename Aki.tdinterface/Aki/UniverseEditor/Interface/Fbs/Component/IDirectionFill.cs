using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDirectionFill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFillType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFillType.Fixed;
			}
			return (EFillType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool W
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

	public bool S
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

	public bool A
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

	public bool D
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDirectionFill GetRootAsIDirectionFill(ByteBuffer _bb)
	{
		return GetRootAsIDirectionFill(_bb, default);
	}

	public static IDirectionFill GetRootAsIDirectionFill(ByteBuffer _bb, IDirectionFill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDirectionFill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDirectionFill> CreateIDirectionFill(FlatBufferBuilder builder, EFillType Type = EFillType.Fixed, bool W = false, bool S = false, bool A = false, bool D = false)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddD(builder, D);
		AddA(builder, A);
		AddS(builder, S);
		AddW(builder, W);
		AddType(builder, Type);
		return EndIDirectionFill(builder);
	}

	public static void StartIDirectionFill(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EFillType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddW(FlatBufferBuilder builder, bool w)
	{
		builder.AddBool(1, w, false);
	}

	public static void AddS(FlatBufferBuilder builder, bool s)
	{
		builder.AddBool(2, s, false);
	}

	public static void AddA(FlatBufferBuilder builder, bool a)
	{
		builder.AddBool(3, a, false);
	}

	public static void AddD(FlatBufferBuilder builder, bool d)
	{
		builder.AddBool(4, d, false);
	}

	public static Offset<IDirectionFill> EndIDirectionFill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDirectionFill>(builder.EndTable());
	}

	public IDirectionFillT UnPack()
	{
		IDirectionFillT directionFillT = new IDirectionFillT();
		UnPackTo(directionFillT);
		return directionFillT;
	}

	public void UnPackTo(IDirectionFillT _o)
	{
		_o.Type = Type;
		_o.W = W;
		_o.S = S;
		_o.A = A;
		_o.D = D;
	}

	public static Offset<IDirectionFill> Pack(FlatBufferBuilder builder, IDirectionFillT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDirectionFill(builder, _o.Type, _o.W, _o.S, _o.A, _o.D);
	}
}
