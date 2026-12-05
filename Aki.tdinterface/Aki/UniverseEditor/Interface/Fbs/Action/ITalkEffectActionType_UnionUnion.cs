using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkEffectActionType_UnionUnion
{
	public ITalkEffectActionType_Union Type { get; set; }

	public object Value { get; set; }

	public ITalkEffectActionType_UnionUnion()
	{
		Type = ITalkEffectActionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkEffectActionTypeT AsITalkEffectActionType()
	{
		return As<ITalkEffectActionTypeT>();
	}

	public static ITalkEffectActionType_UnionUnion FromITalkEffectActionType(ITalkEffectActionTypeT _italkeffectactiontype)
	{
		return new ITalkEffectActionType_UnionUnion
		{
			Type = ITalkEffectActionType_Union.ITalkEffectActionType,
			Value = _italkeffectactiontype
		};
	}

	public ITalkEffectPlayT AsITalkEffectPlay()
	{
		return As<ITalkEffectPlayT>();
	}

	public static ITalkEffectActionType_UnionUnion FromITalkEffectPlay(ITalkEffectPlayT _italkeffectplay)
	{
		return new ITalkEffectActionType_UnionUnion
		{
			Type = ITalkEffectActionType_Union.ITalkEffectPlay,
			Value = _italkeffectplay
		};
	}

	public ITalkEffectStopT AsITalkEffectStop()
	{
		return As<ITalkEffectStopT>();
	}

	public static ITalkEffectActionType_UnionUnion FromITalkEffectStop(ITalkEffectStopT _italkeffectstop)
	{
		return new ITalkEffectActionType_UnionUnion
		{
			Type = ITalkEffectActionType_Union.ITalkEffectStop,
			Value = _italkeffectstop
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITalkEffectActionType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITalkEffectActionType_Union.ITalkEffectActionType => ITalkEffectActionType.Pack(builder, _o.AsITalkEffectActionType()).Value, 
			ITalkEffectActionType_Union.ITalkEffectPlay => ITalkEffectPlay.Pack(builder, _o.AsITalkEffectPlay()).Value, 
			ITalkEffectActionType_Union.ITalkEffectStop => ITalkEffectStop.Pack(builder, _o.AsITalkEffectStop()).Value, 
			_ => 0, 
		};
	}
}
