using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IPosA : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float X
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

	public float Y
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

	public float Z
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

	public static IPosA GetRootAsIPosA(ByteBuffer _bb)
	{
		return GetRootAsIPosA(_bb, default);
	}

	public static IPosA GetRootAsIPosA(ByteBuffer _bb, IPosA obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPosA __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPosA> CreateIPosA(FlatBufferBuilder builder, float X = 0f, float Y = 0f, float Z = 0f, float A = 0f, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddA(builder, A);
		AddZ(builder, Z);
		AddY(builder, Y);
		AddX(builder, X);
		AddNullMask(builder, NullMask);
		return EndIPosA(builder);
	}

	public static void StartIPosA(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddX(FlatBufferBuilder builder, float x)
	{
		builder.AddFloat(0, x, 0.0);
	}

	public static void AddY(FlatBufferBuilder builder, float y)
	{
		builder.AddFloat(1, y, 0.0);
	}

	public static void AddZ(FlatBufferBuilder builder, float z)
	{
		builder.AddFloat(2, z, 0.0);
	}

	public static void AddA(FlatBufferBuilder builder, float a)
	{
		builder.AddFloat(3, a, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPosA> EndIPosA(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPosA>(builder.EndTable());
	}

	public IPosAT UnPack()
	{
		IPosAT posAT = new IPosAT();
		UnPackTo(posAT);
		return posAT;
	}

	public void UnPackTo(IPosAT _o)
	{
		_o.X = X;
		_o.Y = Y;
		_o.Z = Z;
		_o.A = A;
		_o.NullMask = NullMask;
	}

	public static Offset<IPosA> Pack(FlatBufferBuilder builder, IPosAT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPosA(builder, _o.X, _o.Y, _o.Z, _o.A, _o.NullMask);
	}
}
