using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TSunSpiritGearPerformConfigUnion
{
	public TSunSpiritGearPerformConfig Type { get; set; }

	public object Value { get; set; }

	public TSunSpiritGearPerformConfigUnion()
	{
		Type = TSunSpiritGearPerformConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISunSpiritGearPerformScaleUpT AsISunSpiritGearPerformScaleUp()
	{
		return As<ISunSpiritGearPerformScaleUpT>();
	}

	public static TSunSpiritGearPerformConfigUnion FromISunSpiritGearPerformScaleUp(ISunSpiritGearPerformScaleUpT _isunspiritgearperformscaleup)
	{
		return new TSunSpiritGearPerformConfigUnion
		{
			Type = TSunSpiritGearPerformConfig.ISunSpiritGearPerformScaleUp,
			Value = _isunspiritgearperformscaleup
		};
	}

	public ISunSpiritGearPerformToGearRelativePosT AsISunSpiritGearPerformToGearRelativePos()
	{
		return As<ISunSpiritGearPerformToGearRelativePosT>();
	}

	public static TSunSpiritGearPerformConfigUnion FromISunSpiritGearPerformToGearRelativePos(ISunSpiritGearPerformToGearRelativePosT _isunspiritgearperformtogearrelativepos)
	{
		return new TSunSpiritGearPerformConfigUnion
		{
			Type = TSunSpiritGearPerformConfig.ISunSpiritGearPerformToGearRelativePos,
			Value = _isunspiritgearperformtogearrelativepos
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSunSpiritGearPerformConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSunSpiritGearPerformConfig.ISunSpiritGearPerformScaleUp => ISunSpiritGearPerformScaleUp.Pack(builder, _o.AsISunSpiritGearPerformScaleUp()).Value, 
			TSunSpiritGearPerformConfig.ISunSpiritGearPerformToGearRelativePos => ISunSpiritGearPerformToGearRelativePos.Pack(builder, _o.AsISunSpiritGearPerformToGearRelativePos()).Value, 
			_ => 0, 
		};
	}
}
