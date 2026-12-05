using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITetrisSingleGrid : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITetrisSingleBlock? Block
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITetrisSingleBlock).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITetrisSingleGrid GetRootAsITetrisSingleGrid(ByteBuffer _bb)
	{
		return GetRootAsITetrisSingleGrid(_bb, default);
	}

	public static ITetrisSingleGrid GetRootAsITetrisSingleGrid(ByteBuffer _bb, ITetrisSingleGrid obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisSingleGrid __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITetrisSingleGrid> CreateITetrisSingleGrid(FlatBufferBuilder builder, Offset<ITetrisSingleBlock> BlockOffset = default(Offset<ITetrisSingleBlock>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddBlock(builder, BlockOffset);
		return EndITetrisSingleGrid(builder);
	}

	public static void StartITetrisSingleGrid(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddBlock(FlatBufferBuilder builder, Offset<ITetrisSingleBlock> blockOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, blockOffset.Value, 0);
	}

	public static Offset<ITetrisSingleGrid> EndITetrisSingleGrid(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisSingleGrid>(builder.EndTable());
	}

	public ITetrisSingleGridT UnPack()
	{
		ITetrisSingleGridT tetrisSingleGridT = new ITetrisSingleGridT();
		UnPackTo(tetrisSingleGridT);
		return tetrisSingleGridT;
	}

	public void UnPackTo(ITetrisSingleGridT _o)
	{
		_o.Block = (Block.HasValue ? Block.Value.UnPack() : null);
	}

	public static Offset<ITetrisSingleGrid> Pack(FlatBufferBuilder builder, ITetrisSingleGridT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITetrisSingleBlock> blockOffset = ((_o.Block == null) ? default(Offset<ITetrisSingleBlock>) : ITetrisSingleBlock.Pack(builder, _o.Block));
		return CreateITetrisSingleGrid(builder, blockOffset);
	}
}
