using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFixSpeed : IFlatbufferObject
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

	public int Speed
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

	public static IFixSpeed GetRootAsIFixSpeed(ByteBuffer _bb)
	{
		return GetRootAsIFixSpeed(_bb, default);
	}

	public static IFixSpeed GetRootAsIFixSpeed(ByteBuffer _bb, IFixSpeed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixSpeed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixSpeed> CreateIFixSpeed(FlatBufferBuilder builder, EConveyorBeltMoveType Type = EConveyorBeltMoveType.FixSpeed, int Speed = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpeed(builder, Speed);
		AddType(builder, Type);
		return EndIFixSpeed(builder);
	}

	public static void StartIFixSpeed(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EConveyorBeltMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpeed(FlatBufferBuilder builder, int speed)
	{
		builder.AddInt(1, speed, 0);
	}

	public static Offset<IFixSpeed> EndIFixSpeed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixSpeed>(builder.EndTable());
	}

	public IFixSpeedT UnPack()
	{
		IFixSpeedT fixSpeedT = new IFixSpeedT();
		UnPackTo(fixSpeedT);
		return fixSpeedT;
	}

	public void UnPackTo(IFixSpeedT _o)
	{
		_o.Type = Type;
		_o.Speed = Speed;
	}

	public static Offset<IFixSpeed> Pack(FlatBufferBuilder builder, IFixSpeedT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFixSpeed(builder, _o.Type, _o.Speed);
	}
}
