using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVisualNovelPerformanceUnion
{
	public TVisualNovelPerformance Type { get; set; }

	public object Value { get; set; }

	public TVisualNovelPerformanceUnion()
	{
		Type = TVisualNovelPerformance.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelPerformanceActivityActionT AsIVisualNovelPerformanceActivityAction()
	{
		return As<IVisualNovelPerformanceActivityActionT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceActivityAction(IVisualNovelPerformanceActivityActionT _ivisualnovelperformanceactivityaction)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceActivityAction,
			Value = _ivisualnovelperformanceactivityaction
		};
	}

	public IVisualNovelPerformanceBackgroundMoveT AsIVisualNovelPerformanceBackgroundMove()
	{
		return As<IVisualNovelPerformanceBackgroundMoveT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceBackgroundMove(IVisualNovelPerformanceBackgroundMoveT _ivisualnovelperformancebackgroundmove)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceBackgroundMove,
			Value = _ivisualnovelperformancebackgroundmove
		};
	}

	public IVisualNovelPerformanceCgMoveT AsIVisualNovelPerformanceCgMove()
	{
		return As<IVisualNovelPerformanceCgMoveT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceCgMove(IVisualNovelPerformanceCgMoveT _ivisualnovelperformancecgmove)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceCgMove,
			Value = _ivisualnovelperformancecgmove
		};
	}

	public IVisualNovelPerformanceEnterT AsIVisualNovelPerformanceEnter()
	{
		return As<IVisualNovelPerformanceEnterT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceEnter(IVisualNovelPerformanceEnterT _ivisualnovelperformanceenter)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceEnter,
			Value = _ivisualnovelperformanceenter
		};
	}

	public IVisualNovelPerformanceEnterBlackScreenT AsIVisualNovelPerformanceEnterBlackScreen()
	{
		return As<IVisualNovelPerformanceEnterBlackScreenT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceEnterBlackScreen(IVisualNovelPerformanceEnterBlackScreenT _ivisualnovelperformanceenterblackscreen)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceEnterBlackScreen,
			Value = _ivisualnovelperformanceenterblackscreen
		};
	}

	public IVisualNovelPerformanceExitT AsIVisualNovelPerformanceExit()
	{
		return As<IVisualNovelPerformanceExitT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceExit(IVisualNovelPerformanceExitT _ivisualnovelperformanceexit)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceExit,
			Value = _ivisualnovelperformanceexit
		};
	}

	public IVisualNovelPerformanceLeaveBlackScreenT AsIVisualNovelPerformanceLeaveBlackScreen()
	{
		return As<IVisualNovelPerformanceLeaveBlackScreenT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceLeaveBlackScreen(IVisualNovelPerformanceLeaveBlackScreenT _ivisualnovelperformanceleaveblackscreen)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceLeaveBlackScreen,
			Value = _ivisualnovelperformanceleaveblackscreen
		};
	}

	public IVisualNovelPerformanceModifyRoleT AsIVisualNovelPerformanceModifyRole()
	{
		return As<IVisualNovelPerformanceModifyRoleT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceModifyRole(IVisualNovelPerformanceModifyRoleT _ivisualnovelperformancemodifyrole)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceModifyRole,
			Value = _ivisualnovelperformancemodifyrole
		};
	}

	public IVisualNovelPerformanceMoveT AsIVisualNovelPerformanceMove()
	{
		return As<IVisualNovelPerformanceMoveT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceMove(IVisualNovelPerformanceMoveT _ivisualnovelperformancemove)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceMove,
			Value = _ivisualnovelperformancemove
		};
	}

	public IVisualNovelPerformancePlayScreenEffectT AsIVisualNovelPerformancePlayScreenEffect()
	{
		return As<IVisualNovelPerformancePlayScreenEffectT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformancePlayScreenEffect(IVisualNovelPerformancePlayScreenEffectT _ivisualnovelperformanceplayscreeneffect)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformancePlayScreenEffect,
			Value = _ivisualnovelperformanceplayscreeneffect
		};
	}

	public IVisualNovelPerformancePortraitEffectT AsIVisualNovelPerformancePortraitEffect()
	{
		return As<IVisualNovelPerformancePortraitEffectT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformancePortraitEffect(IVisualNovelPerformancePortraitEffectT _ivisualnovelperformanceportraiteffect)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformancePortraitEffect,
			Value = _ivisualnovelperformanceportraiteffect
		};
	}

	public IVisualNovelPerformanceRoleIntroductionT AsIVisualNovelPerformanceRoleIntroduction()
	{
		return As<IVisualNovelPerformanceRoleIntroductionT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceRoleIntroduction(IVisualNovelPerformanceRoleIntroductionT _ivisualnovelperformanceroleintroduction)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceRoleIntroduction,
			Value = _ivisualnovelperformanceroleintroduction
		};
	}

	public IVisualNovelPerformanceSendAudioEventT AsIVisualNovelPerformanceSendAudioEvent()
	{
		return As<IVisualNovelPerformanceSendAudioEventT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceSendAudioEvent(IVisualNovelPerformanceSendAudioEventT _ivisualnovelperformancesendaudioevent)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceSendAudioEvent,
			Value = _ivisualnovelperformancesendaudioevent
		};
	}

	public IVisualNovelPerformanceStopScreenEffectT AsIVisualNovelPerformanceStopScreenEffect()
	{
		return As<IVisualNovelPerformanceStopScreenEffectT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceStopScreenEffect(IVisualNovelPerformanceStopScreenEffectT _ivisualnovelperformancestopscreeneffect)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceStopScreenEffect,
			Value = _ivisualnovelperformancestopscreeneffect
		};
	}

	public IVisualNovelPerformanceSwitchAudioStateT AsIVisualNovelPerformanceSwitchAudioState()
	{
		return As<IVisualNovelPerformanceSwitchAudioStateT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceSwitchAudioState(IVisualNovelPerformanceSwitchAudioStateT _ivisualnovelperformanceswitchaudiostate)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceSwitchAudioState,
			Value = _ivisualnovelperformanceswitchaudiostate
		};
	}

	public IVisualNovelPerformanceTransitionT AsIVisualNovelPerformanceTransition()
	{
		return As<IVisualNovelPerformanceTransitionT>();
	}

	public static TVisualNovelPerformanceUnion FromIVisualNovelPerformanceTransition(IVisualNovelPerformanceTransitionT _ivisualnovelperformancetransition)
	{
		return new TVisualNovelPerformanceUnion
		{
			Type = TVisualNovelPerformance.IVisualNovelPerformanceTransition,
			Value = _ivisualnovelperformancetransition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVisualNovelPerformanceUnion _o)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVisualNovelPerformance.IVisualNovelPerformanceActivityAction => IVisualNovelPerformanceActivityAction.Pack(builder, _o.AsIVisualNovelPerformanceActivityAction()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceBackgroundMove => IVisualNovelPerformanceBackgroundMove.Pack(builder, _o.AsIVisualNovelPerformanceBackgroundMove()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceCgMove => IVisualNovelPerformanceCgMove.Pack(builder, _o.AsIVisualNovelPerformanceCgMove()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceEnter => IVisualNovelPerformanceEnter.Pack(builder, _o.AsIVisualNovelPerformanceEnter()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceEnterBlackScreen => IVisualNovelPerformanceEnterBlackScreen.Pack(builder, _o.AsIVisualNovelPerformanceEnterBlackScreen()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceExit => IVisualNovelPerformanceExit.Pack(builder, _o.AsIVisualNovelPerformanceExit()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceLeaveBlackScreen => IVisualNovelPerformanceLeaveBlackScreen.Pack(builder, _o.AsIVisualNovelPerformanceLeaveBlackScreen()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceModifyRole => IVisualNovelPerformanceModifyRole.Pack(builder, _o.AsIVisualNovelPerformanceModifyRole()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceMove => IVisualNovelPerformanceMove.Pack(builder, _o.AsIVisualNovelPerformanceMove()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformancePlayScreenEffect => IVisualNovelPerformancePlayScreenEffect.Pack(builder, _o.AsIVisualNovelPerformancePlayScreenEffect()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformancePortraitEffect => IVisualNovelPerformancePortraitEffect.Pack(builder, _o.AsIVisualNovelPerformancePortraitEffect()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceRoleIntroduction => IVisualNovelPerformanceRoleIntroduction.Pack(builder, _o.AsIVisualNovelPerformanceRoleIntroduction()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceSendAudioEvent => IVisualNovelPerformanceSendAudioEvent.Pack(builder, _o.AsIVisualNovelPerformanceSendAudioEvent()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceStopScreenEffect => IVisualNovelPerformanceStopScreenEffect.Pack(builder, _o.AsIVisualNovelPerformanceStopScreenEffect()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceSwitchAudioState => IVisualNovelPerformanceSwitchAudioState.Pack(builder, _o.AsIVisualNovelPerformanceSwitchAudioState()).Value, 
			TVisualNovelPerformance.IVisualNovelPerformanceTransition => IVisualNovelPerformanceTransition.Pack(builder, _o.AsIVisualNovelPerformanceTransition()).Value, 
			_ => 0, 
		};
	}
}
