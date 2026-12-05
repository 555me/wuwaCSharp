using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVehiclePassengerConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PassengerNpc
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

	public int Seat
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

	public static IVehiclePassengerConfig GetRootAsIVehiclePassengerConfig(ByteBuffer _bb)
	{
		return GetRootAsIVehiclePassengerConfig(_bb, default);
	}

	public static IVehiclePassengerConfig GetRootAsIVehiclePassengerConfig(ByteBuffer _bb, IVehiclePassengerConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehiclePassengerConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehiclePassengerConfig> CreateIVehiclePassengerConfig(FlatBufferBuilder builder, int PassengerNpc = 0, int Seat = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSeat(builder, Seat);
		AddPassengerNpc(builder, PassengerNpc);
		return EndIVehiclePassengerConfig(builder);
	}

	public static void StartIVehiclePassengerConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPassengerNpc(FlatBufferBuilder builder, int passengerNpc)
	{
		builder.AddInt(0, passengerNpc, 0);
	}

	public static void AddSeat(FlatBufferBuilder builder, int seat)
	{
		builder.AddInt(1, seat, 0);
	}

	public static Offset<IVehiclePassengerConfig> EndIVehiclePassengerConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehiclePassengerConfig>(builder.EndTable());
	}

	public IVehiclePassengerConfigT UnPack()
	{
		IVehiclePassengerConfigT vehiclePassengerConfigT = new IVehiclePassengerConfigT();
		UnPackTo(vehiclePassengerConfigT);
		return vehiclePassengerConfigT;
	}

	public void UnPackTo(IVehiclePassengerConfigT _o)
	{
		_o.PassengerNpc = PassengerNpc;
		_o.Seat = Seat;
	}

	public static Offset<IVehiclePassengerConfig> Pack(FlatBufferBuilder builder, IVehiclePassengerConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVehiclePassengerConfig(builder, _o.PassengerNpc, _o.Seat);
	}
}
