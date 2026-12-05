using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleScanSplineEffect_UnionUnion
{
	public IToggleScanSplineEffect_Union Type { get; set; }

	public object Value { get; set; }

	public IToggleScanSplineEffect_UnionUnion()
	{
		Type = IToggleScanSplineEffect_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IToggleScanSplineEffectT AsIToggleScanSplineEffect()
	{
		return As<IToggleScanSplineEffectT>();
	}

	public static IToggleScanSplineEffect_UnionUnion FromIToggleScanSplineEffect(IToggleScanSplineEffectT _itogglescansplineeffect)
	{
		return new IToggleScanSplineEffect_UnionUnion
		{
			Type = IToggleScanSplineEffect_Union.IToggleScanSplineEffect,
			Value = _itogglescansplineeffect
		};
	}

	public IOpenTraceSplineT AsIOpenTraceSpline()
	{
		return As<IOpenTraceSplineT>();
	}

	public static IToggleScanSplineEffect_UnionUnion FromIOpenTraceSpline(IOpenTraceSplineT _iopentracespline)
	{
		return new IToggleScanSplineEffect_UnionUnion
		{
			Type = IToggleScanSplineEffect_Union.IOpenTraceSpline,
			Value = _iopentracespline
		};
	}

	public ICloseTraceSplineT AsICloseTraceSpline()
	{
		return As<ICloseTraceSplineT>();
	}

	public static IToggleScanSplineEffect_UnionUnion FromICloseTraceSpline(ICloseTraceSplineT _iclosetracespline)
	{
		return new IToggleScanSplineEffect_UnionUnion
		{
			Type = IToggleScanSplineEffect_Union.ICloseTraceSpline,
			Value = _iclosetracespline
		};
	}

	public static int Pack(FlatBufferBuilder builder, IToggleScanSplineEffect_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IToggleScanSplineEffect_Union.IToggleScanSplineEffect => IToggleScanSplineEffect.Pack(builder, _o.AsIToggleScanSplineEffect()).Value, 
			IToggleScanSplineEffect_Union.IOpenTraceSpline => IOpenTraceSpline.Pack(builder, _o.AsIOpenTraceSpline()).Value, 
			IToggleScanSplineEffect_Union.ICloseTraceSpline => ICloseTraceSpline.Pack(builder, _o.AsICloseTraceSpline()).Value, 
			_ => 0, 
		};
	}
}
