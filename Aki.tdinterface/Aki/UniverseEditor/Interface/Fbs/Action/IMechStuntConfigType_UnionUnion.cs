using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMechStuntConfigType_UnionUnion
{
	public IMechStuntConfigType_Union Type { get; set; }

	public object Value { get; set; }

	public IMechStuntConfigType_UnionUnion()
	{
		Type = IMechStuntConfigType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMechStuntConfigTypeT AsIMechStuntConfigType()
	{
		return As<IMechStuntConfigTypeT>();
	}

	public static IMechStuntConfigType_UnionUnion FromIMechStuntConfigType(IMechStuntConfigTypeT _imechstuntconfigtype)
	{
		return new IMechStuntConfigType_UnionUnion
		{
			Type = IMechStuntConfigType_Union.IMechStuntConfigType,
			Value = _imechstuntconfigtype
		};
	}

	public IMechStuntDiveT AsIMechStuntDive()
	{
		return As<IMechStuntDiveT>();
	}

	public static IMechStuntConfigType_UnionUnion FromIMechStuntDive(IMechStuntDiveT _imechstuntdive)
	{
		return new IMechStuntConfigType_UnionUnion
		{
			Type = IMechStuntConfigType_Union.IMechStuntDive,
			Value = _imechstuntdive
		};
	}

	public IMechStuntClimbFlyT AsIMechStuntClimbFly()
	{
		return As<IMechStuntClimbFlyT>();
	}

	public static IMechStuntConfigType_UnionUnion FromIMechStuntClimbFly(IMechStuntClimbFlyT _imechstuntclimbfly)
	{
		return new IMechStuntConfigType_UnionUnion
		{
			Type = IMechStuntConfigType_Union.IMechStuntClimbFly,
			Value = _imechstuntclimbfly
		};
	}

	public IMechStuntLevelFlyT AsIMechStuntLevelFly()
	{
		return As<IMechStuntLevelFlyT>();
	}

	public static IMechStuntConfigType_UnionUnion FromIMechStuntLevelFly(IMechStuntLevelFlyT _imechstuntlevelfly)
	{
		return new IMechStuntConfigType_UnionUnion
		{
			Type = IMechStuntConfigType_Union.IMechStuntLevelFly,
			Value = _imechstuntlevelfly
		};
	}

	public IMechStuntHighSpeedT AsIMechStuntHighSpeed()
	{
		return As<IMechStuntHighSpeedT>();
	}

	public static IMechStuntConfigType_UnionUnion FromIMechStuntHighSpeed(IMechStuntHighSpeedT _imechstunthighspeed)
	{
		return new IMechStuntConfigType_UnionUnion
		{
			Type = IMechStuntConfigType_Union.IMechStuntHighSpeed,
			Value = _imechstunthighspeed
		};
	}

	public IMechStuntWaterT AsIMechStuntWater()
	{
		return As<IMechStuntWaterT>();
	}

	public static IMechStuntConfigType_UnionUnion FromIMechStuntWater(IMechStuntWaterT _imechstuntwater)
	{
		return new IMechStuntConfigType_UnionUnion
		{
			Type = IMechStuntConfigType_Union.IMechStuntWater,
			Value = _imechstuntwater
		};
	}

	public IMechStuntBurrowT AsIMechStuntBurrow()
	{
		return As<IMechStuntBurrowT>();
	}

	public static IMechStuntConfigType_UnionUnion FromIMechStuntBurrow(IMechStuntBurrowT _imechstuntburrow)
	{
		return new IMechStuntConfigType_UnionUnion
		{
			Type = IMechStuntConfigType_Union.IMechStuntBurrow,
			Value = _imechstuntburrow
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMechStuntConfigType_UnionUnion _o)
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
			IMechStuntConfigType_Union.IMechStuntConfigType => IMechStuntConfigType.Pack(builder, _o.AsIMechStuntConfigType()).Value, 
			IMechStuntConfigType_Union.IMechStuntDive => IMechStuntDive.Pack(builder, _o.AsIMechStuntDive()).Value, 
			IMechStuntConfigType_Union.IMechStuntClimbFly => IMechStuntClimbFly.Pack(builder, _o.AsIMechStuntClimbFly()).Value, 
			IMechStuntConfigType_Union.IMechStuntLevelFly => IMechStuntLevelFly.Pack(builder, _o.AsIMechStuntLevelFly()).Value, 
			IMechStuntConfigType_Union.IMechStuntHighSpeed => IMechStuntHighSpeed.Pack(builder, _o.AsIMechStuntHighSpeed()).Value, 
			IMechStuntConfigType_Union.IMechStuntWater => IMechStuntWater.Pack(builder, _o.AsIMechStuntWater()).Value, 
			IMechStuntConfigType_Union.IMechStuntBurrow => IMechStuntBurrow.Pack(builder, _o.AsIMechStuntBurrow()).Value, 
			_ => 0, 
		};
	}
}
