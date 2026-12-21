using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.LevelGamePlay.SceneInteractEntityPart.Input;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input.BattleInputData;
using CSharpScript.Game.Input.InputActionLogic;
using CSharpScript.Game.Input.InputDataTypeCreator;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField.Input;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using UnrealEngine;

namespace CSharpScript.Game.Input;

[Controller(0)]
public class InputController : ControllerBase
{
	private const int KEY_RELEASED_TIME = -1;

	private readonly Stat PostProcessInputStat = Stat.Create("InputController.PostProcessInput", "", "");

	private readonly Stat HandleInputAxisStat = Stat.Create("InputController.HandleInputAxis", "", "");

	private readonly Stat HandleHoldStat = Stat.Create("InputController.HandleHold", "", "");

	private readonly Stat UnBindInputDataStat = Stat.Create("InputController.UnBindInputData", "", "");

	private readonly Stat HandleBindInputDataStat = Stat.Create("InputController.HandleBindInputData", "", "");

	private readonly Stat BindInputDataStat = Stat.Create("InputController.BindInputData", "", "");

	private readonly Stat AddViewHotKeyActionByTypeStat = Stat.Create("InputController.AddViewHotKeyActionByType", "", "");

	private readonly Stat SwitchKeysByBindingTypeStat = Stat.Create("InputController.SwitchKeysByBindingType", "", "");

	private bool CanMoveFront = true;

	private bool CanMoveBack = true;

	private bool CanMoveLeft = true;

	private bool CanMoveRight = true;

	private HashSet<EInputAxis> AutoClearAxisSet = new HashSet<EInputAxis>();

	private static InputController? _Instance;

	public InputModel? Model => InputModel.Instance;

	public static InputController Instance => _Instance;

	public bool IsAllMoveEnable()
	{
		if (CanMoveFront && CanMoveBack && CanMoveLeft)
		{
			return CanMoveRight;
		}
		return false;
	}

