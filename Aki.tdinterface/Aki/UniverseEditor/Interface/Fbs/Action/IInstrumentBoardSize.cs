using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInstrumentBoardSize : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInstrumentBoardSize GetRootAsIInstrumentBoardSize(ByteBuffer _bb)
	{
		return GetRootAsIInstrumentBoardSize(_bb, default);
	}

	public static IInstrumentBoardSize GetRootAsIInstrumentBoardSize(ByteBuffer _bb, IInstrumentBoardSize obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInstrumentBoardSize __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInstrumentBoardSize> CreateIInstrumentBoardSize(FlatBufferBuilder builder, int X = 0, int Y = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddY(builder, Y);
		AddX(builder, X);
		return EndIInstrumentBoardSize(builder);
	}

	public static void StartIInstrumentBoardSize(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddX(FlatBufferBuilder builder, int x)
	{
		builder.AddInt(0, x, 0);
	}

	public static void AddY(FlatBufferBuilder builder, int y)
	{
		builder.AddInt(1, y, 0);
	}

	public static Offset<IInstrumentBoardSize> EndIInstrumentBoardSize(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInstrumentBoardSize>(builder.EndTable());
	}

	public IInstrumentBoardSizeT UnPack()
	{
		IInstrumentBoardSizeT instrumentBoardSizeT = new IInstrumentBoardSizeT();
		UnPackTo(instrumentBoardSizeT);
		return instrumentBoardSizeT;
	}

	public void UnPackTo(IInstrumentBoardSizeT _o)
	{
		_o.X = X;
		_o.Y = Y;
	}

	public static Offset<IInstrumentBoardSize> Pack(FlatBufferBuilder builder, IInstrumentBoardSizeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInstrumentBoardSize(builder, _o.X, _o.Y);
	}
}
