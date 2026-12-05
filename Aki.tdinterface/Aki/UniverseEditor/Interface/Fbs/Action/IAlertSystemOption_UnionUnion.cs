using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAlertSystemOption_UnionUnion
{
	public IAlertSystemOption_Union Type { get; set; }

	public object Value { get; set; }

	public IAlertSystemOption_UnionUnion()
	{
		Type = IAlertSystemOption_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAlertSystemOptionT AsIAlertSystemOption()
	{
		return As<IAlertSystemOptionT>();
	}

	public static IAlertSystemOption_UnionUnion FromIAlertSystemOption(IAlertSystemOptionT _ialertsystemoption)
	{
		return new IAlertSystemOption_UnionUnion
		{
			Type = IAlertSystemOption_Union.IAlertSystemOption,
			Value = _ialertsystemoption
		};
	}

	public IEnableAlertAreaT AsIEnableAlertArea()
	{
		return As<IEnableAlertAreaT>();
	}

	public static IAlertSystemOption_UnionUnion FromIEnableAlertArea(IEnableAlertAreaT _ienablealertarea)
	{
		return new IAlertSystemOption_UnionUnion
		{
			Type = IAlertSystemOption_Union.IEnableAlertArea,
			Value = _ienablealertarea
		};
	}

	public IModifyAlertValueT AsIModifyAlertValue()
	{
		return As<IModifyAlertValueT>();
	}

	public static IAlertSystemOption_UnionUnion FromIModifyAlertValue(IModifyAlertValueT _imodifyalertvalue)
	{
		return new IAlertSystemOption_UnionUnion
		{
			Type = IAlertSystemOption_Union.IModifyAlertValue,
			Value = _imodifyalertvalue
		};
	}

	public IEnableAlertUiT AsIEnableAlertUi()
	{
		return As<IEnableAlertUiT>();
	}

	public static IAlertSystemOption_UnionUnion FromIEnableAlertUi(IEnableAlertUiT _ienablealertui)
	{
		return new IAlertSystemOption_UnionUnion
		{
			Type = IAlertSystemOption_Union.IEnableAlertUi,
			Value = _ienablealertui
		};
	}

	public ISetAlertUiVisibleT AsISetAlertUiVisible()
	{
		return As<ISetAlertUiVisibleT>();
	}

	public static IAlertSystemOption_UnionUnion FromISetAlertUiVisible(ISetAlertUiVisibleT _isetalertuivisible)
	{
		return new IAlertSystemOption_UnionUnion
		{
			Type = IAlertSystemOption_Union.ISetAlertUiVisible,
			Value = _isetalertuivisible
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAlertSystemOption_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAlertSystemOption_Union.IAlertSystemOption => IAlertSystemOption.Pack(builder, _o.AsIAlertSystemOption()).Value, 
			IAlertSystemOption_Union.IEnableAlertArea => IEnableAlertArea.Pack(builder, _o.AsIEnableAlertArea()).Value, 
			IAlertSystemOption_Union.IModifyAlertValue => IModifyAlertValue.Pack(builder, _o.AsIModifyAlertValue()).Value, 
			IAlertSystemOption_Union.IEnableAlertUi => IEnableAlertUi.Pack(builder, _o.AsIEnableAlertUi()).Value, 
			IAlertSystemOption_Union.ISetAlertUiVisible => ISetAlertUiVisible.Pack(builder, _o.AsISetAlertUiVisible()).Value, 
			_ => 0, 
		};
	}
}
