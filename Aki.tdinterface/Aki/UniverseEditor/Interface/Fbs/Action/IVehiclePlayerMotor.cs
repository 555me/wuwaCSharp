using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehiclePlayerMotor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetVehicle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetVehicle.Current;
			}
			return (ETargetVehicle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SummonPositionEntityId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehiclePlayerMotor GetRootAsIVehiclePlayerMotor(ByteBuffer _bb)
	{
		return GetRootAsIVehiclePlayerMotor(_bb, default);
	}

	public static IVehiclePlayerMotor GetRootAsIVehiclePlayerMotor(ByteBuffer _bb, IVehiclePlayerMotor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehiclePlayerMotor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehiclePlayerMotor> CreateIVehiclePlayerMotor(FlatBufferBuilder builder, ETargetVehicle Type = ETargetVehicle.Current, int SummonPositionEntityId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSummonPositionEntityId(builder, SummonPositionEntityId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVehiclePlayerMotor(builder);
	}

	public static void StartIVehiclePlayerMotor(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetVehicle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSummonPositionEntityId(FlatBufferBuilder builder, int summonPositionEntityId)
	{
		builder.AddInt(1, summonPositionEntityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IVehiclePlayerMotor> EndIVehiclePlayerMotor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehiclePlayerMotor>(builder.EndTable());
	}

	public IVehiclePlayerMotorT UnPack()
	{
		IVehiclePlayerMotorT vehiclePlayerMotorT = new IVehiclePlayerMotorT();
		UnPackTo(vehiclePlayerMotorT);
		return vehiclePlayerMotorT;
	}

	public void UnPackTo(IVehiclePlayerMotorT _o)
	{
		_o.Type = Type;
		_o.SummonPositionEntityId = SummonPositionEntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<IVehiclePlayerMotor> Pack(FlatBufferBuilder builder, IVehiclePlayerMotorT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVehiclePlayerMotor(builder, _o.Type, _o.SummonPositionEntityId, _o.NullMask);
	}
}
