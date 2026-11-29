using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IColor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float R
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float G
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float B
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float A
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IColor GetRootAsIColor(ByteBuffer _bb)
	{
		return GetRootAsIColor(_bb, default);
	}

	public static IColor GetRootAsIColor(ByteBuffer _bb, IColor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IColor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IColor> CreateIColor(FlatBufferBuilder builder, float R = 0f, float G = 0f, float B = 0f, float A = 0f, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddA(builder, A);
		AddB(builder, B);
		AddG(builder, G);
		AddR(builder, R);
		AddNullMask(builder, NullMask);
		return EndIColor(builder);
	}

	public static void StartIColor(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddR(FlatBufferBuilder builder, float r)
	{
		builder.AddFloat(0, r, 0.0);
	}

	public static void AddG(FlatBufferBuilder builder, float g)
	{
		builder.AddFloat(1, g, 0.0);
	}

	public static void AddB(FlatBufferBuilder builder, float b)
	{
		builder.AddFloat(2, b, 0.0);
	}

	public static void AddA(FlatBufferBuilder builder, float a)
	{
		builder.AddFloat(3, a, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IColor> EndIColor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IColor>(builder.EndTable());
	}

	public IColorT UnPack()
	{
		IColorT colorT = new IColorT();
		UnPackTo(colorT);
		return colorT;
	}

	public void UnPackTo(IColorT _o)
	{
		_o.R = R;
		_o.G = G;
		_o.B = B;
		_o.A = A;
		_o.NullMask = NullMask;
	}

	public static Offset<IColor> Pack(FlatBufferBuilder builder, IColorT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIColor(builder, _o.R, _o.G, _o.B, _o.A, _o.NullMask);
	}
}
