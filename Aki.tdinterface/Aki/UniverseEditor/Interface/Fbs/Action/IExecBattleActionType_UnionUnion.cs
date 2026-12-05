using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExecBattleActionType_UnionUnion
{
	public IExecBattleActionType_Union Type { get; set; }

	public object Value { get; set; }

	public IExecBattleActionType_UnionUnion()
	{
		Type = IExecBattleActionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExecBattleActionTypeT AsIExecBattleActionType()
	{
		return As<IExecBattleActionTypeT>();
	}

	public static IExecBattleActionType_UnionUnion FromIExecBattleActionType(IExecBattleActionTypeT _iexecbattleactiontype)
	{
		return new IExecBattleActionType_UnionUnion
		{
			Type = IExecBattleActionType_Union.IExecBattleActionType,
			Value = _iexecbattleactiontype
		};
	}

	public ISetBattleTagsT AsISetBattleTags()
	{
		return As<ISetBattleTagsT>();
	}

	public static IExecBattleActionType_UnionUnion FromISetBattleTags(ISetBattleTagsT _isetbattletags)
	{
		return new IExecBattleActionType_UnionUnion
		{
			Type = IExecBattleActionType_Union.ISetBattleTags,
			Value = _isetbattletags
		};
	}

	public ISendBattleEventsT AsISendBattleEvents()
	{
		return As<ISendBattleEventsT>();
	}

	public static IExecBattleActionType_UnionUnion FromISendBattleEvents(ISendBattleEventsT _isendbattleevents)
	{
		return new IExecBattleActionType_UnionUnion
		{
			Type = IExecBattleActionType_Union.ISendBattleEvents,
			Value = _isendbattleevents
		};
	}

	public ISendBattleEventsForMonsterSummonT AsISendBattleEventsForMonsterSummon()
	{
		return As<ISendBattleEventsForMonsterSummonT>();
	}

	public static IExecBattleActionType_UnionUnion FromISendBattleEventsForMonsterSummon(ISendBattleEventsForMonsterSummonT _isendbattleeventsformonstersummon)
	{
		return new IExecBattleActionType_UnionUnion
		{
			Type = IExecBattleActionType_Union.ISendBattleEventsForMonsterSummon,
			Value = _isendbattleeventsformonstersummon
		};
	}

	public ISetMonsterMoveTargetT AsISetMonsterMoveTarget()
	{
		return As<ISetMonsterMoveTargetT>();
	}

	public static IExecBattleActionType_UnionUnion FromISetMonsterMoveTarget(ISetMonsterMoveTargetT _isetmonstermovetarget)
	{
		return new IExecBattleActionType_UnionUnion
		{
			Type = IExecBattleActionType_Union.ISetMonsterMoveTarget,
			Value = _isetmonstermovetarget
		};
	}

	public IExitMonsterMoveTargetT AsIExitMonsterMoveTarget()
	{
		return As<IExitMonsterMoveTargetT>();
	}

	public static IExecBattleActionType_UnionUnion FromIExitMonsterMoveTarget(IExitMonsterMoveTargetT _iexitmonstermovetarget)
	{
		return new IExecBattleActionType_UnionUnion
		{
			Type = IExecBattleActionType_Union.IExitMonsterMoveTarget,
			Value = _iexitmonstermovetarget
		};
	}

	public ISetMonsterMoveWithSplineT AsISetMonsterMoveWithSpline()
	{
		return As<ISetMonsterMoveWithSplineT>();
	}

	public static IExecBattleActionType_UnionUnion FromISetMonsterMoveWithSpline(ISetMonsterMoveWithSplineT _isetmonstermovewithspline)
	{
		return new IExecBattleActionType_UnionUnion
		{
			Type = IExecBattleActionType_Union.ISetMonsterMoveWithSpline,
			Value = _isetmonstermovewithspline
		};
	}

	public IExitMonsterMoveWithSplineT AsIExitMonsterMoveWithSpline()
	{
		return As<IExitMonsterMoveWithSplineT>();
	}

	public static IExecBattleActionType_UnionUnion FromIExitMonsterMoveWithSpline(IExitMonsterMoveWithSplineT _iexitmonstermovewithspline)
	{
		return new IExecBattleActionType_UnionUnion
		{
			Type = IExecBattleActionType_Union.IExitMonsterMoveWithSpline,
			Value = _iexitmonstermovewithspline
		};
	}

	public IAiAssistCharacterMoveToPointT AsIAiAssistCharacterMoveToPoint()
	{
		return As<IAiAssistCharacterMoveToPointT>();
	}

	public static IExecBattleActionType_UnionUnion FromIAiAssistCharacterMoveToPoint(IAiAssistCharacterMoveToPointT _iaiassistcharactermovetopoint)
	{
		return new IExecBattleActionType_UnionUnion
		{
			Type = IExecBattleActionType_Union.IAiAssistCharacterMoveToPoint,
			Value = _iaiassistcharactermovetopoint
		};
	}

	public IAiAssistCharacterStopMoveToPointT AsIAiAssistCharacterStopMoveToPoint()
	{
		return As<IAiAssistCharacterStopMoveToPointT>();
	}

	public static IExecBattleActionType_UnionUnion FromIAiAssistCharacterStopMoveToPoint(IAiAssistCharacterStopMoveToPointT _iaiassistcharacterstopmovetopoint)
	{
		return new IExecBattleActionType_UnionUnion
		{
			Type = IExecBattleActionType_Union.IAiAssistCharacterStopMoveToPoint,
			Value = _iaiassistcharacterstopmovetopoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IExecBattleActionType_UnionUnion _o)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IExecBattleActionType_Union.IExecBattleActionType => IExecBattleActionType.Pack(builder, _o.AsIExecBattleActionType()).Value, 
			IExecBattleActionType_Union.ISetBattleTags => ISetBattleTags.Pack(builder, _o.AsISetBattleTags()).Value, 
			IExecBattleActionType_Union.ISendBattleEvents => ISendBattleEvents.Pack(builder, _o.AsISendBattleEvents()).Value, 
			IExecBattleActionType_Union.ISendBattleEventsForMonsterSummon => ISendBattleEventsForMonsterSummon.Pack(builder, _o.AsISendBattleEventsForMonsterSummon()).Value, 
			IExecBattleActionType_Union.ISetMonsterMoveTarget => ISetMonsterMoveTarget.Pack(builder, _o.AsISetMonsterMoveTarget()).Value, 
			IExecBattleActionType_Union.IExitMonsterMoveTarget => IExitMonsterMoveTarget.Pack(builder, _o.AsIExitMonsterMoveTarget()).Value, 
			IExecBattleActionType_Union.ISetMonsterMoveWithSpline => ISetMonsterMoveWithSpline.Pack(builder, _o.AsISetMonsterMoveWithSpline()).Value, 
			IExecBattleActionType_Union.IExitMonsterMoveWithSpline => IExitMonsterMoveWithSpline.Pack(builder, _o.AsIExitMonsterMoveWithSpline()).Value, 
			IExecBattleActionType_Union.IAiAssistCharacterMoveToPoint => IAiAssistCharacterMoveToPoint.Pack(builder, _o.AsIAiAssistCharacterMoveToPoint()).Value, 
			IExecBattleActionType_Union.IAiAssistCharacterStopMoveToPoint => IAiAssistCharacterStopMoveToPoint.Pack(builder, _o.AsIAiAssistCharacterStopMoveToPoint()).Value, 
			_ => 0, 
		};
	}
}
