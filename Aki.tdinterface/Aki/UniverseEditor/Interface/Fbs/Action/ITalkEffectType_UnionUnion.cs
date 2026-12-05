using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkEffectType_UnionUnion
{
	public ITalkEffectType_Union Type { get; set; }

	public object Value { get; set; }

	public ITalkEffectType_UnionUnion()
	{
		Type = ITalkEffectType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkEffectTypeT AsITalkEffectType()
	{
		return As<ITalkEffectTypeT>();
	}

	public static ITalkEffectType_UnionUnion FromITalkEffectType(ITalkEffectTypeT _italkeffecttype)
	{
		return new ITalkEffectType_UnionUnion
		{
			Type = ITalkEffectType_Union.ITalkEffectType,
			Value = _italkeffecttype
		};
	}

	public ITalkCommonEffectT AsITalkCommonEffect()
	{
		return As<ITalkCommonEffectT>();
	}

	public static ITalkEffectType_UnionUnion FromITalkCommonEffect(ITalkCommonEffectT _italkcommoneffect)
	{
		return new ITalkEffectType_UnionUnion
		{
			Type = ITalkEffectType_Union.ITalkCommonEffect,
			Value = _italkcommoneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITalkEffectType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITalkEffectType_Union.ITalkEffectType => ITalkEffectType.Pack(builder, _o.AsITalkEffectType()).Value, 
			ITalkEffectType_Union.ITalkCommonEffect => ITalkCommonEffect.Pack(builder, _o.AsITalkCommonEffect()).Value, 
			_ => 0, 
		};
	}
}
