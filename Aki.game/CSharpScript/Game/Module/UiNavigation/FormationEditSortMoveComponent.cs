using System;
using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class FormationEditSortMoveComponent : FormationEditSortBaseComponent, IStaticVariableResetter
{
	private const float AXIS_PRESS_THRESHOLD = 0.7f;

	private const float AXIS_RELEASE_THRESHOLD = 0.2f;

	private const float FIRST_REPEAT_DELAY = 500f;

	private const float REPEAT_INTERVAL = 200f;

	private static FormationEditSortMoveComponent? ActiveComponent;

	private int MoveDirection;

	private TimerHandle? RepeatTimer;

	static FormationEditSortMoveComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public FormationEditSortMoveComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		StartMove((config.AxisDirection != 1) ? 1 : (-1));
	}

	protected override void OnRelease(HotKeyMap config)
	{
		StopMove();
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (!(axisName != GetAxisName()))
		{
			float num = Math.Abs(value);
			if (num <= 0.2f)
			{
				StopMove();
			}
			else if (!(num < 0.7f))
			{
				StartMove((!(value > 0f)) ? 1 : (-1));
			}
		}
	}

	protected override void OnFinishInputAxis(string axisName)
	{
		StopMove();
	}

	protected override void OnUnRegisterMe()
	{
		StopMove();
	}

	protected override void OnClear()
	{
		StopMove();
	}

	protected override bool IsVisibleSelf()
	{
		return FormationEditSortController.IsSortMode;
	}

	private void StartMove(int direction)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		FormationEditSortMoveComponent activeComponent = ActiveComponent;
		if ((activeComponent == null || activeComponent == this) && MoveDirection != direction)
		{
			MoveDirection = direction;
			ActiveComponent = this;
			ClearRepeatTimer();
			MoveSort();
			if (CanContinueMove())
			{
				RepeatTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)StartRepeat, 500f, (Stat)null, (string)null, true, 1f);
			}
		}
	}

	private void StartRepeat(float _)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		RepeatTimer = null;
		if (!CanContinueMove())
		{
			StopMove();
			return;
		}
		MoveSort();
		RepeatTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)MoveSort, 200f, 1f, (Stat)null, (string)null, true);
	}

	private void MoveSort(float _ = 0f)
	{
		if (!CanContinueMove())
		{
			StopMove();
		}
		else
		{
			FormationEditSortController.MoveSort(MoveDirection);
		}
	}

	private bool CanContinueMove()
	{
		if (ActiveComponent == this && MoveDirection != 0 && IsHotKeyActive())
		{
			return FormationEditSortController.IsSortMode;
		}
		return false;
	}

	private void StopMove()
	{
		MoveDirection = 0;
		ClearRepeatTimer();
		if (ActiveComponent == this)
		{
			ActiveComponent = null;
		}
	}

	private void ClearRepeatTimer()
	{
		if (RepeatTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RepeatTimer);
			RepeatTimer = null;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		ActiveComponent = null;
	}

	public static void ResetStaticDefaultValue()
	{
		ActiveComponent = null;
	}
}
