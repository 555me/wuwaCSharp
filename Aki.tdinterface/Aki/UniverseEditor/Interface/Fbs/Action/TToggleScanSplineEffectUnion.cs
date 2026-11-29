using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TToggleScanSplineEffectUnion
{
	public TToggleScanSplineEffect Type { get; set; }

	public object Value { get; set; }

	public TToggleScanSplineEffectUnion()
	{
		Type = TToggleScanSplineEffect.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICloseTraceSplineT AsICloseTraceSpline()
	{
		return As<ICloseTraceSplineT>();
	}

	public static TToggleScanSplineEffectUnion FromICloseTraceSpline(ICloseTraceSplineT _iclosetracespline)
	{
		return new TToggleScanSplineEffectUnion
		{
			Type = TToggleScanSplineEffect.ICloseTraceSpline,
			Value = _iclosetracespline
		};
	}

	public IOpenTraceSplineT AsIOpenTraceSpline()
	{
		return As<IOpenTraceSplineT>();
	}

	public static TToggleScanSplineEffectUnion FromIOpenTraceSpline(IOpenTraceSplineT _iopentracespline)
	{
		return new TToggleScanSplineEffectUnion
		{
			Type = TToggleScanSplineEffect.IOpenTraceSpline,
			Value = _iopentracespline
		};
	}

	public static int Pack(FlatBufferBuilder builder, TToggleScanSplineEffectUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TToggleScanSplineEffect.ICloseTraceSpline => ICloseTraceSpline.Pack(builder, _o.AsICloseTraceSpline()).Value, 
			TToggleScanSplineEffect.IOpenTraceSpline => IOpenTraceSpline.Pack(builder, _o.AsIOpenTraceSpline()).Value, 
			_ => 0, 
		};
	}
}
