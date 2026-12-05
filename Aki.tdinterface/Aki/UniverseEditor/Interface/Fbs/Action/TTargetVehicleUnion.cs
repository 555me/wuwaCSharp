using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTargetVehicleUnion
{
	public TTargetVehicle Type { get; set; }

	public object Value { get; set; }

	public TTargetVehicleUnion()
	{
		Type = TTargetVehicle.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAppointedVehicleT AsIAppointedVehicle()
	{
		return As<IAppointedVehicleT>();
	}

	public static TTargetVehicleUnion FromIAppointedVehicle(IAppointedVehicleT _iappointedvehicle)
	{
		return new TTargetVehicleUnion
		{
			Type = TTargetVehicle.IAppointedVehicle,
			Value = _iappointedvehicle
		};
	}

	public ICurrentVehicleT AsICurrentVehicle()
	{
		return As<ICurrentVehicleT>();
	}

	public static TTargetVehicleUnion FromICurrentVehicle(ICurrentVehicleT _icurrentvehicle)
	{
		return new TTargetVehicleUnion
		{
			Type = TTargetVehicle.ICurrentVehicle,
			Value = _icurrentvehicle
		};
	}

	public IFishingBoatVehicleT AsIFishingBoatVehicle()
	{
		return As<IFishingBoatVehicleT>();
	}

	public static TTargetVehicleUnion FromIFishingBoatVehicle(IFishingBoatVehicleT _ifishingboatvehicle)
	{
		return new TTargetVehicleUnion
		{
			Type = TTargetVehicle.IFishingBoatVehicle,
			Value = _ifishingboatvehicle
		};
	}

	public ISelfVehicleT AsISelfVehicle()
	{
		return As<ISelfVehicleT>();
	}

	public static TTargetVehicleUnion FromISelfVehicle(ISelfVehicleT _iselfvehicle)
	{
		return new TTargetVehicleUnion
		{
			Type = TTargetVehicle.ISelfVehicle,
			Value = _iselfvehicle
		};
	}

	public ITriggeredVehicleT AsITriggeredVehicle()
	{
		return As<ITriggeredVehicleT>();
	}

	public static TTargetVehicleUnion FromITriggeredVehicle(ITriggeredVehicleT _itriggeredvehicle)
	{
		return new TTargetVehicleUnion
		{
			Type = TTargetVehicle.ITriggeredVehicle,
			Value = _itriggeredvehicle
		};
	}

	public IVehiclePlayerMotorT AsIVehiclePlayerMotor()
	{
		return As<IVehiclePlayerMotorT>();
	}

	public static TTargetVehicleUnion FromIVehiclePlayerMotor(IVehiclePlayerMotorT _ivehicleplayermotor)
	{
		return new TTargetVehicleUnion
		{
			Type = TTargetVehicle.IVehiclePlayerMotor,
			Value = _ivehicleplayermotor
		};
	}

	public IVehicleTeamT AsIVehicleTeam()
	{
		return As<IVehicleTeamT>();
	}

	public static TTargetVehicleUnion FromIVehicleTeam(IVehicleTeamT _ivehicleteam)
	{
		return new TTargetVehicleUnion
		{
			Type = TTargetVehicle.IVehicleTeam,
			Value = _ivehicleteam
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTargetVehicleUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTargetVehicle.IAppointedVehicle => IAppointedVehicle.Pack(builder, _o.AsIAppointedVehicle()).Value, 
			TTargetVehicle.ICurrentVehicle => ICurrentVehicle.Pack(builder, _o.AsICurrentVehicle()).Value, 
			TTargetVehicle.IFishingBoatVehicle => IFishingBoatVehicle.Pack(builder, _o.AsIFishingBoatVehicle()).Value, 
			TTargetVehicle.ISelfVehicle => ISelfVehicle.Pack(builder, _o.AsISelfVehicle()).Value, 
			TTargetVehicle.ITriggeredVehicle => ITriggeredVehicle.Pack(builder, _o.AsITriggeredVehicle()).Value, 
			TTargetVehicle.IVehiclePlayerMotor => IVehiclePlayerMotor.Pack(builder, _o.AsIVehiclePlayerMotor()).Value, 
			TTargetVehicle.IVehicleTeam => IVehicleTeam.Pack(builder, _o.AsIVehicleTeam()).Value, 
			_ => 0, 
		};
	}
}
