using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsUsingVehicle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleConditionType.UsingVehicle;
			}
			return (EVehicleConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetVehicle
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

	public EVehicleSeat Seat
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EVehicleSeat.Seat0;
			}
			return (EVehicleSeat)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public bool CheckIsBeingUsed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ICheckIsUsingVehicle GetRootAsICheckIsUsingVehicle(ByteBuffer _bb)
	{
		return GetRootAsICheckIsUsingVehicle(_bb, default);
	}

	public static ICheckIsUsingVehicle GetRootAsICheckIsUsingVehicle(ByteBuffer _bb, ICheckIsUsingVehicle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsUsingVehicle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsUsingVehicle> CreateICheckIsUsingVehicle(FlatBufferBuilder builder, EVehicleConditionType Type = EVehicleConditionType.UsingVehicle, int TargetVehicle = 0, EVehicleSeat Seat = EVehicleSeat.Seat0, bool CheckIsBeingUsed = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTargetVehicle(builder, TargetVehicle);
		AddSeat(builder, Seat);
		AddNullMask(builder, NullMask);
		AddCheckIsBeingUsed(builder, CheckIsBeingUsed);
		AddType(builder, Type);
		return EndICheckIsUsingVehicle(builder);
	}

	public static void StartICheckIsUsingVehicle(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetVehicle(FlatBufferBuilder builder, int targetVehicle)
	{
		builder.AddInt(1, targetVehicle, 0);
	}

	public static void AddSeat(FlatBufferBuilder builder, EVehicleSeat seat)
	{
		builder.AddUshort(2, (ushort)seat, (ushort)0);
	}

	public static void AddCheckIsBeingUsed(FlatBufferBuilder builder, bool checkIsBeingUsed)
	{
		builder.AddBool(3, checkIsBeingUsed, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICheckIsUsingVehicle> EndICheckIsUsingVehicle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsUsingVehicle>(builder.EndTable());
	}

	public ICheckIsUsingVehicleT UnPack()
	{
		ICheckIsUsingVehicleT checkIsUsingVehicleT = new ICheckIsUsingVehicleT();
		UnPackTo(checkIsUsingVehicleT);
		return checkIsUsingVehicleT;
	}

	public void UnPackTo(ICheckIsUsingVehicleT _o)
	{
		_o.Type = Type;
		_o.TargetVehicle = TargetVehicle;
		_o.Seat = Seat;
		_o.CheckIsBeingUsed = CheckIsBeingUsed;
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckIsUsingVehicle> Pack(FlatBufferBuilder builder, ICheckIsUsingVehicleT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsUsingVehicle(builder, _o.Type, _o.TargetVehicle, _o.Seat, _o.CheckIsBeingUsed, _o.NullMask);
	}
}
