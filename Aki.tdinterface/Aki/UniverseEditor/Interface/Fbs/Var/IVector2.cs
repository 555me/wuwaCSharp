using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IVector2 : IFlatbufferObject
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IVector2 GetRootAsIVector2(ByteBuffer _bb)
	{
		return GetRootAsIVector2(_bb, default);
	}

	public static IVector2 GetRootAsIVector2(ByteBuffer _bb, IVector2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVector2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVector2> CreateIVector2(FlatBufferBuilder builder, float X = 0f, float Y = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddY(builder, Y);
		AddX(builder, X);
		AddNullMask(builder, NullMask);
		return EndIVector2(builder);
	}

	public static void StartIVector2(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddX(FlatBufferBuilder builder, float x)
	{
		builder.AddFloat(0, x, 0.0);
	}

	public static void AddY(FlatBufferBuilder builder, float y)
	{
		builder.AddFloat(1, y, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IVector2> EndIVector2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVector2>(builder.EndTable());
	}

	public IVector2T UnPack()
	{
		IVector2T vector2T = new IVector2T();
		UnPackTo(vector2T);
		return vector2T;
	}

	public void UnPackTo(IVector2T _o)
	{
		_o.X = X;
		_o.Y = Y;
		_o.NullMask = NullMask;
	}

	public static Offset<IVector2> Pack(FlatBufferBuilder builder, IVector2T _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVector2(builder, _o.X, _o.Y, _o.NullMask);
	}
}
