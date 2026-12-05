using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITetrisSingleIndexGrid : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Index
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

	public ITetrisSingleGrid? Value
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITetrisSingleGrid).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITetrisSingleIndexGrid GetRootAsITetrisSingleIndexGrid(ByteBuffer _bb)
	{
		return GetRootAsITetrisSingleIndexGrid(_bb, default);
	}

	public static ITetrisSingleIndexGrid GetRootAsITetrisSingleIndexGrid(ByteBuffer _bb, ITetrisSingleIndexGrid obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisSingleIndexGrid __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITetrisSingleIndexGrid> CreateITetrisSingleIndexGrid(FlatBufferBuilder builder, int Index = 0, Offset<ITetrisSingleGrid> ValueOffset = default(Offset<ITetrisSingleGrid>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValue(builder, ValueOffset);
		AddIndex(builder, Index);
		return EndITetrisSingleIndexGrid(builder);
	}

	public static void StartITetrisSingleIndexGrid(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIndex(FlatBufferBuilder builder, int index)
	{
		builder.AddInt(0, index, 0);
	}

	public static void AddValue(FlatBufferBuilder builder, Offset<ITetrisSingleGrid> valueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, valueOffset.Value, 0);
	}

	public static Offset<ITetrisSingleIndexGrid> EndITetrisSingleIndexGrid(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisSingleIndexGrid>(builder.EndTable());
	}

	public ITetrisSingleIndexGridT UnPack()
	{
		ITetrisSingleIndexGridT tetrisSingleIndexGridT = new ITetrisSingleIndexGridT();
		UnPackTo(tetrisSingleIndexGridT);
		return tetrisSingleIndexGridT;
	}

	public void UnPackTo(ITetrisSingleIndexGridT _o)
	{
		_o.Index = Index;
		_o.Value = (Value.HasValue ? Value.Value.UnPack() : null);
	}

	public static Offset<ITetrisSingleIndexGrid> Pack(FlatBufferBuilder builder, ITetrisSingleIndexGridT _o)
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
		Offset<ITetrisSingleGrid> valueOffset = ((_o.Value == null) ? default(Offset<ITetrisSingleGrid>) : ITetrisSingleGrid.Pack(builder, _o.Value));
		return CreateITetrisSingleIndexGrid(builder, _o.Index, valueOffset);
	}
}
