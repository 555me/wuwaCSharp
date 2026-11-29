using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IVectorInfo : IFlatbufferObject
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

	public static IVectorInfo GetRootAsIVectorInfo(ByteBuffer _bb)
	{
		return GetRootAsIVectorInfo(_bb, default);
	}

	public static IVectorInfo GetRootAsIVectorInfo(ByteBuffer _bb, IVectorInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVectorInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVectorInfo> CreateIVectorInfo(FlatBufferBuilder builder, float X = 0f, float Y = 0f, float Z = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddZ(builder, Z);
		AddY(builder, Y);
		AddX(builder, X);
		AddNullMask(builder, NullMask);
		return EndIVectorInfo(builder);
	}

	public static void StartIVectorInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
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

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVectorInfo> EndIVectorInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVectorInfo>(builder.EndTable());
	}

	public IVectorInfoT UnPack()
	{
		IVectorInfoT vectorInfoT = new IVectorInfoT();
		UnPackTo(vectorInfoT);
		return vectorInfoT;
	}

	public void UnPackTo(IVectorInfoT _o)
	{
		_o.X = X;
		_o.Y = Y;
		_o.Z = Z;
		_o.NullMask = NullMask;
	}

	public static Offset<IVectorInfo> Pack(FlatBufferBuilder builder, IVectorInfoT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVectorInfo(builder, _o.X, _o.Y, _o.Z, _o.NullMask);
	}
}
