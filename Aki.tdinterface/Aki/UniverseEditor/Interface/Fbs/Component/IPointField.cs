using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPointField : IFlatbufferObject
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

	public static IPointField GetRootAsIPointField(ByteBuffer _bb)
	{
		return GetRootAsIPointField(_bb, default);
	}

	public static IPointField GetRootAsIPointField(ByteBuffer _bb, IPointField obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPointField __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPointField> CreateIPointField(FlatBufferBuilder builder, EConveyorBeltFieldType Type = EConveyorBeltFieldType.DirectionalField)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPointField(builder);
	}

	public static void StartIPointField(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EConveyorBeltFieldType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPointField> EndIPointField(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPointField>(builder.EndTable());
	}

	public IPointFieldT UnPack()
	{
		IPointFieldT pointFieldT = new IPointFieldT();
		UnPackTo(pointFieldT);
		return pointFieldT;
	}

	public void UnPackTo(IPointFieldT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPointField> Pack(FlatBufferBuilder builder, IPointFieldT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPointField(builder, _o.Type);
	}
}
