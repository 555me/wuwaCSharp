using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConveyorBeltField : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConveyorBeltFieldType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConveyorBeltFieldType.DirectionalField;
			}
			return (EConveyorBeltFieldType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConveyorBeltField GetRootAsIConveyorBeltField(ByteBuffer _bb)
	{
		return GetRootAsIConveyorBeltField(_bb, default);
	}

	public static IConveyorBeltField GetRootAsIConveyorBeltField(ByteBuffer _bb, IConveyorBeltField obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConveyorBeltField __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConveyorBeltField> CreateIConveyorBeltField(FlatBufferBuilder builder, EConveyorBeltFieldType Type = EConveyorBeltFieldType.DirectionalField)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIConveyorBeltField(builder);
	}

	public static void StartIConveyorBeltField(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EConveyorBeltFieldType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IConveyorBeltField> EndIConveyorBeltField(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConveyorBeltField>(builder.EndTable());
	}

	public IConveyorBeltFieldT UnPack()
	{
		IConveyorBeltFieldT conveyorBeltFieldT = new IConveyorBeltFieldT();
		UnPackTo(conveyorBeltFieldT);
		return conveyorBeltFieldT;
	}

	public void UnPackTo(IConveyorBeltFieldT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IConveyorBeltField> Pack(FlatBufferBuilder builder, IConveyorBeltFieldT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIConveyorBeltField(builder, _o.Type);
	}
}
