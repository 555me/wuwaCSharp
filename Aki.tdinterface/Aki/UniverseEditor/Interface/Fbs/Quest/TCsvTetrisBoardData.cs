using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct TCsvTetrisBoardData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public ITetrisBoard? Data
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITetrisBoard).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TCsvTetrisBoardData GetRootAsTCsvTetrisBoardData(ByteBuffer _bb)
	{
		return GetRootAsTCsvTetrisBoardData(_bb, default);
	}

	public static TCsvTetrisBoardData GetRootAsTCsvTetrisBoardData(ByteBuffer _bb, TCsvTetrisBoardData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvTetrisBoardData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<TCsvTetrisBoardData> CreateTCsvTetrisBoardData(FlatBufferBuilder builder, int Id = 0, Offset<ITetrisBoard> DataOffset = default(Offset<ITetrisBoard>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddData(builder, DataOffset);
		AddId(builder, Id);
		return EndTCsvTetrisBoardData(builder);
	}

	public static void StartTCsvTetrisBoardData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddData(FlatBufferBuilder builder, Offset<ITetrisBoard> dataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dataOffset.Value, 0);
	}

	public static Offset<TCsvTetrisBoardData> EndTCsvTetrisBoardData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TCsvTetrisBoardData>(builder.EndTable());
	}

	public TCsvTetrisBoardDataT UnPack()
	{
		TCsvTetrisBoardDataT tCsvTetrisBoardDataT = new TCsvTetrisBoardDataT();
		UnPackTo(tCsvTetrisBoardDataT);
		return tCsvTetrisBoardDataT;
	}

	public void UnPackTo(TCsvTetrisBoardDataT _o)
	{
		_o.Id = Id;
		_o.Data = (Data.HasValue ? Data.Value.UnPack() : null);
	}

	public static Offset<TCsvTetrisBoardData> Pack(FlatBufferBuilder builder, TCsvTetrisBoardDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITetrisBoard> dataOffset = ((_o.Data == null) ? default(Offset<ITetrisBoard>) : ITetrisBoard.Pack(builder, _o.Data));
		return CreateTCsvTetrisBoardData(builder, _o.Id, dataOffset);
	}
}
