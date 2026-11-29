using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleEnter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVehicleEnteringTarget EnteringTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TVehicleEnteringTarget.NONE;
			}
			return (TVehicleEnteringTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetVehicle VehicleTargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTargetVehicle.NONE;
			}
			return (TTargetVehicle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVehicleSeat Seat
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EVehicleSeat.Seat0;
			}
			return (EVehicleSeat)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public bool ForceExitLastVehicle
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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

	public static IVehicleEnter GetRootAsIVehicleEnter(ByteBuffer _bb)
	{
		return GetRootAsIVehicleEnter(_bb, default);
	}

	public static IVehicleEnter GetRootAsIVehicleEnter(ByteBuffer _bb, IVehicleEnter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleEnter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EnteringTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVehicleEnteringNpcTarget EnteringTargetAsIVehicleEnteringNpcTarget()
	{
		return this.EnteringTarget<IVehicleEnteringNpcTarget>().Value;
	}

	public IVehicleEnteringPlayerTarget EnteringTargetAsIVehicleEnteringPlayerTarget()
	{
		return this.EnteringTarget<IVehicleEnteringPlayerTarget>().Value;
	}

	public TTable? VehicleTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAppointedVehicle VehicleTargetAsIAppointedVehicle()
	{
		return this.VehicleTarget<IAppointedVehicle>().Value;
	}

	public ICurrentVehicle VehicleTargetAsICurrentVehicle()
	{
		return this.VehicleTarget<ICurrentVehicle>().Value;
	}

	public IFishingBoatVehicle VehicleTargetAsIFishingBoatVehicle()
	{
		return this.VehicleTarget<IFishingBoatVehicle>().Value;
	}

	public ISelfVehicle VehicleTargetAsISelfVehicle()
	{
		return this.VehicleTarget<ISelfVehicle>().Value;
	}

	public ITriggeredVehicle VehicleTargetAsITriggeredVehicle()
	{
		return this.VehicleTarget<ITriggeredVehicle>().Value;
	}

	public IVehiclePlayerMotor VehicleTargetAsIVehiclePlayerMotor()
	{
		return this.VehicleTarget<IVehiclePlayerMotor>().Value;
	}

	public IVehicleTeam VehicleTargetAsIVehicleTeam()
	{
		return this.VehicleTarget<IVehicleTeam>().Value;
	}

	public static Offset<IVehicleEnter> CreateIVehicleEnter(FlatBufferBuilder builder, TVehicleEnteringTarget EnteringTarget_type = TVehicleEnteringTarget.NONE, int EnteringTargetOffset = 0, TTargetVehicle VehicleTarget_type = TTargetVehicle.NONE, int VehicleTargetOffset = 0, EVehicleSeat Seat = EVehicleSeat.Seat0, bool ForceExitLastVehicle = false, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddVehicleTarget(builder, VehicleTargetOffset);
		AddEnteringTarget(builder, EnteringTargetOffset);
		AddSeat(builder, Seat);
		AddNullMask(builder, NullMask);
		AddForceExitLastVehicle(builder, ForceExitLastVehicle);
		AddVehicleTargetType(builder, VehicleTarget_type);
		AddEnteringTargetType(builder, EnteringTarget_type);
		return EndIVehicleEnter(builder);
	}

	public static void StartIVehicleEnter(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddEnteringTargetType(FlatBufferBuilder builder, TVehicleEnteringTarget enteringTargetType)
	{
		builder.AddByte(0, (byte)enteringTargetType, (byte)0);
	}

	public static void AddEnteringTarget(FlatBufferBuilder builder, int enteringTargetOffset)
	{
		builder.AddOffset(1, enteringTargetOffset, 0);
	}

	public static void AddVehicleTargetType(FlatBufferBuilder builder, TTargetVehicle vehicleTargetType)
	{
		builder.AddByte(2, (byte)vehicleTargetType, (byte)0);
	}

	public static void AddVehicleTarget(FlatBufferBuilder builder, int vehicleTargetOffset)
	{
		builder.AddOffset(3, vehicleTargetOffset, 0);
	}

	public static void AddSeat(FlatBufferBuilder builder, EVehicleSeat seat)
	{
		builder.AddUshort(4, (ushort)seat, (ushort)0);
	}

	public static void AddForceExitLastVehicle(FlatBufferBuilder builder, bool forceExitLastVehicle)
	{
		builder.AddBool(5, forceExitLastVehicle, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IVehicleEnter> EndIVehicleEnter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleEnter>(builder.EndTable());
	}

	public IVehicleEnterT UnPack()
	{
		IVehicleEnterT vehicleEnterT = new IVehicleEnterT();
		UnPackTo(vehicleEnterT);
		return vehicleEnterT;
	}

	public void UnPackTo(IVehicleEnterT _o)
	{
		_o.EnteringTarget = new TVehicleEnteringTargetUnion();
		_o.EnteringTarget.Type = EnteringTargetType;
		switch (EnteringTargetType)
		{
		case TVehicleEnteringTarget.IVehicleEnteringNpcTarget:
			_o.EnteringTarget.Value = (this.EnteringTarget<IVehicleEnteringNpcTarget>().HasValue ? this.EnteringTarget<IVehicleEnteringNpcTarget>().Value.UnPack() : null);
			break;
		case TVehicleEnteringTarget.IVehicleEnteringPlayerTarget:
			_o.EnteringTarget.Value = (this.EnteringTarget<IVehicleEnteringPlayerTarget>().HasValue ? this.EnteringTarget<IVehicleEnteringPlayerTarget>().Value.UnPack() : null);
			break;
		}
		_o.VehicleTarget = new TTargetVehicleUnion();
		_o.VehicleTarget.Type = VehicleTargetType;
		switch (VehicleTargetType)
		{
		case TTargetVehicle.IAppointedVehicle:
			_o.VehicleTarget.Value = (this.VehicleTarget<IAppointedVehicle>().HasValue ? this.VehicleTarget<IAppointedVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.ICurrentVehicle:
			_o.VehicleTarget.Value = (this.VehicleTarget<ICurrentVehicle>().HasValue ? this.VehicleTarget<ICurrentVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.IFishingBoatVehicle:
			_o.VehicleTarget.Value = (this.VehicleTarget<IFishingBoatVehicle>().HasValue ? this.VehicleTarget<IFishingBoatVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.ISelfVehicle:
			_o.VehicleTarget.Value = (this.VehicleTarget<ISelfVehicle>().HasValue ? this.VehicleTarget<ISelfVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.ITriggeredVehicle:
			_o.VehicleTarget.Value = (this.VehicleTarget<ITriggeredVehicle>().HasValue ? this.VehicleTarget<ITriggeredVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.IVehiclePlayerMotor:
			_o.VehicleTarget.Value = (this.VehicleTarget<IVehiclePlayerMotor>().HasValue ? this.VehicleTarget<IVehiclePlayerMotor>().Value.UnPack() : null);
			break;
		case TTargetVehicle.IVehicleTeam:
			_o.VehicleTarget.Value = (this.VehicleTarget<IVehicleTeam>().HasValue ? this.VehicleTarget<IVehicleTeam>().Value.UnPack() : null);
			break;
		}
		_o.Seat = Seat;
		_o.ForceExitLastVehicle = ForceExitLastVehicle;
		_o.NullMask = NullMask;
	}

	public static Offset<IVehicleEnter> Pack(FlatBufferBuilder builder, IVehicleEnterT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVehicleEnteringTarget enteringTarget_type = ((_o.EnteringTarget != null) ? _o.EnteringTarget.Type : TVehicleEnteringTarget.NONE);
		int enteringTargetOffset = ((_o.EnteringTarget != null) ? TVehicleEnteringTargetUnion.Pack(builder, _o.EnteringTarget) : 0);
		TTargetVehicle vehicleTarget_type = ((_o.VehicleTarget != null) ? _o.VehicleTarget.Type : TTargetVehicle.NONE);
		int vehicleTargetOffset = ((_o.VehicleTarget != null) ? TTargetVehicleUnion.Pack(builder, _o.VehicleTarget) : 0);
		return CreateIVehicleEnter(builder, enteringTarget_type, enteringTargetOffset, vehicleTarget_type, vehicleTargetOffset, _o.Seat, _o.ForceExitLastVehicle, _o.NullMask);
	}
}
