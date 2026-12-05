using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceBase_UnionUnion
{
	public IVisualNovelPerformanceBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelPerformanceBase_UnionUnion()
	{
		Type = IVisualNovelPerformanceBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelPerformanceBaseT AsIVisualNovelPerformanceBase()
	{
		return As<IVisualNovelPerformanceBaseT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceBase(IVisualNovelPerformanceBaseT _ivisualnovelperformancebase)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceBase,
			Value = _ivisualnovelperformancebase
		};
	}

	public IVisualNovelPerformanceEnterT AsIVisualNovelPerformanceEnter()
	{
		return As<IVisualNovelPerformanceEnterT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceEnter(IVisualNovelPerformanceEnterT _ivisualnovelperformanceenter)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceEnter,
			Value = _ivisualnovelperformanceenter
		};
	}

	public IVisualNovelPerformanceExitT AsIVisualNovelPerformanceExit()
	{
		return As<IVisualNovelPerformanceExitT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceExit(IVisualNovelPerformanceExitT _ivisualnovelperformanceexit)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceExit,
			Value = _ivisualnovelperformanceexit
		};
	}

	public IVisualNovelPerformanceMoveT AsIVisualNovelPerformanceMove()
	{
		return As<IVisualNovelPerformanceMoveT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceMove(IVisualNovelPerformanceMoveT _ivisualnovelperformancemove)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceMove,
			Value = _ivisualnovelperformancemove
		};
	}

	public IVisualNovelPerformanceModifyRoleT AsIVisualNovelPerformanceModifyRole()
	{
		return As<IVisualNovelPerformanceModifyRoleT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceModifyRole(IVisualNovelPerformanceModifyRoleT _ivisualnovelperformancemodifyrole)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceModifyRole,
			Value = _ivisualnovelperformancemodifyrole
		};
	}

	public IVisualNovelPerformancePortraitEffectT AsIVisualNovelPerformancePortraitEffect()
	{
		return As<IVisualNovelPerformancePortraitEffectT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformancePortraitEffect(IVisualNovelPerformancePortraitEffectT _ivisualnovelperformanceportraiteffect)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformancePortraitEffect,
			Value = _ivisualnovelperformanceportraiteffect
		};
	}

	public IVisualNovelPerformanceBackgroundMoveT AsIVisualNovelPerformanceBackgroundMove()
	{
		return As<IVisualNovelPerformanceBackgroundMoveT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceBackgroundMove(IVisualNovelPerformanceBackgroundMoveT _ivisualnovelperformancebackgroundmove)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceBackgroundMove,
			Value = _ivisualnovelperformancebackgroundmove
		};
	}

	public IVisualNovelPerformanceCgMoveT AsIVisualNovelPerformanceCgMove()
	{
		return As<IVisualNovelPerformanceCgMoveT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceCgMove(IVisualNovelPerformanceCgMoveT _ivisualnovelperformancecgmove)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceCgMove,
			Value = _ivisualnovelperformancecgmove
		};
	}

	public IVisualNovelPerformanceEnterBlackScreenT AsIVisualNovelPerformanceEnterBlackScreen()
	{
		return As<IVisualNovelPerformanceEnterBlackScreenT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceEnterBlackScreen(IVisualNovelPerformanceEnterBlackScreenT _ivisualnovelperformanceenterblackscreen)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceEnterBlackScreen,
			Value = _ivisualnovelperformanceenterblackscreen
		};
	}

	public IVisualNovelPerformanceLeaveBlackScreenT AsIVisualNovelPerformanceLeaveBlackScreen()
	{
		return As<IVisualNovelPerformanceLeaveBlackScreenT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceLeaveBlackScreen(IVisualNovelPerformanceLeaveBlackScreenT _ivisualnovelperformanceleaveblackscreen)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceLeaveBlackScreen,
			Value = _ivisualnovelperformanceleaveblackscreen
		};
	}

	public IVisualNovelPerformancePlayScreenEffectT AsIVisualNovelPerformancePlayScreenEffect()
	{
		return As<IVisualNovelPerformancePlayScreenEffectT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformancePlayScreenEffect(IVisualNovelPerformancePlayScreenEffectT _ivisualnovelperformanceplayscreeneffect)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformancePlayScreenEffect,
			Value = _ivisualnovelperformanceplayscreeneffect
		};
	}

	public IVisualNovelPerformanceStopScreenEffectT AsIVisualNovelPerformanceStopScreenEffect()
	{
		return As<IVisualNovelPerformanceStopScreenEffectT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceStopScreenEffect(IVisualNovelPerformanceStopScreenEffectT _ivisualnovelperformancestopscreeneffect)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceStopScreenEffect,
			Value = _ivisualnovelperformancestopscreeneffect
		};
	}

	public IVisualNovelPerformanceSendAudioEventT AsIVisualNovelPerformanceSendAudioEvent()
	{
		return As<IVisualNovelPerformanceSendAudioEventT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceSendAudioEvent(IVisualNovelPerformanceSendAudioEventT _ivisualnovelperformancesendaudioevent)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceSendAudioEvent,
			Value = _ivisualnovelperformancesendaudioevent
		};
	}

	public IVisualNovelPerformanceSwitchAudioStateT AsIVisualNovelPerformanceSwitchAudioState()
	{
		return As<IVisualNovelPerformanceSwitchAudioStateT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceSwitchAudioState(IVisualNovelPerformanceSwitchAudioStateT _ivisualnovelperformanceswitchaudiostate)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceSwitchAudioState,
			Value = _ivisualnovelperformanceswitchaudiostate
		};
	}

	public IVisualNovelPerformanceTransitionT AsIVisualNovelPerformanceTransition()
	{
		return As<IVisualNovelPerformanceTransitionT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceTransition(IVisualNovelPerformanceTransitionT _ivisualnovelperformancetransition)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceTransition,
			Value = _ivisualnovelperformancetransition
		};
	}

	public IVisualNovelPerformanceRoleIntroductionT AsIVisualNovelPerformanceRoleIntroduction()
	{
		return As<IVisualNovelPerformanceRoleIntroductionT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceRoleIntroduction(IVisualNovelPerformanceRoleIntroductionT _ivisualnovelperformanceroleintroduction)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceRoleIntroduction,
			Value = _ivisualnovelperformanceroleintroduction
		};
	}

	public IVisualNovelPerformanceActivityActionT AsIVisualNovelPerformanceActivityAction()
	{
		return As<IVisualNovelPerformanceActivityActionT>();
	}

	public static IVisualNovelPerformanceBase_UnionUnion FromIVisualNovelPerformanceActivityAction(IVisualNovelPerformanceActivityActionT _ivisualnovelperformanceactivityaction)
	{
		return new IVisualNovelPerformanceBase_UnionUnion
		{
			Type = IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceActivityAction,
			Value = _ivisualnovelperformanceactivityaction
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelPerformanceBase_UnionUnion _o)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceBase => IVisualNovelPerformanceBase.Pack(builder, _o.AsIVisualNovelPerformanceBase()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceEnter => IVisualNovelPerformanceEnter.Pack(builder, _o.AsIVisualNovelPerformanceEnter()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceExit => IVisualNovelPerformanceExit.Pack(builder, _o.AsIVisualNovelPerformanceExit()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceMove => IVisualNovelPerformanceMove.Pack(builder, _o.AsIVisualNovelPerformanceMove()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceModifyRole => IVisualNovelPerformanceModifyRole.Pack(builder, _o.AsIVisualNovelPerformanceModifyRole()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformancePortraitEffect => IVisualNovelPerformancePortraitEffect.Pack(builder, _o.AsIVisualNovelPerformancePortraitEffect()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceBackgroundMove => IVisualNovelPerformanceBackgroundMove.Pack(builder, _o.AsIVisualNovelPerformanceBackgroundMove()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceCgMove => IVisualNovelPerformanceCgMove.Pack(builder, _o.AsIVisualNovelPerformanceCgMove()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceEnterBlackScreen => IVisualNovelPerformanceEnterBlackScreen.Pack(builder, _o.AsIVisualNovelPerformanceEnterBlackScreen()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceLeaveBlackScreen => IVisualNovelPerformanceLeaveBlackScreen.Pack(builder, _o.AsIVisualNovelPerformanceLeaveBlackScreen()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformancePlayScreenEffect => IVisualNovelPerformancePlayScreenEffect.Pack(builder, _o.AsIVisualNovelPerformancePlayScreenEffect()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceStopScreenEffect => IVisualNovelPerformanceStopScreenEffect.Pack(builder, _o.AsIVisualNovelPerformanceStopScreenEffect()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceSendAudioEvent => IVisualNovelPerformanceSendAudioEvent.Pack(builder, _o.AsIVisualNovelPerformanceSendAudioEvent()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceSwitchAudioState => IVisualNovelPerformanceSwitchAudioState.Pack(builder, _o.AsIVisualNovelPerformanceSwitchAudioState()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceTransition => IVisualNovelPerformanceTransition.Pack(builder, _o.AsIVisualNovelPerformanceTransition()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceRoleIntroduction => IVisualNovelPerformanceRoleIntroduction.Pack(builder, _o.AsIVisualNovelPerformanceRoleIntroduction()).Value, 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceActivityAction => IVisualNovelPerformanceActivityAction.Pack(builder, _o.AsIVisualNovelPerformanceActivityAction()).Value, 
			_ => 0, 
		};
	}
}
