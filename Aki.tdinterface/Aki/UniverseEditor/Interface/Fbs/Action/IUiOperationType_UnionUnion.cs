using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUiOperationType_UnionUnion
{
	public IUiOperationType_Union Type { get; set; }

	public object Value { get; set; }

	public IUiOperationType_UnionUnion()
	{
		Type = IUiOperationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUiOperationTypeT AsIUiOperationType()
	{
		return As<IUiOperationTypeT>();
	}

	public static IUiOperationType_UnionUnion FromIUiOperationType(IUiOperationTypeT _iuioperationtype)
	{
		return new IUiOperationType_UnionUnion
		{
			Type = IUiOperationType_Union.IUiOperationType,
			Value = _iuioperationtype
		};
	}

	public IEnableUiOperationT AsIEnableUiOperation()
	{
		return As<IEnableUiOperationT>();
	}

	public static IUiOperationType_UnionUnion FromIEnableUiOperation(IEnableUiOperationT _ienableuioperation)
	{
		return new IUiOperationType_UnionUnion
		{
			Type = IUiOperationType_Union.IEnableUiOperation,
			Value = _ienableuioperation
		};
	}

	public IDisableUiOperationT AsIDisableUiOperation()
	{
		return As<IDisableUiOperationT>();
	}

	public static IUiOperationType_UnionUnion FromIDisableUiOperation(IDisableUiOperationT _idisableuioperation)
	{
		return new IUiOperationType_UnionUnion
		{
			Type = IUiOperationType_Union.IDisableUiOperation,
			Value = _idisableuioperation
		};
	}

	public IEnableSectionalUiT AsIEnableSectionalUi()
	{
		return As<IEnableSectionalUiT>();
	}

	public static IUiOperationType_UnionUnion FromIEnableSectionalUi(IEnableSectionalUiT _ienablesectionalui)
	{
		return new IUiOperationType_UnionUnion
		{
			Type = IUiOperationType_Union.IEnableSectionalUi,
			Value = _ienablesectionalui
		};
	}

	public static int Pack(FlatBufferBuilder builder, IUiOperationType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IUiOperationType_Union.IUiOperationType => IUiOperationType.Pack(builder, _o.AsIUiOperationType()).Value, 
			IUiOperationType_Union.IEnableUiOperation => IEnableUiOperation.Pack(builder, _o.AsIEnableUiOperation()).Value, 
			IUiOperationType_Union.IDisableUiOperation => IDisableUiOperation.Pack(builder, _o.AsIDisableUiOperation()).Value, 
			IUiOperationType_Union.IEnableSectionalUi => IEnableSectionalUi.Pack(builder, _o.AsIEnableSectionalUi()).Value, 
			_ => 0, 
		};
	}
}
