using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSetGlobalTimeScaleUnion
{
	public TSetGlobalTimeScale Type { get; set; }

	public object Value { get; set; }

	public TSetGlobalTimeScaleUnion()
	{
		Type = TSetGlobalTimeScale.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICloseGlobalTimeScaleT AsICloseGlobalTimeScale()
	{
		return As<ICloseGlobalTimeScaleT>();
	}

	public static TSetGlobalTimeScaleUnion FromICloseGlobalTimeScale(ICloseGlobalTimeScaleT _icloseglobaltimescale)
	{
		return new TSetGlobalTimeScaleUnion
		{
			Type = TSetGlobalTimeScale.ICloseGlobalTimeScale,
			Value = _icloseglobaltimescale
		};
	}

	public IOpenGlobalTimeScaleT AsIOpenGlobalTimeScale()
	{
		return As<IOpenGlobalTimeScaleT>();
	}

	public static TSetGlobalTimeScaleUnion FromIOpenGlobalTimeScale(IOpenGlobalTimeScaleT _iopenglobaltimescale)
	{
		return new TSetGlobalTimeScaleUnion
		{
			Type = TSetGlobalTimeScale.IOpenGlobalTimeScale,
			Value = _iopenglobaltimescale
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSetGlobalTimeScaleUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSetGlobalTimeScale.ICloseGlobalTimeScale => ICloseGlobalTimeScale.Pack(builder, _o.AsICloseGlobalTimeScale()).Value, 
			TSetGlobalTimeScale.IOpenGlobalTimeScale => IOpenGlobalTimeScale.Pack(builder, _o.AsIOpenGlobalTimeScale()).Value, 
			_ => 0, 
		};
	}
}
