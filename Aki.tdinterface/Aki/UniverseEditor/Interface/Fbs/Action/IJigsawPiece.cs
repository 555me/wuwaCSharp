using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IJigsawPiece : IFlatbufferObject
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

	public bool IsCorrect
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EJigsawPieceState InitState
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EJigsawPieceState.Disable;
			}
			return (EJigsawPieceState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IJigsawPiece GetRootAsIJigsawPiece(ByteBuffer _bb)
	{
		return GetRootAsIJigsawPiece(_bb, default);
	}

	public static IJigsawPiece GetRootAsIJigsawPiece(ByteBuffer _bb, IJigsawPiece obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IJigsawPiece __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IJigsawPiece> CreateIJigsawPiece(FlatBufferBuilder builder, Offset<IPieceIndex> IndexOffset = default(Offset<IPieceIndex>), bool Active = false, bool IsCorrect = false, EJigsawPieceState InitState = EJigsawPieceState.Disable)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddIndex(builder, IndexOffset);
		AddInitState(builder, InitState);
		AddIsCorrect(builder, IsCorrect);
		AddActive(builder, Active);
		return EndIJigsawPiece(builder);
	}

	public static void StartIJigsawPiece(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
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

	public static void AddIsCorrect(FlatBufferBuilder builder, bool isCorrect)
	{
		builder.AddBool(2, isCorrect, false);
	}

	public static void AddInitState(FlatBufferBuilder builder, EJigsawPieceState initState)
	{
		builder.AddByte(3, (byte)initState, (byte)0);
	}

	public static Offset<IJigsawPiece> EndIJigsawPiece(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IJigsawPiece>(builder.EndTable());
	}

	public IJigsawPieceT UnPack()
	{
		IJigsawPieceT jigsawPieceT = new IJigsawPieceT();
		UnPackTo(jigsawPieceT);
		return jigsawPieceT;
	}

	public void UnPackTo(IJigsawPieceT _o)
	{
		_o.Index = (Index.HasValue ? Index.Value.UnPack() : null);
		_o.Active = Active;
		_o.IsCorrect = IsCorrect;
		_o.InitState = InitState;
	}

	public static Offset<IJigsawPiece> Pack(FlatBufferBuilder builder, IJigsawPieceT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPieceIndex> indexOffset = ((_o.Index == null) ? default(Offset<IPieceIndex>) : IPieceIndex.Pack(builder, _o.Index));
		return CreateIJigsawPiece(builder, indexOffset, _o.Active, _o.IsCorrect, _o.InitState);
	}
}
