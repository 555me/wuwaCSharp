using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IColorStrategyOfSplineEffectType_UnionUnion
{
	public IColorStrategyOfSplineEffectType_Union Type { get; set; }

	public object Value { get; set; }

	public IColorStrategyOfSplineEffectType_UnionUnion()
	{
		Type = IColorStrategyOfSplineEffectType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IColorStrategyOfSplineEffectTypeT AsIColorStrategyOfSplineEffectType()
	{
		return As<IColorStrategyOfSplineEffectTypeT>();
	}

	public static IColorStrategyOfSplineEffectType_UnionUnion FromIColorStrategyOfSplineEffectType(IColorStrategyOfSplineEffectTypeT _icolorstrategyofsplineeffecttype)
	{
		return new IColorStrategyOfSplineEffectType_UnionUnion
		{
			Type = IColorStrategyOfSplineEffectType_Union.IColorStrategyOfSplineEffectType,
			Value = _icolorstrategyofsplineeffecttype
		};
	}

	public IColorChangeStrategyOfRGBT AsIColorChangeStrategyOfRGB()
	{
		return As<IColorChangeStrategyOfRGBT>();
	}

	public static IColorStrategyOfSplineEffectType_UnionUnion FromIColorChangeStrategyOfRGB(IColorChangeStrategyOfRGBT _icolorchangestrategyofrgb)
	{
		return new IColorStrategyOfSplineEffectType_UnionUnion
		{
			Type = IColorStrategyOfSplineEffectType_Union.IColorChangeStrategyOfRGB,
			Value = _icolorchangestrategyofrgb
		};
	}

	public static int Pack(FlatBufferBuilder builder, IColorStrategyOfSplineEffectType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IColorStrategyOfSplineEffectType_Union.IColorStrategyOfSplineEffectType => IColorStrategyOfSplineEffectType.Pack(builder, _o.AsIColorStrategyOfSplineEffectType()).Value, 
			IColorStrategyOfSplineEffectType_Union.IColorChangeStrategyOfRGB => IColorChangeStrategyOfRGB.Pack(builder, _o.AsIColorChangeStrategyOfRGB()).Value, 
			_ => 0, 
		};
	}
}
