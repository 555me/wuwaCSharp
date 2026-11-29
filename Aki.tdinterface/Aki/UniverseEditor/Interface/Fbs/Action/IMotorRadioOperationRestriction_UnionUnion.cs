using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorRadioOperationRestriction_UnionUnion
{
	public IMotorRadioOperationRestriction_Union Type { get; set; }

	public object Value { get; set; }

	public IMotorRadioOperationRestriction_UnionUnion()
	{
		Type = IMotorRadioOperationRestriction_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMotorRadioOperationRestrictionT AsIMotorRadioOperationRestriction()
	{
		return As<IMotorRadioOperationRestrictionT>();
	}

	public static IMotorRadioOperationRestriction_UnionUnion FromIMotorRadioOperationRestriction(IMotorRadioOperationRestrictionT _imotorradiooperationrestriction)
	{
		return new IMotorRadioOperationRestriction_UnionUnion
		{
			Type = IMotorRadioOperationRestriction_Union.IMotorRadioOperationRestriction,
			Value = _imotorradiooperationrestriction
		};
	}

	public IEnableAllMotorRadioOperationT AsIEnableAllMotorRadioOperation()
	{
		return As<IEnableAllMotorRadioOperationT>();
	}

	public static IMotorRadioOperationRestriction_UnionUnion FromIEnableAllMotorRadioOperation(IEnableAllMotorRadioOperationT _ienableallmotorradiooperation)
	{
		return new IMotorRadioOperationRestriction_UnionUnion
		{
			Type = IMotorRadioOperationRestriction_Union.IEnableAllMotorRadioOperation,
			Value = _ienableallmotorradiooperation
		};
	}

	public IDisableAllMotorRadioOperationT AsIDisableAllMotorRadioOperation()
	{
		return As<IDisableAllMotorRadioOperationT>();
	}

	public static IMotorRadioOperationRestriction_UnionUnion FromIDisableAllMotorRadioOperation(IDisableAllMotorRadioOperationT _idisableallmotorradiooperation)
	{
		return new IMotorRadioOperationRestriction_UnionUnion
		{
			Type = IMotorRadioOperationRestriction_Union.IDisableAllMotorRadioOperation,
			Value = _idisableallmotorradiooperation
		};
	}

	public IEnableInRangeMotorRadioOperationT AsIEnableInRangeMotorRadioOperation()
	{
		return As<IEnableInRangeMotorRadioOperationT>();
	}

	public static IMotorRadioOperationRestriction_UnionUnion FromIEnableInRangeMotorRadioOperation(IEnableInRangeMotorRadioOperationT _ienableinrangemotorradiooperation)
	{
		return new IMotorRadioOperationRestriction_UnionUnion
		{
			Type = IMotorRadioOperationRestriction_Union.IEnableInRangeMotorRadioOperation,
			Value = _ienableinrangemotorradiooperation
		};
	}

	public IDisableInRangeMotorRadioOperationT AsIDisableInRangeMotorRadioOperation()
	{
		return As<IDisableInRangeMotorRadioOperationT>();
	}

	public static IMotorRadioOperationRestriction_UnionUnion FromIDisableInRangeMotorRadioOperation(IDisableInRangeMotorRadioOperationT _idisableinrangemotorradiooperation)
	{
		return new IMotorRadioOperationRestriction_UnionUnion
		{
			Type = IMotorRadioOperationRestriction_Union.IDisableInRangeMotorRadioOperation,
			Value = _idisableinrangemotorradiooperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMotorRadioOperationRestriction_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMotorRadioOperationRestriction_Union.IMotorRadioOperationRestriction => IMotorRadioOperationRestriction.Pack(builder, _o.AsIMotorRadioOperationRestriction()).Value, 
			IMotorRadioOperationRestriction_Union.IEnableAllMotorRadioOperation => IEnableAllMotorRadioOperation.Pack(builder, _o.AsIEnableAllMotorRadioOperation()).Value, 
			IMotorRadioOperationRestriction_Union.IDisableAllMotorRadioOperation => IDisableAllMotorRadioOperation.Pack(builder, _o.AsIDisableAllMotorRadioOperation()).Value, 
			IMotorRadioOperationRestriction_Union.IEnableInRangeMotorRadioOperation => IEnableInRangeMotorRadioOperation.Pack(builder, _o.AsIEnableInRangeMotorRadioOperation()).Value, 
			IMotorRadioOperationRestriction_Union.IDisableInRangeMotorRadioOperation => IDisableInRangeMotorRadioOperation.Pack(builder, _o.AsIDisableInRangeMotorRadioOperation()).Value, 
			_ => 0, 
		};
	}
}
