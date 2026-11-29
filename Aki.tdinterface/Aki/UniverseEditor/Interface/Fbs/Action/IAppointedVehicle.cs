using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAppointedVehicle : IFlatbufferObject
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

	public int VehicleId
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

	public static IAppointedVehicle GetRootAsIAppointedVehicle(ByteBuffer _bb)
	{
		return GetRootAsIAppointedVehicle(_bb, default);
	}

	public static IAppointedVehicle GetRootAsIAppointedVehicle(ByteBuffer _bb, IAppointedVehicle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAppointedVehicle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAppointedVehicle> CreateIAppointedVehicle(FlatBufferBuilder builder, ETargetVehicle Type = ETargetVehicle.Current, int VehicleId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddVehicleId(builder, VehicleId);
		AddType(builder, Type);
		return EndIAppointedVehicle(builder);
	}

	public static void StartIAppointedVehicle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetVehicle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVehicleId(FlatBufferBuilder builder, int vehicleId)
	{
		builder.AddInt(1, vehicleId, 0);
	}

	public static Offset<IAppointedVehicle> EndIAppointedVehicle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAppointedVehicle>(builder.EndTable());
	}

	public IAppointedVehicleT UnPack()
	{
		IAppointedVehicleT appointedVehicleT = new IAppointedVehicleT();
		UnPackTo(appointedVehicleT);
		return appointedVehicleT;
	}

	public void UnPackTo(IAppointedVehicleT _o)
	{
		_o.Type = Type;
		_o.VehicleId = VehicleId;
	}

	public static Offset<IAppointedVehicle> Pack(FlatBufferBuilder builder, IAppointedVehicleT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAppointedVehicle(builder, _o.Type, _o.VehicleId);
	}
}
