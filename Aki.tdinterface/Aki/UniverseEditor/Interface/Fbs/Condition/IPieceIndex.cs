using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPieceIndex : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RowIndex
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

	public int ColumnIndex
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

	public static IPieceIndex GetRootAsIPieceIndex(ByteBuffer _bb)
	{
		return GetRootAsIPieceIndex(_bb, default);
	}

	public static IPieceIndex GetRootAsIPieceIndex(ByteBuffer _bb, IPieceIndex obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPieceIndex __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPieceIndex> CreateIPieceIndex(FlatBufferBuilder builder, int RowIndex = 0, int ColumnIndex = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddColumnIndex(builder, ColumnIndex);
		AddRowIndex(builder, RowIndex);
		return EndIPieceIndex(builder);
	}

	public static void StartIPieceIndex(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRowIndex(FlatBufferBuilder builder, int rowIndex)
	{
		builder.AddInt(0, rowIndex, 0);
	}

	public static void AddColumnIndex(FlatBufferBuilder builder, int columnIndex)
	{
		builder.AddInt(1, columnIndex, 0);
	}

	public static Offset<IPieceIndex> EndIPieceIndex(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPieceIndex>(builder.EndTable());
	}

	public IPieceIndexT UnPack()
	{
		IPieceIndexT pieceIndexT = new IPieceIndexT();
		UnPackTo(pieceIndexT);
		return pieceIndexT;
	}

	public void UnPackTo(IPieceIndexT _o)
	{
		_o.RowIndex = RowIndex;
		_o.ColumnIndex = ColumnIndex;
	}

	public static Offset<IPieceIndex> Pack(FlatBufferBuilder builder, IPieceIndexT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPieceIndex(builder, _o.RowIndex, _o.ColumnIndex);
	}
}
