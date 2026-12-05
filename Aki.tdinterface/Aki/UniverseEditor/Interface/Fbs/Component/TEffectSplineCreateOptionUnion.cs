using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TEffectSplineCreateOptionUnion
{
	public TEffectSplineCreateOption Type { get; set; }

	public object Value { get; set; }

	public TEffectSplineCreateOptionUnion()
	{
		Type = TEffectSplineCreateOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEffectSplineEquidistantPointModeT AsIEffectSplineEquidistantPointMode()
	{
		return As<IEffectSplineEquidistantPointModeT>();
	}

	public static TEffectSplineCreateOptionUnion FromIEffectSplineEquidistantPointMode(IEffectSplineEquidistantPointModeT _ieffectsplineequidistantpointmode)
	{
		return new TEffectSplineCreateOptionUnion
		{
			Type = TEffectSplineCreateOption.IEffectSplineEquidistantPointMode,
			Value = _ieffectsplineequidistantpointmode
		};
	}

	public IEffectSplineWholeLineModeT AsIEffectSplineWholeLineMode()
	{
		return As<IEffectSplineWholeLineModeT>();
	}

	public static TEffectSplineCreateOptionUnion FromIEffectSplineWholeLineMode(IEffectSplineWholeLineModeT _ieffectsplinewholelinemode)
	{
		return new TEffectSplineCreateOptionUnion
		{
			Type = TEffectSplineCreateOption.IEffectSplineWholeLineMode,
			Value = _ieffectsplinewholelinemode
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEffectSplineCreateOptionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEffectSplineCreateOption.IEffectSplineEquidistantPointMode => IEffectSplineEquidistantPointMode.Pack(builder, _o.AsIEffectSplineEquidistantPointMode()).Value, 
			TEffectSplineCreateOption.IEffectSplineWholeLineMode => IEffectSplineWholeLineMode.Pack(builder, _o.AsIEffectSplineWholeLineMode()).Value, 
			_ => 0, 
		};
	}
}
