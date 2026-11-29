using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISunSpiritGearPerformConfig_UnionUnion
{
	public ISunSpiritGearPerformConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ISunSpiritGearPerformConfig_UnionUnion()
	{
		Type = ISunSpiritGearPerformConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISunSpiritGearPerformConfigT AsISunSpiritGearPerformConfig()
	{
		return As<ISunSpiritGearPerformConfigT>();
	}

	public static ISunSpiritGearPerformConfig_UnionUnion FromISunSpiritGearPerformConfig(ISunSpiritGearPerformConfigT _isunspiritgearperformconfig)
	{
		return new ISunSpiritGearPerformConfig_UnionUnion
		{
			Type = ISunSpiritGearPerformConfig_Union.ISunSpiritGearPerformConfig,
			Value = _isunspiritgearperformconfig
		};
	}

	public ISunSpiritGearPerformToGearRelativePosT AsISunSpiritGearPerformToGearRelativePos()
	{
		return As<ISunSpiritGearPerformToGearRelativePosT>();
	}

	public static ISunSpiritGearPerformConfig_UnionUnion FromISunSpiritGearPerformToGearRelativePos(ISunSpiritGearPerformToGearRelativePosT _isunspiritgearperformtogearrelativepos)
	{
		return new ISunSpiritGearPerformConfig_UnionUnion
		{
			Type = ISunSpiritGearPerformConfig_Union.ISunSpiritGearPerformToGearRelativePos,
			Value = _isunspiritgearperformtogearrelativepos
		};
	}

	public ISunSpiritGearPerformScaleUpT AsISunSpiritGearPerformScaleUp()
	{
		return As<ISunSpiritGearPerformScaleUpT>();
	}

	public static ISunSpiritGearPerformConfig_UnionUnion FromISunSpiritGearPerformScaleUp(ISunSpiritGearPerformScaleUpT _isunspiritgearperformscaleup)
	{
		return new ISunSpiritGearPerformConfig_UnionUnion
		{
			Type = ISunSpiritGearPerformConfig_Union.ISunSpiritGearPerformScaleUp,
			Value = _isunspiritgearperformscaleup
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISunSpiritGearPerformConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISunSpiritGearPerformConfig_Union.ISunSpiritGearPerformConfig => ISunSpiritGearPerformConfig.Pack(builder, _o.AsISunSpiritGearPerformConfig()).Value, 
			ISunSpiritGearPerformConfig_Union.ISunSpiritGearPerformToGearRelativePos => ISunSpiritGearPerformToGearRelativePos.Pack(builder, _o.AsISunSpiritGearPerformToGearRelativePos()).Value, 
			ISunSpiritGearPerformConfig_Union.ISunSpiritGearPerformScaleUp => ISunSpiritGearPerformScaleUp.Pack(builder, _o.AsISunSpiritGearPerformScaleUp()).Value, 
			_ => 0, 
		};
	}
}
