using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITargetVehicle_UnionUnion
{
	public ITargetVehicle_Union Type { get; set; }

	public object Value { get; set; }

	public ITargetVehicle_UnionUnion()
	{
		Type = ITargetVehicle_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITargetVehicleT AsITargetVehicle()
	{
		return As<ITargetVehicleT>();
	}

	public static ITargetVehicle_UnionUnion FromITargetVehicle(ITargetVehicleT _itargetvehicle)
	{
		return new ITargetVehicle_UnionUnion
		{
			Type = ITargetVehicle_Union.ITargetVehicle,
			Value = _itargetvehicle
		};
	}

	public ICurrentVehicleT AsICurrentVehicle()
	{
		return As<ICurrentVehicleT>();
	}

	public static ITargetVehicle_UnionUnion FromICurrentVehicle(ICurrentVehicleT _icurrentvehicle)
	{
		return new ITargetVehicle_UnionUnion
		{
			Type = ITargetVehicle_Union.ICurrentVehicle,
			Value = _icurrentvehicle
		};
	}

	public ISelfVehicleT AsISelfVehicle()
	{
		return As<ISelfVehicleT>();
	}

	public static ITargetVehicle_UnionUnion FromISelfVehicle(ISelfVehicleT _iselfvehicle)
	{
		return new ITargetVehicle_UnionUnion
		{
			Type = ITargetVehicle_Union.ISelfVehicle,
			Value = _iselfvehicle
		};
	}

	public IAppointedVehicleT AsIAppointedVehicle()
	{
		return As<IAppointedVehicleT>();
	}

	public static ITargetVehicle_UnionUnion FromIAppointedVehicle(IAppointedVehicleT _iappointedvehicle)
	{
		return new ITargetVehicle_UnionUnion
		{
			Type = ITargetVehicle_Union.IAppointedVehicle,
			Value = _iappointedvehicle
		};
	}

	public ITriggeredVehicleT AsITriggeredVehicle()
	{
		return As<ITriggeredVehicleT>();
	}

	public static ITargetVehicle_UnionUnion FromITriggeredVehicle(ITriggeredVehicleT _itriggeredvehicle)
	{
		return new ITargetVehicle_UnionUnion
		{
			Type = ITargetVehicle_Union.ITriggeredVehicle,
			Value = _itriggeredvehicle
		};
	}

	public IFishingBoatVehicleT AsIFishingBoatVehicle()
	{
		return As<IFishingBoatVehicleT>();
	}

	public static ITargetVehicle_UnionUnion FromIFishingBoatVehicle(IFishingBoatVehicleT _ifishingboatvehicle)
	{
		return new ITargetVehicle_UnionUnion
		{
			Type = ITargetVehicle_Union.IFishingBoatVehicle,
			Value = _ifishingboatvehicle
		};
	}

	public IVehicleTeamT AsIVehicleTeam()
	{
		return As<IVehicleTeamT>();
	}

	public static ITargetVehicle_UnionUnion FromIVehicleTeam(IVehicleTeamT _ivehicleteam)
	{
		return new ITargetVehicle_UnionUnion
		{
			Type = ITargetVehicle_Union.IVehicleTeam,
			Value = _ivehicleteam
		};
	}

	public IVehiclePlayerMotorT AsIVehiclePlayerMotor()
	{
		return As<IVehiclePlayerMotorT>();
	}

	public static ITargetVehicle_UnionUnion FromIVehiclePlayerMotor(IVehiclePlayerMotorT _ivehicleplayermotor)
	{
		return new ITargetVehicle_UnionUnion
		{
			Type = ITargetVehicle_Union.IVehiclePlayerMotor,
			Value = _ivehicleplayermotor
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITargetVehicle_UnionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITargetVehicle_Union.ITargetVehicle => ITargetVehicle.Pack(builder, _o.AsITargetVehicle()).Value, 
			ITargetVehicle_Union.ICurrentVehicle => ICurrentVehicle.Pack(builder, _o.AsICurrentVehicle()).Value, 
			ITargetVehicle_Union.ISelfVehicle => ISelfVehicle.Pack(builder, _o.AsISelfVehicle()).Value, 
			ITargetVehicle_Union.IAppointedVehicle => IAppointedVehicle.Pack(builder, _o.AsIAppointedVehicle()).Value, 
			ITargetVehicle_Union.ITriggeredVehicle => ITriggeredVehicle.Pack(builder, _o.AsITriggeredVehicle()).Value, 
			ITargetVehicle_Union.IFishingBoatVehicle => IFishingBoatVehicle.Pack(builder, _o.AsIFishingBoatVehicle()).Value, 
			ITargetVehicle_Union.IVehicleTeam => IVehicleTeam.Pack(builder, _o.AsIVehicleTeam()).Value, 
			ITargetVehicle_Union.IVehiclePlayerMotor => IVehiclePlayerMotor.Pack(builder, _o.AsIVehiclePlayerMotor()).Value, 
			_ => 0, 
		};
	}
}
