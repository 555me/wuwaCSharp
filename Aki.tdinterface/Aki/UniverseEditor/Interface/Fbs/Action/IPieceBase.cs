using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPieceBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPieceIndex? Index
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPieceIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool Active
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPieceBase GetRootAsIPieceBase(ByteBuffer _bb)
	{
		return GetRootAsIPieceBase(_bb, default);
	}

	public static IPieceBase GetRootAsIPieceBase(ByteBuffer _bb, IPieceBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPieceBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPieceBase> CreateIPieceBase(FlatBufferBuilder builder, Offset<IPieceIndex> IndexOffset = default(Offset<IPieceIndex>), bool Active = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIndex(builder, IndexOffset);
		AddActive(builder, Active);
		return EndIPieceBase(builder);
	}

	public static void StartIPieceBase(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIndex(FlatBufferBuilder builder, Offset<IPieceIndex> indexOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, indexOffset.Value, 0);
	}

	public static void AddActive(FlatBufferBuilder builder, bool active)
	{
		builder.AddBool(1, active, false);
	}

	public static Offset<IPieceBase> EndIPieceBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPieceBase>(builder.EndTable());
	}

	public IPieceBaseT UnPack()
	{
		IPieceBaseT pieceBaseT = new IPieceBaseT();
		UnPackTo(pieceBaseT);
		return pieceBaseT;
	}

	public void UnPackTo(IPieceBaseT _o)
	{
		_o.Index = (Index.HasValue ? Index.Value.UnPack() : null);
		_o.Active = Active;
	}

	public static Offset<IPieceBase> Pack(FlatBufferBuilder builder, IPieceBaseT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPieceIndex> indexOffset = ((_o.Index == null) ? default(Offset<IPieceIndex>) : IPieceIndex.Pack(builder, _o.Index));
		return CreateIPieceBase(builder, indexOffset, _o.Active);
	}
}
