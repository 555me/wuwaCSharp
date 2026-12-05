using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TAlertValueChangeSpeedUnion
{
	public TAlertValueChangeSpeed Type { get; set; }

	public object Value { get; set; }

	public TAlertValueChangeSpeedUnion()
	{
		Type = TAlertValueChangeSpeed.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAddOrSubAlertValueChangeSpeedT AsIAddOrSubAlertValueChangeSpeed()
	{
		return As<IAddOrSubAlertValueChangeSpeedT>();
	}

	public static TAlertValueChangeSpeedUnion FromIAddOrSubAlertValueChangeSpeed(IAddOrSubAlertValueChangeSpeedT _iaddorsubalertvaluechangespeed)
	{
		return new TAlertValueChangeSpeedUnion
		{
			Type = TAlertValueChangeSpeed.IAddOrSubAlertValueChangeSpeed,
			Value = _iaddorsubalertvaluechangespeed
		};
	}

	public ICustomAlertValueChangeSpeedT AsICustomAlertValueChangeSpeed()
	{
		return As<ICustomAlertValueChangeSpeedT>();
	}

	public static TAlertValueChangeSpeedUnion FromICustomAlertValueChangeSpeed(ICustomAlertValueChangeSpeedT _icustomalertvaluechangespeed)
	{
		return new TAlertValueChangeSpeedUnion
		{
			Type = TAlertValueChangeSpeed.ICustomAlertValueChangeSpeed,
			Value = _icustomalertvaluechangespeed
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAlertValueChangeSpeedUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAlertValueChangeSpeed.IAddOrSubAlertValueChangeSpeed => IAddOrSubAlertValueChangeSpeed.Pack(builder, _o.AsIAddOrSubAlertValueChangeSpeed()).Value, 
			TAlertValueChangeSpeed.ICustomAlertValueChangeSpeed => ICustomAlertValueChangeSpeed.Pack(builder, _o.AsICustomAlertValueChangeSpeed()).Value, 
			_ => 0, 
		};
	}
}
