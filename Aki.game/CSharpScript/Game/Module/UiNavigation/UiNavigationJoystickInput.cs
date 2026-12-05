using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class UiNavigationJoystickInput : IStaticVariableResetter
{
	private const float PressThreshold = 0.7f;

	private const float ReleaseThreshold = 0.2f;

	private const float ReleaseDistance = 0.2f;

	private const float FirstPressInterval = 500f;

	private const float RepeatPressInterval = 100f;

	private const float ReleaseInterval = 100f;

	private static string Direction;

	private static float PressInterval;

	private static float RepeatPressTime;

	private static InputDistributeDefine.EActionType? TargetActionType;

	private static Vector? TempVector;

	private static bool IsPress;

	private static string InputActionName;

	private static InputDistributeDefine.EActionType? InputActionType;

	private static bool IsTickRepeatAction;

	private static bool IsTickFirstAction;

	private static float LastLeftJoystickX;

	private static float LastLeftJoystickY;

	private static bool IsCanTrigger;

	private static Dictionary<Action<ENavigationDirectionType>, bool>? _leftJoystickFunctionMap;

	private static IReadOnlyDictionary<string, ENavigationDirectionType>? _typeMap;

	private static Dictionary<Action<ENavigationDirectionType>, bool> LeftJoystickFunctionMap => _leftJoystickFunctionMap;

	private static IReadOnlyDictionary<string, ENavigationDirectionType> TypeMap => _typeMap;

	static UiNavigationJoystickInput()
	{
		Direction = "";
		PressInterval = 0f;
		RepeatPressTime = 0f;
		TargetActionType = null;
		IsPress = false;
		InputActionName = "";
		InputActionType = null;
		IsTickRepeatAction = false;
		IsTickFirstAction = false;
		LastLeftJoystickX = 0f;
		LastLeftJoystickY = 0f;
		IsCanTrigger = false;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void Tick(float delta)
	{
		TickAxis(delta);
		TickFirstAction(delta);
		TickAction(delta);
	}

	private static void TickAxis(float delta)
	{
		if (IsTickRepeatAction)
		{
			return;
		}
		float axisValue = InputDistributeModel.Instance.GetAxisValue("NavigationTopDown");
		float axisValue2 = InputDistributeModel.Instance.GetAxisValue("NavigationLeftRight");
		bool flag = IsSmallerThenPressThreshold(axisValue2);
		bool flag2 = IsSmallerThenPressThreshold(axisValue);
		if ((flag & flag2) && !IsPress)
		{
			return;
		}
		if (IsPress)
		{
			HandleCanTriggerTag(axisValue2, axisValue);
			bool flag3 = IsSmallerThenReleaseThreshold(axisValue2);
			bool flag4 = IsSmallerThenReleaseThreshold(axisValue);
			if (flag3 & flag4)
			{
				IsPress = false;
				TriggerLeftJoystickFunction();
				DirectionRelease();
				return;
			}
		}
		HandleDirectionPress(axisValue2, axisValue);
		RepeatPressHandle(Direction, delta);
		LastLeftJoystickX = axisValue2;
		LastLeftJoystickY = axisValue;
		IsPress = true;
	}

	private static void TickFirstAction(float delta)
	{
		if (IsTickFirstAction)
		{
			UiNavigationLogic.ExecuteInputNavigation(InputActionName, InputActionType.Value);
			IsTickFirstAction = false;
			if (InputActionType == InputDistributeDefine.EActionType.Release)
			{
				InputActionName = "";
			}
		}
	}

	private static void TickAction(float delta)
	{
		if (IsTickRepeatAction)
		{
			RepeatPressHandle(InputActionName, delta);
		}
	}

	private static void HandleDirectionPress(float leftJoystickX, float leftJoystickY)
	{
		bool flag = IsSmallerThenPressThreshold(leftJoystickX);
		bool flag2 = IsSmallerThenPressThreshold(leftJoystickY);
		if (!(flag & flag2))
		{
			float num = (flag ? 0f : leftJoystickX);
			float num2 = (flag2 ? 0f : leftJoystickY);
			TempVector.Set((double)num, (double)num2, 0.0);
			double angleByVector2D = Vector.GetAngleByVector2D(TempVector);
			if (angleByVector2D >= -143.0 && angleByVector2D < -37.0)
			{
				DirectionPress("UI方向下");
			}
			else if (angleByVector2D >= -37.0 && angleByVector2D < 37.0)
			{
				DirectionPress("UI方向右");
			}
			else if (angleByVector2D >= 37.0 && angleByVector2D < 143.0)
			{
				DirectionPress("UI方向上");
			}
			else
			{
				DirectionPress("UI方向左");
			}
		}
	}

	private static bool IsSmallerThenPressThreshold(float value)
	{
		return Math.Abs(value) < 0.7f;
	}

	private static bool IsSmallerThenReleaseThreshold(float value)
	{
		return Math.Abs(value) < 0.2f;
	}

	private static void DirectionPress(string direction)
	{
		if (!(direction == Direction))
		{
			Direction = direction;
			IsCanTrigger = false;
			RepeatPressTime = 0f;
			PressInterval = 500f;
			TargetActionType = InputDistributeDefine.EActionType.Release;
			UiNavigationLogic.ExecuteInputNavigation(Direction, InputDistributeDefine.EActionType.Press);
		}
	}

	private static void DirectionRelease()
	{
		if (!string.IsNullOrEmpty(Direction))
		{
			string direction = Direction;
			Direction = "";
			RepeatPressTime = 0f;
			LastLeftJoystickX = 0f;
			LastLeftJoystickY = 0f;
			IsCanTrigger = false;
			UiNavigationLogic.ExecuteInputNavigation(direction, InputDistributeDefine.EActionType.Release);
		}
	}

	private static void RepeatPressHandle(string actionName, float delta)
	{
		if (string.IsNullOrEmpty(actionName))
		{
			return;
		}
		RepeatPressTime += delta;
		if (TargetActionType == InputDistributeDefine.EActionType.Press)
		{
			if (RepeatPressTime > 100f)
			{
				RepeatPressTime -= 100f;
				PressInterval = 100f;
				TargetActionType = InputDistributeDefine.EActionType.Release;
				UiNavigationLogic.ExecuteInputNavigation(actionName, InputDistributeDefine.EActionType.Press);
			}
		}
		else if (TargetActionType == InputDistributeDefine.EActionType.Release && RepeatPressTime > PressInterval)
		{
			RepeatPressTime -= PressInterval;
			TargetActionType = InputDistributeDefine.EActionType.Press;
			UiNavigationLogic.ExecuteInputNavigation(actionName, InputDistributeDefine.EActionType.Release);
		}
	}

	private static void HandleCanTriggerTag(float leftJoystickX, float leftJoystickY)
	{
		float num;
		float num2;
		if (Direction == "UI方向右" || Direction == "UI方向上")
		{
			num = LastLeftJoystickX - leftJoystickX;
			num2 = LastLeftJoystickY - leftJoystickY;
		}
		else
		{
			num = leftJoystickX - LastLeftJoystickX;
			num2 = leftJoystickY - LastLeftJoystickY;
		}
		if (num > 0.2f || num2 > 0.2f)
		{
			IsCanTrigger = true;
		}
	}

	private static void TriggerLeftJoystickFunction()
	{
		if (IsCanTrigger)
		{
			if (string.IsNullOrEmpty(Direction))
			{
				return;
			}
			ENavigationDirectionType obj = TypeMap[Direction];
			foreach (KeyValuePair<Action<ENavigationDirectionType>, bool> item in LeftJoystickFunctionMap)
			{
				if (!item.Value)
				{
					item.Key(obj);
				}
			}
		}
		foreach (Action<ENavigationDirectionType> item2 in new List<Action<ENavigationDirectionType>>(LeftJoystickFunctionMap.Keys))
		{
			LeftJoystickFunctionMap[item2] = false;
		}
	}

	public static void RegisterLeftJoystickFunction(Action<ENavigationDirectionType> callback)
	{
		LeftJoystickFunctionMap[callback] = IsPress;
	}

	public static void UnRegisterLeftJoystickFunction(Action<ENavigationDirectionType> callback)
	{
		LeftJoystickFunctionMap.Remove(callback);
	}

	public static void TriggerActionInputTick(string actionName, InputDistributeDefine.EActionType actionType)
	{
		if (!IsPress && (string.IsNullOrEmpty(InputActionName) || !(InputActionName != actionName)))
		{
			if (actionType == InputDistributeDefine.EActionType.Press)
			{
				InputActionName = actionName;
				InputActionType = actionType;
				IsTickFirstAction = true;
				IsTickRepeatAction = true;
				TargetActionType = InputDistributeDefine.EActionType.Release;
				RepeatPressTime = 0f;
				PressInterval = 500f;
			}
			else
			{
				InputActionName = actionName;
				InputActionType = actionType;
				IsTickFirstAction = true;
				IsTickRepeatAction = false;
				TargetActionType = InputDistributeDefine.EActionType.Press;
			}
		}
	}

	public static void ResetJoystickActionInput()
	{
		if (!string.IsNullOrEmpty(InputActionName))
		{
			Log.Instance.Info((ELogModule)149, (ELogAuthor)10, "ResetJoystickActionInput", default(ReadOnlySpan<(string, object)>));
			UiNavigationLogic.ExecuteInputNavigation(InputActionName, InputDistributeDefine.EActionType.Release);
			InputActionName = "";
			IsTickRepeatAction = false;
			InputActionType = null;
			IsTickFirstAction = false;
			TargetActionType = InputDistributeDefine.EActionType.Press;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		TempVector = new Vector();
		_leftJoystickFunctionMap = new Dictionary<Action<ENavigationDirectionType>, bool>();
		_typeMap = new Dictionary<string, ENavigationDirectionType>
		{
			{
				"UI方向下",
				ENavigationDirectionType.Down
			},
			{
				"UI方向右",
				ENavigationDirectionType.Right
			},
			{
				"UI方向上",
				ENavigationDirectionType.Up
			},
			{
				"UI方向左",
				ENavigationDirectionType.Left
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		Direction = "";
		PressInterval = 0f;
		RepeatPressTime = 0f;
		TargetActionType = null;
		IsPress = false;
		InputActionName = "";
		InputActionType = null;
		IsTickRepeatAction = false;
		IsTickFirstAction = false;
		LastLeftJoystickX = 0f;
		LastLeftJoystickY = 0f;
		IsCanTrigger = false;
		TempVector = null;
		_leftJoystickFunctionMap = null;
		_typeMap = null;
	}
}
