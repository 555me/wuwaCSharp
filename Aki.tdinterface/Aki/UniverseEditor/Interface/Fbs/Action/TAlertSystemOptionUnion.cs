using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TAlertSystemOptionUnion
{
	public TAlertSystemOption Type { get; set; }

	public object Value { get; set; }

	public TAlertSystemOptionUnion()
	{
		Type = TAlertSystemOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnableAlertAreaT AsIEnableAlertArea()
	{
		return As<IEnableAlertAreaT>();
	}

	public static TAlertSystemOptionUnion FromIEnableAlertArea(IEnableAlertAreaT _ienablealertarea)
	{
		return new TAlertSystemOptionUnion
		{
			Type = TAlertSystemOption.IEnableAlertArea,
			Value = _ienablealertarea
		};
	}

	public IEnableAlertUiT AsIEnableAlertUi()
	{
		return As<IEnableAlertUiT>();
	}

	public static TAlertSystemOptionUnion FromIEnableAlertUi(IEnableAlertUiT _ienablealertui)
	{
		return new TAlertSystemOptionUnion
		{
			Type = TAlertSystemOption.IEnableAlertUi,
			Value = _ienablealertui
		};
	}

	public IModifyAlertValueT AsIModifyAlertValue()
	{
		return As<IModifyAlertValueT>();
	}

	public static TAlertSystemOptionUnion FromIModifyAlertValue(IModifyAlertValueT _imodifyalertvalue)
	{
		return new TAlertSystemOptionUnion
		{
			Type = TAlertSystemOption.IModifyAlertValue,
			Value = _imodifyalertvalue
		};
	}

	public ISetAlertUiVisibleT AsISetAlertUiVisible()
	{
		return As<ISetAlertUiVisibleT>();
	}

	public static TAlertSystemOptionUnion FromISetAlertUiVisible(ISetAlertUiVisibleT _isetalertuivisible)
	{
		return new TAlertSystemOptionUnion
		{
			Type = TAlertSystemOption.ISetAlertUiVisible,
			Value = _isetalertuivisible
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAlertSystemOptionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAlertSystemOption.IEnableAlertArea => IEnableAlertArea.Pack(builder, _o.AsIEnableAlertArea()).Value, 
			TAlertSystemOption.IEnableAlertUi => IEnableAlertUi.Pack(builder, _o.AsIEnableAlertUi()).Value, 
			TAlertSystemOption.IModifyAlertValue => IModifyAlertValue.Pack(builder, _o.AsIModifyAlertValue()).Value, 
			TAlertSystemOption.ISetAlertUiVisible => ISetAlertUiVisible.Pack(builder, _o.AsISetAlertUiVisible()).Value, 
			_ => 0, 
		};
	}
}
