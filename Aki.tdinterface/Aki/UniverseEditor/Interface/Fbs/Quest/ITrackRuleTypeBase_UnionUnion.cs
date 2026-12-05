using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackRuleTypeBase_UnionUnion
{
	public ITrackRuleTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITrackRuleTypeBase_UnionUnion()
	{
		Type = ITrackRuleTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrackRuleTypeBaseT AsITrackRuleTypeBase()
	{
		return As<ITrackRuleTypeBaseT>();
	}

	public static ITrackRuleTypeBase_UnionUnion FromITrackRuleTypeBase(ITrackRuleTypeBaseT _itrackruletypebase)
	{
		return new ITrackRuleTypeBase_UnionUnion
		{
			Type = ITrackRuleTypeBase_Union.ITrackRuleTypeBase,
			Value = _itrackruletypebase
		};
	}

	public ITrackRuleFindLastMatchStateT AsITrackRuleFindLastMatchState()
	{
		return As<ITrackRuleFindLastMatchStateT>();
	}

	public static ITrackRuleTypeBase_UnionUnion FromITrackRuleFindLastMatchState(ITrackRuleFindLastMatchStateT _itrackrulefindlastmatchstate)
	{
		return new ITrackRuleTypeBase_UnionUnion
		{
			Type = ITrackRuleTypeBase_Union.ITrackRuleFindLastMatchState,
			Value = _itrackrulefindlastmatchstate
		};
	}

	public ITrackRuleFindFirstNotMatchStateT AsITrackRuleFindFirstNotMatchState()
	{
		return As<ITrackRuleFindFirstNotMatchStateT>();
	}

	public static ITrackRuleTypeBase_UnionUnion FromITrackRuleFindFirstNotMatchState(ITrackRuleFindFirstNotMatchStateT _itrackrulefindfirstnotmatchstate)
	{
		return new ITrackRuleTypeBase_UnionUnion
		{
			Type = ITrackRuleTypeBase_Union.ITrackRuleFindFirstNotMatchState,
			Value = _itrackrulefindfirstnotmatchstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITrackRuleTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITrackRuleTypeBase_Union.ITrackRuleTypeBase => ITrackRuleTypeBase.Pack(builder, _o.AsITrackRuleTypeBase()).Value, 
			ITrackRuleTypeBase_Union.ITrackRuleFindLastMatchState => ITrackRuleFindLastMatchState.Pack(builder, _o.AsITrackRuleFindLastMatchState()).Value, 
			ITrackRuleTypeBase_Union.ITrackRuleFindFirstNotMatchState => ITrackRuleFindFirstNotMatchState.Pack(builder, _o.AsITrackRuleFindFirstNotMatchState()).Value, 
			_ => 0, 
		};
	}
}