	public void InitializeEnvironment()
	{
		InputDataTypeCreatorFactory.Initialize();
		InputActionLogicFactory.Initialize();
		if (Info.Instance.UseFastInputCallback)
		{
			UKuroInputDelegateLibrary.InitializeEnvironment();
		}
		if (Info.Instance.AxisInputOptimize)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Kuro.Input.AxisOptimize 1", (APlayerController)null);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Kuro.Input.AxisOptimize 0", (APlayerController)null);
		}
	}

	protected override bool OnInit()
	{
		AddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		return true;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnCloseLoadingView, (Action)OnCloseLoadingView);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnSequenceNetworkStart);
		EventSystem.Instance.Add(EEventName.ForceReleaseInput, (Delegate)new Action<string>(OnForceReleaseInput));
		EventSystem.Instance.Add<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnInputDistributeTagChanged);
		EventSystem.Instance.Add<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
		EventSystem.Instance.Add<string, int?>(EEventName.RefreshInputData, OnRefreshInputData);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCloseLoadingView, (Action)OnCloseLoadingView);
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnSequenceNetworkStart));
		EventSystem.Instance.Remove(EEventName.OnInputDistributeTagChanged, (Delegate)new Action<IReadOnlyList<InputDistributeTag>>(OnInputDistributeTagChanged));
		EventSystem.Instance.Remove(EEventName.ForceReleaseInput, (Delegate)new Action<string>(OnForceReleaseInput));
		EventSystem.Instance.Remove(EEventName.OnInstanceChange, (Delegate)new Action<int, int>(OnInstanceChange));
		EventSystem.Instance.Remove(EEventName.RefreshInputData, (Delegate)new Action<string, int?>(OnRefreshInputData));
	}

	private void OnInputCameraAxis(string axisName, float value, InputIdentification inputIdentification)
	{
		InputModel model = Model;
		if (model == null)
		{
			return;
		}
		CSharpScript.Game.Input.BattleInputData.BattleInputData currentInputData = model.GetCurrentInputData();
		if (currentInputData == null)
		{
			return;
		}
		EInputAxis? inputAxis = inputIdentification.GetInputAxis(currentInputData);
		if (inputAxis.HasValue)
		{
			InputAxis(inputAxis.Value, value, autoClear: false);
			APlayerController characterController = (APlayerController)(object)Global.CharacterController;
			if (characterController != null && value > 0f && inputAxis.Value != EInputAxis.Zoom && Info.Instance.IsInKeyBoard() && !characterController.bShowMouseCursor)
			{
				InputManager.Instance.MoveCursorToCenter();
			}
		}
	}

	private void OnInputMoveAxis(string axisName, float value, InputIdentification inputIdentification)
	{
		InputModel model = Model;
		if (model == null)
		{
			return;
		}
		CSharpScript.Game.Input.BattleInputData.BattleInputData currentInputData = model.GetCurrentInputData();
		if (currentInputData != null)
		{
			EInputAxis? inputAxis = inputIdentification.GetInputAxis(currentInputData);
			if (inputAxis.HasValue)
			{
				InputAxis(inputAxis.Value, value, autoClear: false);
			}
		}
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		EInputState state = ((actionType == InputDistributeDefine.EActionType.Press) ? EInputState.Press : EInputState.Release);
		InputModel model = Model;
		if (model == null)
		{
			return;
		}
		CSharpScript.Game.Input.BattleInputData.BattleInputData currentInputData = model.GetCurrentInputData();
		if (currentInputData != null)
		{
			EInputAction? inputAction = inputIdentification.GetInputAction(currentInputData);
			if (inputAction.HasValue)
			{
				ApplyInputAction(inputAction.Value, state);
			}
		}
	}

	public void BindInputActions(List<string> actionNames)
	{
		InputDistributeController.Instance.BindActions(actionNames, OnInputAction);
	}

	public void UnBindInputActions(List<string> actionNames)
	{
		InputDistributeController.Instance.UnBindActions(actionNames, OnInputAction);
	}

	public void BindInputMoveAxes(List<string> axisNames)
	{
		InputDistributeController.Instance.BindAxes(axisNames, OnInputMoveAxis);
	}

	public void UnBindInputMoveAxes(List<string> axisNames)
	{
		InputDistributeController.Instance.UnBindAxes(axisNames, OnInputMoveAxis);
	}

	private void OnSequenceNetworkStart(PlotInfo plotInfo)
	{
		bool flag = plotInfo.PlotLevel == EPlotLevel.LevelD || plotInfo.PlotLevel == EPlotLevel.LevelE;
		InputModel model = Model;
		if (model == null)
		{
			return;
		}
		EInputDataType currentInputDataType = model.GetCurrentInputDataType();
		foreach (KeyValuePair<EInputAction, float> pressTime in model.GetPressTimes())
		{
			EInputAction key = pressTime.Key;
			if (flag)
			{
				InputActionLogicBase inputActionLogic = InputActionLogicFactory.GetInputActionLogic(key);
				if (inputActionLogic != null && !inputActionLogic.IsAllowReleaseInput(currentInputDataType))
				{
					continue;
				}
			}
			InputAction(key, EInputState.Release);
		}
	}

	private void OnCloseLoadingView()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		if ((int)Info.Instance.PlatformType == 1 || Platform.Instance.CloudGamePlatform == ECloudGamePlatformExtensions.ToEnumString((ECloudGamePlatform)1) || Platform.Instance.CloudGamePlatform == ECloudGamePlatformExtensions.ToEnumString((ECloudGamePlatform)2))
		{
			int num = 0;
			int num2 = 0;
			UKuroStaticLibrary.SetInputKeyDeadZone((UObject)(object)Global.CharacterController, num2, new FKey
			{
				KeyName = new FName((string)EKey.Gamepad_LeftY)
			}, (float)num);
			UKuroStaticLibrary.SetInputKeyDeadZone((UObject)(object)Global.CharacterController, num2, new FKey
			{
				KeyName = new FName((string)EKey.Gamepad_RightX)
			}, (float)num);
			UKuroStaticLibrary.SetInputKeyDeadZone((UObject)(object)Global.CharacterController, num2, new FKey
			{
				KeyName = new FName((string)EKey.Gamepad_RightY)
			}, (float)num);
			UKuroStaticLibrary.SetInputKeyDeadZone((UObject)(object)Global.CharacterController, num2, new FKey
			{
				KeyName = new FName((string)EKey.Gamepad_LeftX)
			}, (float)num);
		}
	}

	private void OnForceReleaseInput(string reason)
	{
		if (!string.IsNullOrEmpty(reason))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)7, "强制释放所有按键", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		}
		InputModel model = Model;
		if (model == null)
		{
			return;
		}
		EInputDataType currentInputDataType = model.GetCurrentInputDataType();
		foreach (KeyValuePair<EInputAction, float> pressTime in model.GetPressTimes())
		{
			EInputAction key = pressTime.Key;
			InputActionLogicBase inputActionLogic = InputActionLogicFactory.GetInputActionLogic(key);
			if (inputActionLogic == null || inputActionLogic.IsAllowReleaseInput(currentInputDataType))
			{
				InputAction(key, EInputState.Release);
			}
		}
	}

	private void ForceClearAxisInput(string reason)
	{
		if (reason.Length > 0)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)17, "强制清理所有轴输入", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		}
		if (Model == null)
		{
			return;
		}
		Dictionary<EInputAxis, float> axisValues = Model.GetAxisValues();
		List<IInputHandler> handlers = Model.GetHandlers();
		foreach (KeyValuePair<EInputAxis, float> item in axisValues)
		{
			EInputAxis key = item.Key;
			if (item.Value == 0f)
			{
				continue;
			}
			axisValues[key] = 0f;
			foreach (IInputHandler item2 in handlers)
			{
				item2.ClearSingleAxisInput(key, nextFrame: false);
			}
		}
	}

	private void TryUnBindCurrentInputData()
	{
		InputModel model = Model;
		if (model != null)
		{
			CSharpScript.Game.Input.BattleInputData.BattleInputData currentInputData = model.GetCurrentInputData();
			if (currentInputData != null)
			{
				string[] actionNameList = currentInputData.GetActionNameList();
				string[] moveAxisList = currentInputData.GetMoveAxisList();
				string[] cameraAxisList = currentInputData.GetCameraAxisList();
				InputDistributeController.Instance.UnBindActions(actionNameList, OnInputAction);
				InputDistributeController.Instance.UnBindAxes(moveAxisList, OnInputMoveAxis);
				InputDistributeController.Instance.UnBindAxes(cameraAxisList, OnInputCameraAxis);
				InputManager.Instance.RemoveViewHotKeyActionByType(currentInputData.Type);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("输入数据类型", currentInputData.Type);
				buffer[1] = ("actionNameList", actionNameList);
				buffer[2] = ("moveAxisNameList", moveAxisList);
				buffer[3] = ("cameraAxisNameList", cameraAxisList);
				instance.Info((ELogModule)31, (ELogAuthor)10, "InstanceChange解除绑定", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void HandleBindInputData(EInputDataType inputDataType)
	{
		InputModel model = Model;
		if (model != null)
		{
			model.SetCurrentInputDataType(inputDataType);
			CSharpScript.Game.Input.BattleInputData.BattleInputData currentInputData = model.GetCurrentInputData();
			if (currentInputData != null)
			{
				string[] actionNameList = currentInputData.GetActionNameList();
				string[] moveAxisList = currentInputData.GetMoveAxisList();
				string[] cameraAxisList = currentInputData.GetCameraAxisList();
				InputDistributeController.Instance.BindActions(actionNameList, OnInputAction);
				InputDistributeController.Instance.BindAxes(moveAxisList, OnInputMoveAxis);
				InputDistributeController.Instance.BindAxes(cameraAxisList, OnInputCameraAxis);
				InputManager.Instance.AddViewHotKeyActionByType(currentInputData.Type);
				InputSettingsManager.Instance.SwitchKeysByBindingType(currentInputData.KeyBindingType, isGameplaySwitch: true);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("输入数据类型", currentInputData.Type);
				buffer[1] = ("actionNameList", actionNameList);
				buffer[2] = ("moveAxisNameList", moveAxisList);
				buffer[3] = ("cameraAxisNameList", cameraAxisList);
				instance.Info((ELogModule)31, (ELogAuthor)10, "InstanceChange绑定输入", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void TryBindInputData(int instanceId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
		if (instance == null)
		{
			return;
		}
		Nullable config = instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			int instSubType = value.InstSubType;
			value = config.Value;
			CSharpScript.Game.Input.InputDataTypeCreator.InputDataTypeCreator inputDataCreator = InputDataTypeCreatorFactory.GetInputDataCreator((EDungeonSubType)instSubType, (EWorldDungeonSubType)value.WorldDungeonSubType);
			if (inputDataCreator != null)
			{
				EInputDataType inputDataType = inputDataCreator.GetInputDataType();
				HandleBindInputData(inputDataType);
			}
		}
	}

	private void TryRefreshInputData(int instanceId)
	{
		TryUnBindCurrentInputData();
		TryBindInputData(instanceId);
	}

	private void OnInstanceChange(int lastInstanceId, int newInstanceId)
	{
		TryRefreshInputData(newInstanceId);
	}

	private void OnRefreshInputData(string reason, int? type)
	{
		if (type == 1)
		{
			OnForceReleaseInput("OnRefreshInputData");
		}
		else if (type == 2)
		{
			ForceClearAxisInput("OnRefreshInputData");
		}
		else
		{
			OnForceReleaseInput("OnRefreshInputData");
			ForceClearAxisInput("OnRefreshInputData");
		}
		CreatureModel instance = CreatureModel.Instance;
		if (instance != null)
		{
			int instanceId = instance.GetInstanceId();
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("原因", reason);
			buffer[1] = ("当前副本id", instanceId);
			instance2.Info((ELogModule)31, (ELogAuthor)10, "刷新当前绑定输入", (ReadOnlySpan<(string, object)>)buffer);
			TryRefreshInputData(instanceId);
		}
	}

	private void OnInputDistributeTagChanged(IReadOnlyList<InputDistributeTag> inputDistributeTags)
	{
		InputDistributeModel instance = InputDistributeModel.Instance;
		if (instance == null)
		{
			return;
		}
		InputModel model = Model;
		if (model == null)
		{
			return;
		}
		foreach (KeyValuePair<EInputAction, float> pressTime in model.GetPressTimes())
		{
			EInputAction key = pressTime.Key;
			string actionInputDistributeTagName = instance.GetActionInputDistributeTagName(pressTime.Key.Name);
			if (!string.IsNullOrEmpty(actionInputDistributeTagName) && !instance.IsTagMatchAnyCurrentInputTag(actionInputDistributeTagName) && !instance.IsPreventIgnoredAction(pressTime.Key.Name))
			{
				InputAction(key, EInputState.Release);
			}
		}
		model.NextFrameRefreshAxisValues();
	}

	public void GmSwitchBattleInputData(EInputDataType inputDataType)
	{
		TryUnBindCurrentInputData();
		HandleBindInputData(inputDataType);
	}

	public void AddInputHandler(IInputHandler handler)
	{
		Model?.AddInputHandler(handler);
	}

	public void RemoveInputHandler(IInputHandler handler)
	{
		Model?.RemoveInputHandler(handler);
	}

	public void InputAction(EInputAction action, EInputState state)
	{
		InputDistributeModel instance = InputDistributeModel.Instance;
		if (instance == null || instance.ProtectedHeldActions?.Contains(action.Name) != true)
		{
			ApplyInputAction(action, state);
		}
	}

	private void ApplyInputAction(EInputAction action, EInputState state)
	{
		if ((EInputAction.锁定目标 == action && !FunctionModel.Instance.IsOpen(10031)) || (EInputAction.下降 == action && EInputState.Press == state && !AllowLeftThumbstick()))
		{
			return;
		}
		InputModel model = Model;
		if (model == null)
		{
			return;
		}
		Dictionary<EInputAction, float> pressTimes = model.GetPressTimes();
		switch (state)
		{
		case EInputState.Press:
		{
			model.SetHoldTime(action);
			float time2 = (pressTimes[action] = (float)Time.Instance.WorldTimeSeconds);
			List<IInputHandler> handlers2 = model.GetHandlers();
			for (int j = 0; j < handlers2.Count; j++)
			{
				IInputHandler inputHandler2 = handlers2[j];
				InputFilter inputFilter2 = inputHandler2.GetInputFilter();
				if (!inputFilter2.BlockAction(action))
				{
					if (inputFilter2.ListenToAction(action))
					{
						inputHandler2.HandlePressEvent(action, time2);
					}
					continue;
				}
				break;
			}
			break;
		}
		case EInputState.Release:
		{
			if (!pressTimes.TryGetValue(action, out var value))
			{
				value = -1f;
			}
			if (value == -1f)
			{
				break;
			}
			float time = QueryHoldTimeAccumulate(action);
			model.SetHoldTime(action, -1f);
			pressTimes[action] = -1f;
			List<IInputHandler> handlers = model.GetHandlers();
			for (int i = 0; i < handlers.Count; i++)
			{
				IInputHandler inputHandler = handlers[i];
				InputFilter inputFilter = inputHandler.GetInputFilter();
				if (!inputFilter.BlockAction(action))
				{
					if (inputFilter.ListenToAction(action))
					{
						inputHandler.HandleReleaseEvent(action, time);
					}
					continue;
				}
				break;
			}
			break;
		}
		}
	}

	private bool AllowLeftThumbstick()
	{
		if (Info.Instance.IsInGamepad())
		{
			return SkillButtonUiModel.Instance.GamepadOccupyData.GetOccupyLeftThumbstick() < EOccupyLeftThumbstickType.Interact;
		}
		return true;
	}

	public void SetMoveControlEnabled(bool bFront, bool bBack, bool bLeft, bool bRight)
	{
		CanMoveFront = bFront;
		CanMoveBack = bBack;
		CanMoveLeft = bLeft;
		CanMoveRight = bRight;
		if (!Info.Instance.AxisInputOptimize)
		{
			return;
		}
		InputModel model = Model;
		if (model == null)
		{
			return;
		}
		model.NextFrameRefreshAxisValues();
		if (bFront & bBack & bLeft & bRight)
		{
			return;
		}
		Dictionary<EInputAxis, float> axisValues = model.GetAxisValues();
		List<IInputHandler> handlers = model.GetHandlers();
		if (!bFront || !bBack)
		{
			axisValues[EInputAxis.MoveForward] = 0f;
			for (int i = 0; i < handlers.Count; i++)
			{
				handlers[i].ClearSingleAxisInput(EInputAxis.MoveForward, nextFrame: false);
			}
		}
		if (!bRight || !bLeft)
		{
			axisValues[EInputAxis.MoveRight] = 0f;
			for (int j = 0; j < handlers.Count; j++)
			{
				handlers[j].ClearSingleAxisInput(EInputAxis.MoveRight, nextFrame: false);
			}
		}
	}

	public void InputAxis(EInputAxis axis, float value, bool autoClear = true)
	{
		InputModel model = Model;
		if (model == null)
		{
			return;
		}
		Dictionary<EInputAxis, float> axisValues = model.GetAxisValues();
		if (Info.Instance.AxisInputOptimize)
		{
			if (autoClear)
			{
				AutoClearAxisSet.Add(axis);
			}
			if (axisValues.TryGetValue(axis, out var value2) && value2 == value)
			{
				return;
			}
		}
		else if (value == 0f && axisValues.ContainsKey(axis))
		{
			return;
		}
		if (InputModel.Instance.IsOpenInputAxisLog && axis == (EInputAxis)3)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("axis", axis);
			buffer[1] = ("value", value);
			instance.Info((ELogModule)31, (ELogAuthor)10, "[InputLog][InputController]开始接收输入", (ReadOnlySpan<(string, object)>)buffer);
		}
		if ((!(axis == EInputAxis.MoveForward) || ((CanMoveFront || !(value > 0f)) && (CanMoveBack || !(value < 0f)))) && (!(axis == EInputAxis.MoveRight) || ((CanMoveRight || !(value > 0f)) && (CanMoveLeft || !(value < 0f)))))
		{
			axisValues[axis] = value;
			if (InputModel.Instance.IsOpenInputAxisLog)
			{
				Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputLog][InputController]完成接收输入", new ReadOnlySpan<(string, object)>(("axisSet", (object)axisValues)));
			}
		}
	}

	public void PreProcessInput(float deltaTime, bool gamePaused)
	{
		InputModel model = Model;
		if (model != null)
		{
			List<IInputHandler> handlers = model.GetHandlers();
			for (int i = 0; i < handlers.Count; i++)
			{
				handlers[i].PreProcessInput(deltaTime, gamePaused);
			}
		}
	}

	public void PostProcessInput(float deltaTime, bool gamePaused)
	{
		InputModel model = Model;
		if (model == null)
		{
			return;
		}
		List<IInputHandler> handlers = model.GetHandlers();
		foreach (KeyValuePair<EInputAxis, float> axisValue in model.GetAxisValues())
		{
			EInputAxis key = axisValue.Key;
			float value = axisValue.Value;
			for (int i = 0; i < handlers.Count; i++)
			{
				IInputHandler inputHandler = handlers[i];
				InputFilter inputFilter = inputHandler.GetInputFilter();
				if (inputFilter.BlockAxis(key))
				{
					inputHandler.ClearSingleAxisInput(key, nextFrame: false);
					break;
				}
				if (inputFilter.ListenToAxis(key))
				{
					if (InputModel.Instance.IsOpenInputAxisLog && key == (EInputAxis)3)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("axis", key);
						buffer[1] = ("value", value);
						instance.Info((ELogModule)31, (ELogAuthor)10, "[InputLog][InputController]开始处理轴输入", (ReadOnlySpan<(string, object)>)buffer);
					}
					inputHandler.HandleInputAxis(key, value);
				}
			}
		}
		foreach (KeyValuePair<EInputAction, float> holdTime in model.GetHoldTimes())
		{
			EInputAction key2 = holdTime.Key;
			float value2 = holdTime.Value;
			if (value2 == -1f)
			{
				continue;
			}
			float num = InvertDeltaTimeBySelfCenter(deltaTime);
			float num2 = value2 + num;
			model.SetHoldTime(key2, num2);
			for (int j = 0; j < handlers.Count; j++)
			{
				IInputHandler inputHandler2 = handlers[j];
				InputFilter inputFilter2 = inputHandler2.GetInputFilter();
				if (inputFilter2.BlockAction(key2))
				{
					break;
				}
				if (inputFilter2.ListenToAction(key2))
				{
					inputHandler2.HandleHoldEvent(key2, num2);
				}
			}
		}
		try
		{
			for (int k = 0; k < handlers.Count; k++)
			{
				handlers[k].PostProcessInput(deltaTime, gamePaused);
			}
		}
		catch (Exception ex)
		{
			if (ex != null)
			{
				Log.Instance.ErrorWithStack((ELogModule)11, (ELogAuthor)10, "PostProcessInput", ex, new ReadOnlySpan<(string, object)>(("msg", (object)ex.Message)));
			}
			else
			{
				Log.Instance.Error((ELogModule)11, (ELogAuthor)10, "PostProcessInput", new ReadOnlySpan<(string, object)>(("error", (object)ex)));
			}
		}
		finally
		{
		}
		if (!Info.Instance.AxisInputOptimize)
		{
			model.GetAxisValues().Clear();
		}
		else
		{
			foreach (EInputAxis item in AutoClearAxisSet)
			{
				if (model.GetAxisValues().ContainsKey(item))
				{
					model.GetAxisValues().Remove(item);
				}
				for (int l = 0; l < handlers.Count; l++)
				{
					handlers[l].ClearSingleAxisInput(item, nextFrame: true);
				}
			}
			AutoClearAxisSet.Clear();
		}
		if (InputModel.Instance.IsOpenInputAxisLog)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputLog][InputController]开始输入处理完成", default(ReadOnlySpan<(string, object)>));
		}
	}

	public int? QueryCommandPriority(ECommandType commandType)
	{
		return Model?.QueryCommandPriority(commandType);
	}

	public bool IsKeyDown(EInputAction action)
	{
		InputModel model = Model;
		if (model == null)
		{
			return false;
		}
		if (!model.GetPressTimes().TryGetValue(action, out var value))
		{
			return false;
		}
		return value != -1f;
	}

	public float GetKeyDownTime(EInputAction action)
	{
		InputModel model = Model;
		if (model == null)
		{
			return 0f;
		}
		if (!model.GetPressTimes().TryGetValue(action, out var value))
		{
			return 0f;
		}
		if (value != -1f)
		{
			return (float)Math.Max(0.0, Time.Instance.WorldTimeSeconds - (double)value);
		}
		return 0f;
	}

	private float QueryHoldTimeAccumulate(EInputAction action)
	{
		InputModel model = Model;
		if (model == null)
		{
			return -1f;
		}
		float? holdTime = model.GetHoldTime(action);
		if (!holdTime.HasValue || holdTime == -1f)
		{
			return -1f;
		}
		return holdTime.Value;
	}

	private float InvertDeltaTimeBySelfCenter(float deltaTime)
	{
		float num = CharacterModel.Instance?.InverseSelfCenteredTimeDilation ?? 1f;
		return deltaTime * num;
	}

	public void SetForceFeedbackConfig(EGlobalKuroForceFeedbackType feedbackConfig, int globalFeedbackCoef)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		ABasePlayerController.SetKuroForceFeedbackConfig(feedbackConfig, globalFeedbackCoef);
	}

	public void AddInputLayer(int unitId, InputLayer layer)
	{
		layer.UnitId = unitId;
		Model?.AddInputLayer(unitId, layer);
	}

	public void RemoveInputLayer(InputLayer layer)
	{
		Model?.RemoveInputLayer(layer);
	}

	public InputLayer? CreateInputLayer(EInputLayer layerType)
	{
		return layerType switch
		{
			EInputLayer.None => (InputLayer?)null, 
			EInputLayer.Character => new CharacterInputLayer(), 
			EInputLayer.Extra => new ExtraInputLayer(), 
			EInputLayer.Vision => new VisionInputLayer(), 
			EInputLayer.FollowShooter => new FollowShooterInputLayer(), 
			EInputLayer.AceAntiCheat => new AceAntiCheatInputLayer(), 
			EInputLayer.Manipulate => new ManipulateInputLayer(), 
			EInputLayer.ElementalField => new ElementalFieldInputLayer(), 
			EInputLayer.TowerDefense => new TowerDefenseInputLayer(), 
			EInputLayer.SurvivorsRogue => new SurvivorsRogueInputLayer(), 
			EInputLayer.HoldingHands => new HoldingHandsInputLayer(), 
			EInputLayer.Vehicle => new VehicleInputLayer(), 
			EInputLayer.Panoramic => new PanoramicInputLayer(), 
			EInputLayer.OverShoulder => new OverShoulderInputLayer(), 
			EInputLayer.Potato => new PotatoInputLayer(), 
			EInputLayer.Interaction => new InteractionInputLayer(), 
			EInputLayer.EntityPartInteraction => new EntityPartInteractionInputLayer(), 
			EInputLayer.Eavesdrop => new EavesdropInputLayer(), 
			EInputLayer.Swallow => new SwallowInputLayer(), 
			EInputLayer.LevelPlayRoleMontage => new LevelPlayRoleMontageInputLayer(), 
			EInputLayer.PlayerAiControl => new PlayerAiControlInputLayer(), 
			_ => null, 
		};
	}

	public InputLayer? GetInputLayer(int unitId, EInputLayer layerType)
	{
		return Model?.GetInputLayer(unitId, layerType);
	}

	public List<InputLayer>? GetInputLayers(int unitId)
	{
		return Model?.GetInputLayers(unitId);
	}

	public static InputController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new InputController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InputController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
