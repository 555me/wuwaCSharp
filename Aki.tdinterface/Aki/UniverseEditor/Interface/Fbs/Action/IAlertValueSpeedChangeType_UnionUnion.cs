using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAlertValueSpeedChangeType_UnionUnion
{
	public IAlertValueSpeedChangeType_Union Type { get; set; }

	public object Value { get; set; }

	public IAlertValueSpeedChangeType_UnionUnion()
	{
		Type = IAlertValueSpeedChangeType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAlertValueSpeedChangeTypeT AsIAlertValueSpeedChangeType()
	{
		return As<IAlertValueSpeedChangeTypeT>();
	}

	public static IAlertValueSpeedChangeType_UnionUnion FromIAlertValueSpeedChangeType(IAlertValueSpeedChangeTypeT _ialertvaluespeedchangetype)
	{
		return new IAlertValueSpeedChangeType_UnionUnion
		{
			Type = IAlertValueSpeedChangeType_Union.IAlertValueSpeedChangeType,
			Value = _ialertvaluespeedchangetype
		};
	}

	public IAddOrSubAlertValueChangeSpeedT AsIAddOrSubAlertValueChangeSpeed()
	{
		return As<IAddOrSubAlertValueChangeSpeedT>();
	}

	public static IAlertValueSpeedChangeType_UnionUnion FromIAddOrSubAlertValueChangeSpeed(IAddOrSubAlertValueChangeSpeedT _iaddorsubalertvaluechangespeed)
	{
		return new IAlertValueSpeedChangeType_UnionUnion
		{
			Type = IAlertValueSpeedChangeType_Union.IAddOrSubAlertValueChangeSpeed,
			Value = _iaddorsubalertvaluechangespeed
		};
	}

	public ICustomAlertValueChangeSpeedT AsICustomAlertValueChangeSpeed()
	{
		return As<ICustomAlertValueChangeSpeedT>();
	}

	public static IAlertValueSpeedChangeType_UnionUnion FromICustomAlertValueChangeSpeed(ICustomAlertValueChangeSpeedT _icustomalertvaluechangespeed)
	{
		return new IAlertValueSpeedChangeType_UnionUnion
		{
			Type = IAlertValueSpeedChangeType_Union.ICustomAlertValueChangeSpeed,
			Value = _icustomalertvaluechangespeed
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAlertValueSpeedChangeType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAlertValueSpeedChangeType_Union.IAlertValueSpeedChangeType => IAlertValueSpeedChangeType.Pack(builder, _o.AsIAlertValueSpeedChangeType()).Value, 
			IAlertValueSpeedChangeType_Union.IAddOrSubAlertValueChangeSpeed => IAddOrSubAlertValueChangeSpeed.Pack(builder, _o.AsIAddOrSubAlertValueChangeSpeed()).Value, 
			IAlertValueSpeedChangeType_Union.ICustomAlertValueChangeSpeed => ICustomAlertValueChangeSpeed.Pack(builder, _o.AsICustomAlertValueChangeSpeed()).Value, 
			_ => 0, 
		};
	}
}
