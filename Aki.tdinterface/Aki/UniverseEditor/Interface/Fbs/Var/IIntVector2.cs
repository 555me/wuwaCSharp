using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IIntVector2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int X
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

	public int Y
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

	public static IIntVector2 GetRootAsIIntVector2(ByteBuffer _bb)
	{
		return GetRootAsIIntVector2(_bb, default);
	}

	public static IIntVector2 GetRootAsIIntVector2(ByteBuffer _bb, IIntVector2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IIntVector2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IIntVector2> CreateIIntVector2(FlatBufferBuilder builder, int X = 0, int Y = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddY(builder, Y);
		AddX(builder, X);
		AddNullMask(builder, NullMask);
		return EndIIntVector2(builder);
	}

	public static void StartIIntVector2(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddX(FlatBufferBuilder builder, int x)
	{
		builder.AddInt(0, x, 0);
	}

	public static void AddY(FlatBufferBuilder builder, int y)
	{
		builder.AddInt(1, y, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IIntVector2> EndIIntVector2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IIntVector2>(builder.EndTable());
	}

	public IIntVector2T UnPack()
	{
		IIntVector2T intVector2T = new IIntVector2T();
		UnPackTo(intVector2T);
		return intVector2T;
	}

	public void UnPackTo(IIntVector2T _o)
	{
		_o.X = X;
		_o.Y = Y;
		_o.NullMask = NullMask;
	}

	public static Offset<IIntVector2> Pack(FlatBufferBuilder builder, IIntVector2T _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIIntVector2(builder, _o.X, _o.Y, _o.NullMask);
	}
}
