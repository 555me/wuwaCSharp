using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public sealed class MechaStuntButtonExtension : IBehaviorButtonExtension
{
	private readonly int[] TouchIds = new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

	private BehaviorButtonContext? Context;

	private TimerHandle? LongPressTimer;

	private int? TouchId;

	private bool IsGuideTouch;

	private ERouletteActionType RouletteActionType;

	public void Attach(BehaviorButtonContext context)
	{
		Detach();
		Context = context;
		InputDistributeController.Instance.BindTouches(TouchIds, OnTouch);
		EventSystem.Instance.Add(EEventName.GuideTouchIdInject, (Delegate)new Action<int, AActor>(OnGuideTouchIdInject));
	}

	public void Detach()
	{
		Cancel();
		if (Context != null)
		{
			InputDistributeController.Instance.UnBindTouches(TouchIds, OnTouch);
			EventSystem.Instance.Remove(EEventName.GuideTouchIdInject, (Delegate)new Action<int, AActor>(OnGuideTouchIdInject));
			Context = null;
		}
	}

	public void OnPressed()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		Cancel();
		if (Context == null || !Info.Instance.IsInTouch())
		{
			return;
		}
		Nullable longPressConfig = GetLongPressConfig();
		if (longPressConfig.HasValue)
		{
			OpenAndCloseViewHotKey valueOrDefault = longPressConfig.GetValueOrDefault();
			if (IsConfigEffective(valueOrDefault) && int.TryParse(valueOrDefault.ViewParam(0), out var result))
			{
				RouletteActionType = (ERouletteActionType)result;
				LongPressTimer = TimerSystem.Instance.Delay((TTimerAction)OnLongPress, (float)valueOrDefault.PressTriggerTime, (Stat)null, (string)null, true, 1f);
			}
		}
	}

	public void OnReleased()
	{
		Cancel();
	}

	public void Cancel()
	{
		if (LongPressTimer != null)
		{
			if (TimerSystem.Instance.Has(LongPressTimer))
			{
				TimerSystem.Instance.Remove(LongPressTimer);
			}
			LongPressTimer = null;
		}
		TouchId = null;
		IsGuideTouch = false;
	}

	private Nullable GetLongPressConfig()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<OpenAndCloseViewHotKey> openAndCloseViewHotKeyConfigListByActionName = ViewHotKeyConfig.Instance.GetOpenAndCloseViewHotKeyConfigListByActionName("机甲特技");
		if (openAndCloseViewHotKeyConfigListByActionName == null)
		{
			return null;
		}
		foreach (OpenAndCloseViewHotKey item in openAndCloseViewHotKeyConfigListByActionName)
		{
			OpenAndCloseViewHotKey current = item;
			if (current.PressTriggerTime != 0)
			{
				return current;
			}
		}
		return null;
	}

	private bool IsConfigEffective(OpenAndCloseViewHotKey config)
	{
		if (!config.IsPressTrigger || config.PressTriggerTime <= 0 || config.ViewParamLength == 0 || config.InputControllerType != 0 || config.ViewName != "PhantomExploreView")
		{
			return false;
		}
		EInputDataType currentInputDataType = InputModel.Instance.GetCurrentInputDataType();
		for (int i = 0; i < config.EffectiveTypeListLength; i++)
		{
			if (config.EffectiveTypeList(i) == (int)currentInputDataType)
			{
				return true;
			}
		}
		return false;
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification inputIdentification)
	{
		if (Context == null || LongPressTimer == null)
		{
			return;
		}
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchEnd)
		{
			if (TouchId == touchData.TouchId)
			{
				Cancel();
			}
		}
		else if (Context.IsPressing() && !TouchId.HasValue && touchData.TouchType == InputDistributeDefine.ETouchType.TouchBegin)
		{
			TouchFingerData? touchFingerData = TouchFingerManager.Instance.GetTouchFingerData((EFingerIndex)touchData.TouchId);
			object obj;
			if (touchFingerData == null)
			{
				obj = null;
			}
			else
			{
				ULGUIPointerEventData? pointerEventData = touchFingerData.GetPointerEventData();
				obj = ((pointerEventData != null) ? pointerEventData.pressComponent : null);
			}
			USceneComponent val = (USceneComponent)obj;
			if (val != null && ((UnrealObject)val).IsValid() && ((UActorComponent)val).GetOwner() == Context.ButtonActor)
			{
				TouchId = touchData.TouchId;
			}
		}
	}

	private void OnGuideTouchIdInject(int touchId, AActor actor)
	{
		if (Context != null && LongPressTimer != null && !TouchId.HasValue && actor == Context.ButtonActor && Context.IsPressing())
		{
			TouchId = touchId;
			IsGuideTouch = true;
		}
	}

	private void OnLongPress(float delta)
	{
		BehaviorButtonContext context = Context;
		if (context == null)
		{
			return;
		}
		int? touchId = TouchId;
		if (!touchId.HasValue)
		{
			return;
		}
		int valueOrDefault = touchId.GetValueOrDefault();
		bool isGuideTouch = IsGuideTouch;
		Cancel();
		bool flag = context.IsPressing();
		bool flag2 = context.CanInteract();
		bool flag3 = MechaFunctionHelper.CurrentIsOnMecha();
		if (!flag || !flag2 || !Info.Instance.IsInTouch() || !flag3)
		{
			return;
		}
		TouchFingerData touchFingerData = TouchFingerManager.Instance.GetTouchFingerData((EFingerIndex)valueOrDefault);
		if (touchFingerData == null || !touchFingerData.IsInTouch())
		{
			return;
		}
		if (!isGuideTouch)
		{
			ULGUIPointerEventData? pointerEventData = touchFingerData.GetPointerEventData();
			USceneComponent val = ((pointerEventData != null) ? pointerEventData.pressComponent : null);
			if (val == null || !((UnrealObject)val).IsValid() || ((UActorComponent)val).GetOwner() != context.ButtonActor)
			{
				return;
			}
		}
		if (CanOpenRoulette())
		{
			RouletteMainViewProxyBase currentRouletteMainViewProxy = RouletteController.Instance.GetCurrentRouletteMainViewProxy();
			currentRouletteMainViewProxy.ActionType = RouletteActionType;
			currentRouletteMainViewProxy.TouchId = valueOrDefault;
			RouletteController.Instance.OpenRouletteMainView(currentRouletteMainViewProxy);
		}
	}

	private bool CanOpenRoulette()
	{
		EUiViewName phantomExploreView = EUiViewName.PhantomExploreView;
		bool flag = UiManager.Instance.IsViewOpen(phantomExploreView);
		bool flag2 = InputManager.Instance.IsAllowOpenViewByShortcutKey();
		if (flag || LoadingModel.Instance.IsLoading || !flag2 || LevelEventLockInputState.Instance.InputLimitView.Contains(phantomExploreView))
		{
			return false;
		}
		HashSet<EUiViewName> notAllowFightInputViewNameSet = InputDistributeModel.Instance.GetNotAllowFightInputViewNameSet();
		if (notAllowFightInputViewNameSet.Count != 0)
		{
			return notAllowFightInputViewNameSet.Contains(phantomExploreView);
		}
		return true;
	}
}
