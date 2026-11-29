using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IActivateAllCorrectPiece : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EJigsawCompleteCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EJigsawCompleteCondition.ActivateAllCorrectPiece;
			}
			return (EJigsawCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActivateAllCorrectPiece GetRootAsIActivateAllCorrectPiece(ByteBuffer _bb)
	{
		return GetRootAsIActivateAllCorrectPiece(_bb, default);
	}

	public static IActivateAllCorrectPiece GetRootAsIActivateAllCorrectPiece(ByteBuffer _bb, IActivateAllCorrectPiece obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActivateAllCorrectPiece __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActivateAllCorrectPiece> CreateIActivateAllCorrectPiece(FlatBufferBuilder builder, EJigsawCompleteCondition Type = EJigsawCompleteCondition.ActivateAllCorrectPiece)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIActivateAllCorrectPiece(builder);
	}

	public static void StartIActivateAllCorrectPiece(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EJigsawCompleteCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IActivateAllCorrectPiece> EndIActivateAllCorrectPiece(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActivateAllCorrectPiece>(builder.EndTable());
	}

	public IActivateAllCorrectPieceT UnPack()
	{
		IActivateAllCorrectPieceT activateAllCorrectPieceT = new IActivateAllCorrectPieceT();
		UnPackTo(activateAllCorrectPieceT);
		return activateAllCorrectPieceT;
	}

	public void UnPackTo(IActivateAllCorrectPieceT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IActivateAllCorrectPiece> Pack(FlatBufferBuilder builder, IActivateAllCorrectPieceT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActivateAllCorrectPiece(builder, _o.Type);
	}
}
