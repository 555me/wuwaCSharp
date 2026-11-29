using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConveyorBeltMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConveyorBeltMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConveyorBeltMoveType.FixSpeed;
			}
			return (EConveyorBeltMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConveyorBeltMove GetRootAsIConveyorBeltMove(ByteBuffer _bb)
	{
		return GetRootAsIConveyorBeltMove(_bb, default);
	}

	public static IConveyorBeltMove GetRootAsIConveyorBeltMove(ByteBuffer _bb, IConveyorBeltMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConveyorBeltMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConveyorBeltMove> CreateIConveyorBeltMove(FlatBufferBuilder builder, EConveyorBeltMoveType Type = EConveyorBeltMoveType.FixSpeed)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIConveyorBeltMove(builder);
	}

	public static void StartIConveyorBeltMove(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EConveyorBeltMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IConveyorBeltMove> EndIConveyorBeltMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConveyorBeltMove>(builder.EndTable());
	}

	public IConveyorBeltMoveT UnPack()
	{
		IConveyorBeltMoveT conveyorBeltMoveT = new IConveyorBeltMoveT();
		UnPackTo(conveyorBeltMoveT);
		return conveyorBeltMoveT;
	}

	public void UnPackTo(IConveyorBeltMoveT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IConveyorBeltMove> Pack(FlatBufferBuilder builder, IConveyorBeltMoveT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIConveyorBeltMove(builder, _o.Type);
	}
}
