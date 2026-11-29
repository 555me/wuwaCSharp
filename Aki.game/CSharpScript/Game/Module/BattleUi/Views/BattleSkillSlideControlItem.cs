using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.NewWorld.Character.Role.Mecha.Utils;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillSlideControlItem : UiPanelBase
{
	private enum EChildItem
	{
		DragItem,
		AniArrowIn,
		AniArrowOut
	}

	private const double CHECK_IN_TOUCH_INTERVAL = 500.0;

	private readonly BattleUiTweenAnimPlayer tweenAnimPlayer = new BattleUiTweenAnimPlayer();

	public bool TargetActive;

	private bool IsFirstShow = true;

	private string? LastInputAction;

	private double NextCheckInTouchTime;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		tweenAnimPlayer.InitTweenAnim(1, GetItem(1));
		tweenAnimPlayer.InitTweenAnim(2, GetItem(2));
		SetComponentActive(TargetActive);
	}

	protected override void OnBeforeShow()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		base.OnBeforeShow();
		BattleUiSlideControlData slideControlData = BattleUiModel.Instance.SlideControlData;
		RootItem.SetAnchorOffset(slideControlData.Position.ToUeVector2D(false));
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.SlideControl, new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[3]
		{
			EBattleUiChild.Formation,
			EBattleUiChild.SkillButton,
			EBattleUiChild.MechaMobileSkillButton
		}), bVisible: false);
		tweenAnimPlayer.StopTweenAnim(2);
		tweenAnimPlayer.PlayTweenAnim(1);
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		InputAction(null);
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.SlideControl, new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[3]
		{
			EBattleUiChild.Formation,
			EBattleUiChild.SkillButton,
			EBattleUiChild.MechaMobileSkillButton
		}), bVisible: true);
		tweenAnimPlayer.StopTweenAnim(1);
		tweenAnimPlayer.PlayTweenAnim(2);
	}

	public void SetComponentActive(bool visibility)
	{
		if (TargetActive != visibility || IsFirstShow)
		{
			TargetActive = visibility;
			if (!InAsyncLoading())
			{
				IsFirstShow = false;
				SetActive(visibility);
			}
		}
	}

	public void Tick(float delta)
	{
		if (!IsShowOrShowing)
		{
			return;
		}
		if (!CheckInTouch())
		{
			BattleUiModel.Instance.SlideControlData.ForceStop();
			return;
		}
		Vector2D touchMoveDir = BattleUiModel.Instance.SlideControlData.TouchMoveDir;
		if (touchMoveDir.Y <= -10.0)
		{
			InputAction(MechaFunctionUtils.CurrentIsOnMecha() ? "机甲跳跃" : "跳跃");
		}
		else if (touchMoveDir.Y > 10.0)
		{
			InputAction(MechaFunctionUtils.CurrentIsOnMecha() ? "机甲下降" : "下降");
		}
		else
		{
			InputAction(null);
		}
	}

	private void InputAction(string? inputAction)
	{
		if (LastInputAction == inputAction)
		{
			return;
		}
		if (LastInputAction != null)
		{
			InputDistributeController.Instance.InputAction(LastInputAction, bPress: false);
			LastInputAction = null;
			return;
		}
		if (inputAction != null)
		{
			InputDistributeController.Instance.InputAction(inputAction, bPress: true);
		}
		LastInputAction = inputAction;
	}

	private bool CheckInTouch()
	{
		if (Time.Instance.Now < NextCheckInTouchTime)
		{
			return true;
		}
		NextCheckInTouchTime = Time.Instance.Now + 500.0;
		int touchId = BattleUiModel.Instance.SlideControlData.TouchId;
		return Global.CharacterController?.IsInTouch(touchId) ?? false;
	}
}
