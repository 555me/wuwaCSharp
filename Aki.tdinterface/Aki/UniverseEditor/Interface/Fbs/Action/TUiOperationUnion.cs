using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TUiOperationUnion
{
	public TUiOperation Type { get; set; }

	public object Value { get; set; }

	public TUiOperationUnion()
	{
		Type = TUiOperation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableUiOperationT AsIDisableUiOperation()
	{
		return As<IDisableUiOperationT>();
	}

	public static TUiOperationUnion FromIDisableUiOperation(IDisableUiOperationT _idisableuioperation)
	{
		return new TUiOperationUnion
		{
			Type = TUiOperation.IDisableUiOperation,
			Value = _idisableuioperation
		};
	}

	public IEnableSectionalUiT AsIEnableSectionalUi()
	{
		return As<IEnableSectionalUiT>();
	}

	public static TUiOperationUnion FromIEnableSectionalUi(IEnableSectionalUiT _ienablesectionalui)
	{
		return new TUiOperationUnion
		{
			Type = TUiOperation.IEnableSectionalUi,
			Value = _ienablesectionalui
		};
	}

	public IEnableUiOperationT AsIEnableUiOperation()
	{
		return As<IEnableUiOperationT>();
	}

	public static TUiOperationUnion FromIEnableUiOperation(IEnableUiOperationT _ienableuioperation)
	{
		return new TUiOperationUnion
		{
			Type = TUiOperation.IEnableUiOperation,
			Value = _ienableuioperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TUiOperationUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TUiOperation.IDisableUiOperation => IDisableUiOperation.Pack(builder, _o.AsIDisableUiOperation()).Value, 
			TUiOperation.IEnableSectionalUi => IEnableSectionalUi.Pack(builder, _o.AsIEnableSectionalUi()).Value, 
			TUiOperation.IEnableUiOperation => IEnableUiOperation.Pack(builder, _o.AsIEnableUiOperation()).Value, 
			_ => 0, 
		};
	}
}
