using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckChessWinner : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ChessboardId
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

	public ERenjuController Winner
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ERenjuController.Computer;
			}
			return (ERenjuController)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckChessWinner GetRootAsICheckChessWinner(ByteBuffer _bb)
	{
		return GetRootAsICheckChessWinner(_bb, default);
	}

	public static ICheckChessWinner GetRootAsICheckChessWinner(ByteBuffer _bb, ICheckChessWinner obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckChessWinner __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckChessWinner> CreateICheckChessWinner(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int ChessboardId = 0, ERenjuController Winner = ERenjuController.Computer)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddChessboardId(builder, ChessboardId);
		AddWinner(builder, Winner);
		AddType(builder, Type);
		return EndICheckChessWinner(builder);
	}

	public static void StartICheckChessWinner(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddChessboardId(FlatBufferBuilder builder, int chessboardId)
	{
		builder.AddInt(1, chessboardId, 0);
	}

	public static void AddWinner(FlatBufferBuilder builder, ERenjuController winner)
	{
		builder.AddByte(2, (byte)winner, (byte)0);
	}

	public static Offset<ICheckChessWinner> EndICheckChessWinner(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckChessWinner>(builder.EndTable());
	}

	public ICheckChessWinnerT UnPack()
	{
		ICheckChessWinnerT checkChessWinnerT = new ICheckChessWinnerT();
		UnPackTo(checkChessWinnerT);
		return checkChessWinnerT;
	}

	public void UnPackTo(ICheckChessWinnerT _o)
	{
		_o.Type = Type;
		_o.ChessboardId = ChessboardId;
		_o.Winner = Winner;
	}

	public static Offset<ICheckChessWinner> Pack(FlatBufferBuilder builder, ICheckChessWinnerT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckChessWinner(builder, _o.Type, _o.ChessboardId, _o.Winner);
	}
}
