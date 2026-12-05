using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TExecBattleOptionUnion
{
	public TExecBattleOption Type { get; set; }

	public object Value { get; set; }

	public TExecBattleOptionUnion()
	{
		Type = TExecBattleOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAiAssistCharacterMoveToPointT AsIAiAssistCharacterMoveToPoint()
	{
		return As<IAiAssistCharacterMoveToPointT>();
	}

	public static TExecBattleOptionUnion FromIAiAssistCharacterMoveToPoint(IAiAssistCharacterMoveToPointT _iaiassistcharactermovetopoint)
	{
		return new TExecBattleOptionUnion
		{
			Type = TExecBattleOption.IAiAssistCharacterMoveToPoint,
			Value = _iaiassistcharactermovetopoint
		};
	}

	public IAiAssistCharacterStopMoveToPointT AsIAiAssistCharacterStopMoveToPoint()
	{
		return As<IAiAssistCharacterStopMoveToPointT>();
	}

	public static TExecBattleOptionUnion FromIAiAssistCharacterStopMoveToPoint(IAiAssistCharacterStopMoveToPointT _iaiassistcharacterstopmovetopoint)
	{
		return new TExecBattleOptionUnion
		{
			Type = TExecBattleOption.IAiAssistCharacterStopMoveToPoint,
			Value = _iaiassistcharacterstopmovetopoint
		};
	}

	public IExitMonsterMoveTargetT AsIExitMonsterMoveTarget()
	{
		return As<IExitMonsterMoveTargetT>();
	}

	public static TExecBattleOptionUnion FromIExitMonsterMoveTarget(IExitMonsterMoveTargetT _iexitmonstermovetarget)
	{
		return new TExecBattleOptionUnion
		{
			Type = TExecBattleOption.IExitMonsterMoveTarget,
			Value = _iexitmonstermovetarget
		};
	}

	public IExitMonsterMoveWithSplineT AsIExitMonsterMoveWithSpline()
	{
		return As<IExitMonsterMoveWithSplineT>();
	}

	public static TExecBattleOptionUnion FromIExitMonsterMoveWithSpline(IExitMonsterMoveWithSplineT _iexitmonstermovewithspline)
	{
		return new TExecBattleOptionUnion
		{
			Type = TExecBattleOption.IExitMonsterMoveWithSpline,
			Value = _iexitmonstermovewithspline
		};
	}

	public ISendBattleEventsT AsISendBattleEvents()
	{
		return As<ISendBattleEventsT>();
	}

	public static TExecBattleOptionUnion FromISendBattleEvents(ISendBattleEventsT _isendbattleevents)
	{
		return new TExecBattleOptionUnion
		{
			Type = TExecBattleOption.ISendBattleEvents,
			Value = _isendbattleevents
		};
	}

	public ISendBattleEventsForMonsterSummonT AsISendBattleEventsForMonsterSummon()
	{
		return As<ISendBattleEventsForMonsterSummonT>();
	}

	public static TExecBattleOptionUnion FromISendBattleEventsForMonsterSummon(ISendBattleEventsForMonsterSummonT _isendbattleeventsformonstersummon)
	{
		return new TExecBattleOptionUnion
		{
			Type = TExecBattleOption.ISendBattleEventsForMonsterSummon,
			Value = _isendbattleeventsformonstersummon
		};
	}

	public ISetBattleTagsT AsISetBattleTags()
	{
		return As<ISetBattleTagsT>();
	}

	public static TExecBattleOptionUnion FromISetBattleTags(ISetBattleTagsT _isetbattletags)
	{
		return new TExecBattleOptionUnion
		{
			Type = TExecBattleOption.ISetBattleTags,
			Value = _isetbattletags
		};
	}

	public ISetMonsterMoveTargetT AsISetMonsterMoveTarget()
	{
		return As<ISetMonsterMoveTargetT>();
	}

	public static TExecBattleOptionUnion FromISetMonsterMoveTarget(ISetMonsterMoveTargetT _isetmonstermovetarget)
	{
		return new TExecBattleOptionUnion
		{
			Type = TExecBattleOption.ISetMonsterMoveTarget,
			Value = _isetmonstermovetarget
		};
	}

	public ISetMonsterMoveWithSplineT AsISetMonsterMoveWithSpline()
	{
		return As<ISetMonsterMoveWithSplineT>();
	}

	public static TExecBattleOptionUnion FromISetMonsterMoveWithSpline(ISetMonsterMoveWithSplineT _isetmonstermovewithspline)
	{
		return new TExecBattleOptionUnion
		{
			Type = TExecBattleOption.ISetMonsterMoveWithSpline,
			Value = _isetmonstermovewithspline
		};
	}

	public static int Pack(FlatBufferBuilder builder, TExecBattleOptionUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TExecBattleOption.IAiAssistCharacterMoveToPoint => IAiAssistCharacterMoveToPoint.Pack(builder, _o.AsIAiAssistCharacterMoveToPoint()).Value, 
			TExecBattleOption.IAiAssistCharacterStopMoveToPoint => IAiAssistCharacterStopMoveToPoint.Pack(builder, _o.AsIAiAssistCharacterStopMoveToPoint()).Value, 
			TExecBattleOption.IExitMonsterMoveTarget => IExitMonsterMoveTarget.Pack(builder, _o.AsIExitMonsterMoveTarget()).Value, 
			TExecBattleOption.IExitMonsterMoveWithSpline => IExitMonsterMoveWithSpline.Pack(builder, _o.AsIExitMonsterMoveWithSpline()).Value, 
			TExecBattleOption.ISendBattleEvents => ISendBattleEvents.Pack(builder, _o.AsISendBattleEvents()).Value, 
			TExecBattleOption.ISendBattleEventsForMonsterSummon => ISendBattleEventsForMonsterSummon.Pack(builder, _o.AsISendBattleEventsForMonsterSummon()).Value, 
			TExecBattleOption.ISetBattleTags => ISetBattleTags.Pack(builder, _o.AsISetBattleTags()).Value, 
			TExecBattleOption.ISetMonsterMoveTarget => ISetMonsterMoveTarget.Pack(builder, _o.AsISetMonsterMoveTarget()).Value, 
			TExecBattleOption.ISetMonsterMoveWithSpline => ISetMonsterMoveWithSpline.Pack(builder, _o.AsISetMonsterMoveWithSpline()).Value, 
			_ => 0, 
		};
	}
}
