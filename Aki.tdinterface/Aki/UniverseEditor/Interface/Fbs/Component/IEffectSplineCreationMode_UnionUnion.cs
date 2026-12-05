using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEffectSplineCreationMode_UnionUnion
{
	public IEffectSplineCreationMode_Union Type { get; set; }

	public object Value { get; set; }

	public IEffectSplineCreationMode_UnionUnion()
	{
		Type = IEffectSplineCreationMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEffectSplineCreationModeT AsIEffectSplineCreationMode()
	{
		return As<IEffectSplineCreationModeT>();
	}

	public static IEffectSplineCreationMode_UnionUnion FromIEffectSplineCreationMode(IEffectSplineCreationModeT _ieffectsplinecreationmode)
	{
		return new IEffectSplineCreationMode_UnionUnion
		{
			Type = IEffectSplineCreationMode_Union.IEffectSplineCreationMode,
			Value = _ieffectsplinecreationmode
		};
	}

	public IEffectSplineWholeLineModeT AsIEffectSplineWholeLineMode()
	{
		return As<IEffectSplineWholeLineModeT>();
	}

	public static IEffectSplineCreationMode_UnionUnion FromIEffectSplineWholeLineMode(IEffectSplineWholeLineModeT _ieffectsplinewholelinemode)
	{
		return new IEffectSplineCreationMode_UnionUnion
		{
			Type = IEffectSplineCreationMode_Union.IEffectSplineWholeLineMode,
			Value = _ieffectsplinewholelinemode
		};
	}

	public IEffectSplineEquidistantPointModeT AsIEffectSplineEquidistantPointMode()
	{
		return As<IEffectSplineEquidistantPointModeT>();
	}

	public static IEffectSplineCreationMode_UnionUnion FromIEffectSplineEquidistantPointMode(IEffectSplineEquidistantPointModeT _ieffectsplineequidistantpointmode)
	{
		return new IEffectSplineCreationMode_UnionUnion
		{
			Type = IEffectSplineCreationMode_Union.IEffectSplineEquidistantPointMode,
			Value = _ieffectsplineequidistantpointmode
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEffectSplineCreationMode_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEffectSplineCreationMode_Union.IEffectSplineCreationMode => IEffectSplineCreationMode.Pack(builder, _o.AsIEffectSplineCreationMode()).Value, 
			IEffectSplineCreationMode_Union.IEffectSplineWholeLineMode => IEffectSplineWholeLineMode.Pack(builder, _o.AsIEffectSplineWholeLineMode()).Value, 
			IEffectSplineCreationMode_Union.IEffectSplineEquidistantPointMode => IEffectSplineEquidistantPointMode.Pack(builder, _o.AsIEffectSplineEquidistantPointMode()).Value, 
			_ => 0, 
		};
	}
}
