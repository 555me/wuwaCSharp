using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPosAndRot : IFlatbufferObject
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

	public float Roll
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Pitch
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IPosAndRot GetRootAsIPosAndRot(ByteBuffer _bb)
	{
		return GetRootAsIPosAndRot(_bb, default);
	}

	public static IPosAndRot GetRootAsIPosAndRot(ByteBuffer _bb, IPosAndRot obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPosAndRot __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPosAndRot> CreateIPosAndRot(FlatBufferBuilder builder, float X = 0f, float Y = 0f, float Z = 0f, float A = 0f, float Roll = 0f, float Pitch = 0f, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddPitch(builder, Pitch);
		AddRoll(builder, Roll);
		AddA(builder, A);
		AddZ(builder, Z);
		AddY(builder, Y);
		AddX(builder, X);
		AddNullMask(builder, NullMask);
		return EndIPosAndRot(builder);
	}

	public static void StartIPosAndRot(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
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

	public static void AddRoll(FlatBufferBuilder builder, float roll)
	{
		builder.AddFloat(4, roll, 0.0);
	}

	public static void AddPitch(FlatBufferBuilder builder, float pitch)
	{
		builder.AddFloat(5, pitch, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IPosAndRot> EndIPosAndRot(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPosAndRot>(builder.EndTable());
	}

	public IPosAndRotT UnPack()
	{
		IPosAndRotT posAndRotT = new IPosAndRotT();
		UnPackTo(posAndRotT);
		return posAndRotT;
	}

	public void UnPackTo(IPosAndRotT _o)
	{
		_o.X = X;
		_o.Y = Y;
		_o.Z = Z;
		_o.A = A;
		_o.Roll = Roll;
		_o.Pitch = Pitch;
		_o.NullMask = NullMask;
	}

	public static Offset<IPosAndRot> Pack(FlatBufferBuilder builder, IPosAndRotT _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPosAndRot(builder, _o.X, _o.Y, _o.Z, _o.A, _o.Roll, _o.Pitch, _o.NullMask);
	}
}
