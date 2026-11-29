using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Controller;
using CSharpScript.Game.Input;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Controller/TsCharacterController.TsCharacterController_C")]
public class TsCharacterController : TsBasePlayerController, IUnrealUObject, IUnrealObject
{
	private static readonly FName LEFT_BARACKET_NAME = new FName("LeftBracket");

	private static readonly FName RIGHT_BARACKET_NAME = new FName("RightBracket");

	private Vector2D? CursorInputVector;

	private Vector2D? MoveInputVector;

	private TsPureUiKeyHandle? TsUiKeyHandle;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/Controller/TsCharacterController.TsCharacterController_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveBeginPlay_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected override void ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
		((APlayerController)this).ChangeRotationOnPossess = false;
		((APlayerController)this).bShowMouseCursor = Info.Instance.IsInKeyBoard();
		UKuroInputFunctionLibrary.ApplyInputMode((APlayerController)(object)this);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveDestroyed()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveDestroyed"), StaticClass(), ref num, ref num2))
		{
			ReceiveDestroyed_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected override void ReceiveDestroyed_Implementation()
	{
		base.ReceiveDestroyed_Implementation();
		if (TsUiKeyHandle != null)
		{
			TsUiKeyHandle.Reset();
			TsUiKeyHandle = null;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceivePossess(APawn? PossessedPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceivePossess"), StaticClass(), ref num, ref num2))
		{
			ReceivePossess_Implementation(PossessedPawn);
			return;
		}
		__ReceivePossess_FunctionParams* ptr = (__ReceivePossess_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceivePossess_FunctionParams)ptr).PossessedPawn = ((PossessedPawn != null) ? ((UnrealObject)PossessedPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceivePossess_Implementation(APawn? PossessedPawn)
	{
		CameraController.Instance.OnPossess(PossessedPawn);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveUnPossess(APawn? UnpossessedPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveUnPossess"), StaticClass(), ref num, ref num2))
		{
			ReceiveUnPossess_Implementation(UnpossessedPawn);
			return;
		}
		__ReceiveUnPossess_FunctionParams* ptr = (__ReceiveUnPossess_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveUnPossess_FunctionParams)ptr).UnpossessedPawn = ((UnpossessedPawn != null) ? ((UnrealObject)UnpossessedPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveUnPossess_Implementation(APawn? UnpossessedPawn)
	{
		CameraController.Instance.OnPossess(null);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe override void OnSetupInputComponent()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnSetupInputComponent"), StaticClass(), ref num, ref num2))
		{
			OnSetupInputComponent_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected new void OnSetupInputComponent_Implementation()
	{
		base.OnSetupInputComponent_Implementation();
		CursorInputVector = Vector2D.Create(0.0, 0.0);
		MoveInputVector = Vector2D.Create(0.0, 0.0);
	}

	protected override void BindActionHandle()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		base.BindActionHandle();
		IReadOnlyList<ActionMapping> allActionMappingConfig = InputSettingsConfig.GetOrCreateInstance().GetAllActionMappingConfig();
		if (allActionMappingConfig == null)
		{
			return;
		}
		foreach (ActionMapping item in allActionMappingConfig)
		{
			ActionMapping current = item;
			AddActionHandle(current.ActionName);
		}
	}

	protected override void BindAxisHandle()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		base.BindAxisHandle();
		foreach (AxisMapping item in InputSettingsConfig.Instance.GetAllAxisMappingConfig())
		{
			AxisMapping current = item;
			AddAxisHandle(current.AxisName);
		}
	}

	protected override void BindKeyHandle()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0059: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_008c: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		base.BindKeyHandle();
		if (Info.Instance.UseFastInputCallback)
		{
			if (TsUiKeyHandle == null)
			{
				TsUiKeyHandle = new TsPureUiKeyHandle();
				TsUiKeyHandle.Initialize(this);
			}
			TsUiKeyHandle.BindKey();
			return;
		}
		FInputChord val = new FInputChord
		{
			Key = new FKey
			{
				KeyName = LEFT_BARACKET_NAME
			}
		};
		FName val2 = new FName("OnSetUiRootDeactivate");
		((ABasePlayerController)this).AddKeyBinding(ref val, (EInputEvent)1, (UObject)(object)this, ref val2);
		FInputChord val3 = new FInputChord
		{
			Key = new FKey
			{
				KeyName = RIGHT_BARACKET_NAME
			}
		};
		val2 = new FName("OnSetUiRootActive");
		((ABasePlayerController)this).AddKeyBinding(ref val3, (EInputEvent)1, (UObject)(object)this, ref val2);
	}

	protected override void OnInputAxis(string axisName, float value, bool alwaysTick = false)
	{
		base.OnInputAxis(axisName, value, alwaysTick);
		if (axisName == "LookUp")
		{
			CursorInputVector.Y = value;
		}
		if (axisName == "Turn")
		{
			CursorInputVector.X = value;
		}
		if (axisName == "MoveForward")
		{
			MoveInputVector.Y = value;
		}
		if (axisName == "MoveRight")
		{
			MoveInputVector.X = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceivePreProcessInput(float deltaTime, bool bGamePaused)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceivePreProcessInput"), StaticClass(), ref num, ref num2))
		{
			ReceivePreProcessInput_Implementation(deltaTime, bGamePaused);
			return;
		}
		__ReceivePreProcessInput_FunctionParams* ptr = (__ReceivePreProcessInput_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceivePreProcessInput_FunctionParams)ptr).DeltaTime = deltaTime;
		((__ReceivePreProcessInput_FunctionParams)ptr).bGamePaused = bGamePaused;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceivePreProcessInput_Implementation(float deltaTime, bool bGamePaused)
	{
		InputController.GetOrCreateInstance().PreProcessInput(deltaTime, bGamePaused);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceivePostProcessInput(float deltaTime, bool bGamePaused)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceivePostProcessInput"), StaticClass(), ref num, ref num2))
		{
			ReceivePostProcessInput_Implementation(deltaTime, bGamePaused);
			return;
		}
		__ReceivePostProcessInput_FunctionParams* ptr = (__ReceivePostProcessInput_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceivePostProcessInput_FunctionParams)ptr).DeltaTime = deltaTime;
		((__ReceivePostProcessInput_FunctionParams)ptr).bGamePaused = bGamePaused;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceivePostProcessInput_Implementation(float deltaTime, bool bGamePaused)
	{
		InputController.Instance.PostProcessInput(deltaTime, bGamePaused);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void OnSetUiRootActive()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnSetUiRootActive"), StaticClass(), ref num, ref num2))
		{
			OnSetUiRootActive_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void OnSetUiRootActive_Implementation()
	{
		if (SundryModel.Instance.CanOpenGmView)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "按下 】 键显示所有界面", default(ReadOnlySpan<(string, object)>));
			UiLayer.Instance.ForceShowUi();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void OnSetUiRootDeactivate()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnSetUiRootDeactivate"), StaticClass(), ref num, ref num2))
		{
			OnSetUiRootDeactivate_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void OnSetUiRootDeactivate_Implementation()
	{
		if (SundryModel.Instance.CanOpenGmView)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "按下 【 键隐藏所有界面", default(ReadOnlySpan<(string, object)>));
			UiLayer.Instance.ForceHideUi();
		}
	}

	public Vector2D? GetCursorInputVector()
	{
		return CursorInputVector;
	}

	public Vector2D? GetMoveInputVector()
	{
		return MoveInputVector;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Controller/TsCharacterController.TsCharacterController_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsCharacterController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsCharacterController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsCharacterController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected override void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		ReceiveDestroyed_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceivePossess_Implementation(__ReceivePossess_FunctionParams* __Params)
	{
		APawn orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceivePossess_FunctionParams)__Params).PossessedPawn);
		ReceivePossess_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_ReceiveUnPossess_Implementation(__ReceiveUnPossess_FunctionParams* __Params)
	{
		APawn orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveUnPossess_FunctionParams)__Params).UnpossessedPawn);
		ReceiveUnPossess_Implementation(orCreateUObjectByNativePointer);
	}

	protected override void __CPPCALL_OnSetupInputComponent_Implementation()
	{
		OnSetupInputComponent_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceivePreProcessInput_Implementation(__ReceivePreProcessInput_FunctionParams* __Params)
	{
		ReceivePreProcessInput_Implementation(((__ReceivePreProcessInput_FunctionParams)__Params).DeltaTime, ((__ReceivePreProcessInput_FunctionParams)__Params).bGamePaused);
	}

	protected unsafe virtual void __CPPCALL_ReceivePostProcessInput_Implementation(__ReceivePostProcessInput_FunctionParams* __Params)
	{
		ReceivePostProcessInput_Implementation(((__ReceivePostProcessInput_FunctionParams)__Params).DeltaTime, ((__ReceivePostProcessInput_FunctionParams)__Params).bGamePaused);
	}

	protected virtual void __CPPCALL_OnSetUiRootActive_Implementation()
	{
		OnSetUiRootActive_Implementation();
	}

	protected virtual void __CPPCALL_OnSetUiRootDeactivate_Implementation()
	{
		OnSetUiRootDeactivate_Implementation();
	}

	static TsCharacterController()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
