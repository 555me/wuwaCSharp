using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TMotorRadioOperationRestrictionUnion
{
	public TMotorRadioOperationRestriction Type { get; set; }

	public object Value { get; set; }

	public TMotorRadioOperationRestrictionUnion()
	{
		Type = TMotorRadioOperationRestriction.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableAllMotorRadioOperationT AsIDisableAllMotorRadioOperation()
	{
		return As<IDisableAllMotorRadioOperationT>();
	}

	public static TMotorRadioOperationRestrictionUnion FromIDisableAllMotorRadioOperation(IDisableAllMotorRadioOperationT _idisableallmotorradiooperation)
	{
		return new TMotorRadioOperationRestrictionUnion
		{
			Type = TMotorRadioOperationRestriction.IDisableAllMotorRadioOperation,
			Value = _idisableallmotorradiooperation
		};
	}

	public IDisableInRangeMotorRadioOperationT AsIDisableInRangeMotorRadioOperation()
	{
		return As<IDisableInRangeMotorRadioOperationT>();
	}

	public static TMotorRadioOperationRestrictionUnion FromIDisableInRangeMotorRadioOperation(IDisableInRangeMotorRadioOperationT _idisableinrangemotorradiooperation)
	{
		return new TMotorRadioOperationRestrictionUnion
		{
			Type = TMotorRadioOperationRestriction.IDisableInRangeMotorRadioOperation,
			Value = _idisableinrangemotorradiooperation
		};
	}

	public IEnableAllMotorRadioOperationT AsIEnableAllMotorRadioOperation()
	{
		return As<IEnableAllMotorRadioOperationT>();
	}

	public static TMotorRadioOperationRestrictionUnion FromIEnableAllMotorRadioOperation(IEnableAllMotorRadioOperationT _ienableallmotorradiooperation)
	{
		return new TMotorRadioOperationRestrictionUnion
		{
			Type = TMotorRadioOperationRestriction.IEnableAllMotorRadioOperation,
			Value = _ienableallmotorradiooperation
		};
	}

	public IEnableInRangeMotorRadioOperationT AsIEnableInRangeMotorRadioOperation()
	{
		return As<IEnableInRangeMotorRadioOperationT>();
	}

	public static TMotorRadioOperationRestrictionUnion FromIEnableInRangeMotorRadioOperation(IEnableInRangeMotorRadioOperationT _ienableinrangemotorradiooperation)
	{
		return new TMotorRadioOperationRestrictionUnion
		{
			Type = TMotorRadioOperationRestriction.IEnableInRangeMotorRadioOperation,
			Value = _ienableinrangemotorradiooperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMotorRadioOperationRestrictionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMotorRadioOperationRestriction.IDisableAllMotorRadioOperation => IDisableAllMotorRadioOperation.Pack(builder, _o.AsIDisableAllMotorRadioOperation()).Value, 
			TMotorRadioOperationRestriction.IDisableInRangeMotorRadioOperation => IDisableInRangeMotorRadioOperation.Pack(builder, _o.AsIDisableInRangeMotorRadioOperation()).Value, 
			TMotorRadioOperationRestriction.IEnableAllMotorRadioOperation => IEnableAllMotorRadioOperation.Pack(builder, _o.AsIEnableAllMotorRadioOperation()).Value, 
			TMotorRadioOperationRestriction.IEnableInRangeMotorRadioOperation => IEnableInRangeMotorRadioOperation.Pack(builder, _o.AsIEnableInRangeMotorRadioOperation()).Value, 
			_ => 0, 
		};
	}
}
