using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetMotorSpeedType_UnionUnion
{
	public ISetMotorSpeedType_Union Type { get; set; }

	public object Value { get; set; }

	public ISetMotorSpeedType_UnionUnion()
	{
		Type = ISetMotorSpeedType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetMotorSpeedTypeT AsISetMotorSpeedType()
	{
		return As<ISetMotorSpeedTypeT>();
	}

	public static ISetMotorSpeedType_UnionUnion FromISetMotorSpeedType(ISetMotorSpeedTypeT _isetmotorspeedtype)
	{
		return new ISetMotorSpeedType_UnionUnion
		{
			Type = ISetMotorSpeedType_Union.ISetMotorSpeedType,
			Value = _isetmotorspeedtype
		};
	}

	public ISetMotorSpeedTargetSpeedT AsISetMotorSpeedTargetSpeed()
	{
		return As<ISetMotorSpeedTargetSpeedT>();
	}

	public static ISetMotorSpeedType_UnionUnion FromISetMotorSpeedTargetSpeed(ISetMotorSpeedTargetSpeedT _isetmotorspeedtargetspeed)
	{
		return new ISetMotorSpeedType_UnionUnion
		{
			Type = ISetMotorSpeedType_Union.ISetMotorSpeedTargetSpeed,
			Value = _isetmotorspeedtargetspeed
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetMotorSpeedType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetMotorSpeedType_Union.ISetMotorSpeedType => ISetMotorSpeedType.Pack(builder, _o.AsISetMotorSpeedType()).Value, 
			ISetMotorSpeedType_Union.ISetMotorSpeedTargetSpeed => ISetMotorSpeedTargetSpeed.Pack(builder, _o.AsISetMotorSpeedTargetSpeed()).Value, 
			_ => 0, 
		};
	}
}
