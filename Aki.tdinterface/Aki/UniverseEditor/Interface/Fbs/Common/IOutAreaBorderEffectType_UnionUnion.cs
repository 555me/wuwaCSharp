using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IOutAreaBorderEffectType_UnionUnion
{
	public IOutAreaBorderEffectType_Union Type { get; set; }

	public object Value { get; set; }

	public IOutAreaBorderEffectType_UnionUnion()
	{
		Type = IOutAreaBorderEffectType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOutAreaBorderEffectTypeT AsIOutAreaBorderEffectType()
	{
		return As<IOutAreaBorderEffectTypeT>();
	}

	public static IOutAreaBorderEffectType_UnionUnion FromIOutAreaBorderEffectType(IOutAreaBorderEffectTypeT _ioutareabordereffecttype)
	{
		return new IOutAreaBorderEffectType_UnionUnion
		{
			Type = IOutAreaBorderEffectType_Union.IOutAreaBorderEffectType,
			Value = _ioutareabordereffecttype
		};
	}

	public IOutAreaBorderBuffEffectT AsIOutAreaBorderBuffEffect()
	{
		return As<IOutAreaBorderBuffEffectT>();
	}

	public static IOutAreaBorderEffectType_UnionUnion FromIOutAreaBorderBuffEffect(IOutAreaBorderBuffEffectT _ioutareaborderbuffeffect)
	{
		return new IOutAreaBorderEffectType_UnionUnion
		{
			Type = IOutAreaBorderEffectType_Union.IOutAreaBorderBuffEffect,
			Value = _ioutareaborderbuffeffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, IOutAreaBorderEffectType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IOutAreaBorderEffectType_Union.IOutAreaBorderEffectType => IOutAreaBorderEffectType.Pack(builder, _o.AsIOutAreaBorderEffectType()).Value, 
			IOutAreaBorderEffectType_Union.IOutAreaBorderBuffEffect => IOutAreaBorderBuffEffect.Pack(builder, _o.AsIOutAreaBorderBuffEffect()).Value, 
			_ => 0, 
		};
	}
}
