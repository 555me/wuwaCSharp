using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.SeekTrace.View;

public class SeekTraceJoystickInput
{
	private const double PRESS_THRESHOLD = 0.7;

	private const double RELEASE_THRESHOLD = 0.2;

	private const int FIRST_PRESS_INTERVAL = 500;

	private const int REPEAT_PRESS_INTERVAL = 100;

	private const int RELEASE_INTERVAL = 100;

	private double InputX;

	private double InputY;

	private ESeekTraceMoveDirection AxisDirection;

	private int PressInterval;

	private double RepeatPressTime;

	private InputDistributeDefine.EActionType? TargetActionType;

	private readonly Vector TempVector = Vector.Create();

	private bool IsPress;

	private ESeekTraceMoveDirection ActionDirection;

	private bool IsTickRepeatAction;

	private Action<ESeekTraceMoveDirection>? OnMovePress;

	public void RegisterMovePress(Action<ESeekTraceMoveDirection> onMovePress)
	{
		OnMovePress = onMovePress;
	}

	public void MoveAxisInput(ESeekTraceMoveDirection direction, double value)
	{
		if (direction == ESeekTraceMoveDirection.Up || direction == ESeekTraceMoveDirection.Down)
		{
			InputY = value;
		}
		else
		{
			InputX = value;
		}
	}

	public void Tick(double delta)
	{
		TickAxis(delta);
		if (IsTickRepeatAction)
		{
			RepeatPressHandle(ActionDirection, delta);
		}
	}

	private void TickAxis(double delta)
	{
		if (IsTickRepeatAction)
		{
			return;
		}
		double inputY = InputY;
		double inputX = InputX;
		if (!IsSmallerThenPressThreshold(inputX) || !IsSmallerThenPressThreshold(inputY) || IsPress)
		{
			if (IsSmallerThenReleaseThreshold(inputX) && IsSmallerThenReleaseThreshold(inputY) && IsPress)
			{
				IsPress = false;
				AxisDirection = ESeekTraceMoveDirection.None;
				RepeatPressTime = 0.0;
			}
			else
			{
				HandleDirectionPress(inputX, inputY);
				RepeatPressHandle(AxisDirection, delta);
				IsPress = true;
			}
		}
	}

	private void HandleDirectionPress(double inputX, double inputY)
	{
		bool flag = IsSmallerThenPressThreshold(inputX);
		bool flag2 = IsSmallerThenPressThreshold(inputY);
		if (!(flag & flag2))
		{
			ESeekTraceMoveDirection eSeekTraceMoveDirection = ESeekTraceMoveDirection.Left;
			TempVector.Set(flag ? 0.0 : inputX, flag2 ? 0.0 : inputY, 0.0);
			double angleByVector2D = Vector.GetAngleByVector2D(TempVector);
			if (angleByVector2D >= -143.0 && angleByVector2D < -37.0)
			{
				eSeekTraceMoveDirection = ESeekTraceMoveDirection.Down;
			}
			else if (angleByVector2D >= -37.0 && angleByVector2D < 37.0)
			{
				eSeekTraceMoveDirection = ESeekTraceMoveDirection.Right;
			}
			else if (angleByVector2D >= 37.0 && angleByVector2D < 143.0)
			{
				eSeekTraceMoveDirection = ESeekTraceMoveDirection.Up;
			}
			if (eSeekTraceMoveDirection != AxisDirection)
			{
				AxisDirection = eSeekTraceMoveDirection;
				RepeatPressTime = 0.0;
				PressInterval = 500;
				TargetActionType = InputDistributeDefine.EActionType.Release;
				OnMovePress?.Invoke(eSeekTraceMoveDirection);
			}
		}
	}

	private bool IsSmallerThenPressThreshold(double value)
	{
		return Math.Abs(value) < 0.7;
	}

	private bool IsSmallerThenReleaseThreshold(double value)
	{
		return Math.Abs(value) < 0.2;
	}

	private void RepeatPressHandle(ESeekTraceMoveDirection direction, double delta)
	{
		if (direction == ESeekTraceMoveDirection.None)
		{
			return;
		}
		RepeatPressTime += delta;
		if (TargetActionType == InputDistributeDefine.EActionType.Press)
		{
			if (RepeatPressTime > 100.0)
			{
				RepeatPressTime -= 100.0;
				PressInterval = 100;
				TargetActionType = InputDistributeDefine.EActionType.Release;
				OnMovePress?.Invoke(direction);
			}
		}
		else if (TargetActionType == InputDistributeDefine.EActionType.Release && RepeatPressTime > (double)PressInterval)
		{
			RepeatPressTime -= PressInterval;
			TargetActionType = InputDistributeDefine.EActionType.Press;
		}
	}

	public void MoveActionInput(ESeekTraceMoveDirection direction, bool isPress)
	{
		if (!IsPress && (ActionDirection == ESeekTraceMoveDirection.None || ActionDirection == direction))
		{
			if (isPress)
			{
				ActionDirection = direction;
				IsTickRepeatAction = true;
				TargetActionType = InputDistributeDefine.EActionType.Release;
				RepeatPressTime = 0.0;
				PressInterval = 500;
				OnMovePress?.Invoke(direction);
			}
			else
			{
				ActionDirection = ESeekTraceMoveDirection.None;
				IsTickRepeatAction = false;
				TargetActionType = InputDistributeDefine.EActionType.Press;
			}
		}
	}

	public void ResetMoveActionInput()
	{
		if (ActionDirection != ESeekTraceMoveDirection.None)
		{
			ActionDirection = ESeekTraceMoveDirection.None;
			IsTickRepeatAction = false;
			TargetActionType = InputDistributeDefine.EActionType.Press;
		}
	}
}
