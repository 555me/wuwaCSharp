using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TMechStuntConfigUnion
{
	public TMechStuntConfig Type { get; set; }

	public object Value { get; set; }

	public TMechStuntConfigUnion()
	{
		Type = TMechStuntConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMechStuntBurrowT AsIMechStuntBurrow()
	{
		return As<IMechStuntBurrowT>();
	}

	public static TMechStuntConfigUnion FromIMechStuntBurrow(IMechStuntBurrowT _imechstuntburrow)
	{
		return new TMechStuntConfigUnion
		{
			Type = TMechStuntConfig.IMechStuntBurrow,
			Value = _imechstuntburrow
		};
	}

	public IMechStuntClimbFlyT AsIMechStuntClimbFly()
	{
		return As<IMechStuntClimbFlyT>();
	}

	public static TMechStuntConfigUnion FromIMechStuntClimbFly(IMechStuntClimbFlyT _imechstuntclimbfly)
	{
		return new TMechStuntConfigUnion
		{
			Type = TMechStuntConfig.IMechStuntClimbFly,
			Value = _imechstuntclimbfly
		};
	}

	public IMechStuntDiveT AsIMechStuntDive()
	{
		return As<IMechStuntDiveT>();
	}

	public static TMechStuntConfigUnion FromIMechStuntDive(IMechStuntDiveT _imechstuntdive)
	{
		return new TMechStuntConfigUnion
		{
			Type = TMechStuntConfig.IMechStuntDive,
			Value = _imechstuntdive
		};
	}

	public IMechStuntHighSpeedT AsIMechStuntHighSpeed()
	{
		return As<IMechStuntHighSpeedT>();
	}

	public static TMechStuntConfigUnion FromIMechStuntHighSpeed(IMechStuntHighSpeedT _imechstunthighspeed)
	{
		return new TMechStuntConfigUnion
		{
			Type = TMechStuntConfig.IMechStuntHighSpeed,
			Value = _imechstunthighspeed
		};
	}

	public IMechStuntLevelFlyT AsIMechStuntLevelFly()
	{
		return As<IMechStuntLevelFlyT>();
	}

	public static TMechStuntConfigUnion FromIMechStuntLevelFly(IMechStuntLevelFlyT _imechstuntlevelfly)
	{
		return new TMechStuntConfigUnion
		{
			Type = TMechStuntConfig.IMechStuntLevelFly,
			Value = _imechstuntlevelfly
		};
	}

	public IMechStuntWaterT AsIMechStuntWater()
	{
		return As<IMechStuntWaterT>();
	}

	public static TMechStuntConfigUnion FromIMechStuntWater(IMechStuntWaterT _imechstuntwater)
	{
		return new TMechStuntConfigUnion
		{
			Type = TMechStuntConfig.IMechStuntWater,
			Value = _imechstuntwater
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMechStuntConfigUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMechStuntConfig.IMechStuntBurrow => IMechStuntBurrow.Pack(builder, _o.AsIMechStuntBurrow()).Value, 
			TMechStuntConfig.IMechStuntClimbFly => IMechStuntClimbFly.Pack(builder, _o.AsIMechStuntClimbFly()).Value, 
			TMechStuntConfig.IMechStuntDive => IMechStuntDive.Pack(builder, _o.AsIMechStuntDive()).Value, 
			TMechStuntConfig.IMechStuntHighSpeed => IMechStuntHighSpeed.Pack(builder, _o.AsIMechStuntHighSpeed()).Value, 
			TMechStuntConfig.IMechStuntLevelFly => IMechStuntLevelFly.Pack(builder, _o.AsIMechStuntLevelFly()).Value, 
			TMechStuntConfig.IMechStuntWater => IMechStuntWater.Pack(builder, _o.AsIMechStuntWater()).Value, 
			_ => 0, 
		};
	}
}
