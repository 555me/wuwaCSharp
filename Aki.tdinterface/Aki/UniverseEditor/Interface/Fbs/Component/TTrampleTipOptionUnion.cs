using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TTrampleTipOptionUnion
{
	public TTrampleTipOption Type { get; set; }

	public object Value { get; set; }

	public TTrampleTipOptionUnion()
	{
		Type = TTrampleTipOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICountDownTextTipT AsICountDownTextTip()
	{
		return As<ICountDownTextTipT>();
	}

	public static TTrampleTipOptionUnion FromICountDownTextTip(ICountDownTextTipT _icountdowntexttip)
	{
		return new TTrampleTipOptionUnion
		{
			Type = TTrampleTipOption.ICountDownTextTip,
			Value = _icountdowntexttip
		};
	}

	public IMechaTrackCountDownTipT AsIMechaTrackCountDownTip()
	{
		return As<IMechaTrackCountDownTipT>();
	}

	public static TTrampleTipOptionUnion FromIMechaTrackCountDownTip(IMechaTrackCountDownTipT _imechatrackcountdowntip)
	{
		return new TTrampleTipOptionUnion
		{
			Type = TTrampleTipOption.IMechaTrackCountDownTip,
			Value = _imechatrackcountdowntip
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTrampleTipOptionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTrampleTipOption.ICountDownTextTip => ICountDownTextTip.Pack(builder, _o.AsICountDownTextTip()).Value, 
			TTrampleTipOption.IMechaTrackCountDownTip => IMechaTrackCountDownTip.Pack(builder, _o.AsIMechaTrackCountDownTip()).Value, 
			_ => 0, 
		};
	}
}
