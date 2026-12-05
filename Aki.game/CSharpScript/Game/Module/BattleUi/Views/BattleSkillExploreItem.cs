using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillExploreItem : BattleSkillItem
{
	private enum EBattleSkillExploreItem
	{
		PointEventButton = 14
	}

	private UUIButtonComponent? CustomPointEventButton;

	private int? LongPressTouchId;

	protected override UUIButtonComponent? GetPointEventButton()
	{
		return CustomPointEventButton;
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((14, typeof(UUIButtonComponent)));
	}

	public override void Initialize(object? param = null)
	{
		CustomPointEventButton = GetButton(14);
		EventSystem.Instance.Add(EEventName.GuideTouchIdInject, (Delegate)new Action<int, AActor>(OnGuideTouchIdInject));
		base.Initialize(param);
	}

	public override void Reset()
	{
		CustomPointEventButton = null;
		EventSystem.Instance.Remove(EEventName.GuideTouchIdInject, (Delegate)new Action<int, AActor>(OnGuideTouchIdInject));
		base.Reset();
	}

	private void OnGuideTouchIdInject(int touchId, AActor actor)
	{
		if (!IsLongPress && ((UActorComponent)CustomPointEventButton).GetOwner() == actor)
		{
			LongPressTouchId = touchId;
		}
	}

	protected override void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification inputIdentification)
	{
		if (!IsLongPress)
		{
			int num = int.Parse(touchIdName);
			TouchFingerData? touchFingerData = TouchFingerManager.Instance.GetTouchFingerData((EFingerIndex)num);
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
			if (val != null && ((UActorComponent)val).GetOwner() == ((UActorComponent)CustomPointEventButton).GetOwner())
			{
				LongPressTouchId = num;
			}
		}
	}

	protected override bool IsNeedLongPress()
	{
		return SkillButtonData.IsEnableLongPress();
	}

	protected override void OnSkillButtonPressed()
	{
		BattleUiModel.Instance.IsLongPressExploreButton = false;
		base.OnSkillButtonPressed();
	}

	protected override void OnLongPressButton()
	{
		base.OnLongPressButton();
		BattleUiModel.Instance.IsLongPressExploreButton = true;
		if (LongPressTouchId.HasValue)
		{
			OpenRouletteMainView(LongPressTouchId.Value);
			LongPressTouchId = null;
		}
	}

	protected virtual void OpenRouletteMainView(int touchId)
	{
		RouletteMainViewProxyBase currentRouletteMainViewProxy = RouletteController.Instance.GetCurrentRouletteMainViewProxy();
		currentRouletteMainViewProxy.TouchId = touchId;
		RouletteController.Instance.OpenRouletteMainView(currentRouletteMainViewProxy);
	}
}
