using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TCommonEventTypeUnion
{
	public TCommonEventType Type { get; set; }

	public object Value { get; set; }

	public TCommonEventTypeUnion()
	{
		Type = TCommonEventType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonEventEntityStateChangeT AsICommonEventEntityStateChange()
	{
		return As<ICommonEventEntityStateChangeT>();
	}

	public static TCommonEventTypeUnion FromICommonEventEntityStateChange(ICommonEventEntityStateChangeT _icommonevententitystatechange)
	{
		return new TCommonEventTypeUnion
		{
			Type = TCommonEventType.ICommonEventEntityStateChange,
			Value = _icommonevententitystatechange
		};
	}

	public ICommonEventVarValueChangeT AsICommonEventVarValueChange()
	{
		return As<ICommonEventVarValueChangeT>();
	}

	public static TCommonEventTypeUnion FromICommonEventVarValueChange(ICommonEventVarValueChangeT _icommoneventvarvaluechange)
	{
		return new TCommonEventTypeUnion
		{
			Type = TCommonEventType.ICommonEventVarValueChange,
			Value = _icommoneventvarvaluechange
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCommonEventTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCommonEventType.ICommonEventEntityStateChange => ICommonEventEntityStateChange.Pack(builder, _o.AsICommonEventEntityStateChange()).Value, 
			TCommonEventType.ICommonEventVarValueChange => ICommonEventVarValueChange.Pack(builder, _o.AsICommonEventVarValueChange()).Value, 
			_ => 0, 
		};
	}
}
