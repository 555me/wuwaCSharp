using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TTrackRuleTypeUnion
{
	public TTrackRuleType Type { get; set; }

	public object Value { get; set; }

	public TTrackRuleTypeUnion()
	{
		Type = TTrackRuleType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrackRuleFindFirstNotMatchStateT AsITrackRuleFindFirstNotMatchState()
	{
		return As<ITrackRuleFindFirstNotMatchStateT>();
	}

	public static TTrackRuleTypeUnion FromITrackRuleFindFirstNotMatchState(ITrackRuleFindFirstNotMatchStateT _itrackrulefindfirstnotmatchstate)
	{
		return new TTrackRuleTypeUnion
		{
			Type = TTrackRuleType.ITrackRuleFindFirstNotMatchState,
			Value = _itrackrulefindfirstnotmatchstate
		};
	}

	public ITrackRuleFindLastMatchStateT AsITrackRuleFindLastMatchState()
	{
		return As<ITrackRuleFindLastMatchStateT>();
	}

	public static TTrackRuleTypeUnion FromITrackRuleFindLastMatchState(ITrackRuleFindLastMatchStateT _itrackrulefindlastmatchstate)
	{
		return new TTrackRuleTypeUnion
		{
			Type = TTrackRuleType.ITrackRuleFindLastMatchState,
			Value = _itrackrulefindlastmatchstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTrackRuleTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTrackRuleType.ITrackRuleFindFirstNotMatchState => ITrackRuleFindFirstNotMatchState.Pack(builder, _o.AsITrackRuleFindFirstNotMatchState()).Value, 
			TTrackRuleType.ITrackRuleFindLastMatchState => ITrackRuleFindLastMatchState.Pack(builder, _o.AsITrackRuleFindLastMatchState()).Value, 
			_ => 0, 
		};
	}
}
