using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Controller;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Controller/TsBasePlayerController.TsBasePlayerController_C")]
public class TsBasePlayerController : ABasePlayerController, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnTouchBegin_FunctionParams
	{
		[FieldOffset(0)]
		public byte touchIndex;

		[FieldOffset(4)]
		public FVector position;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnTouchEnd_FunctionParams
	{
		[FieldOffset(0)]
		public byte touchIndex;

		[FieldOffset(4)]
		public FVector position;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnTouchMove_FunctionParams
	{
		[FieldOffset(0)]
		public byte touchIndex;

		[FieldOffset(4)]
		public FVector position;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnPressAnyKey_FunctionParams
	{
		[FieldOffset(0)]
		public byte key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnReleaseAnyKey_FunctionParams
	{
		[FieldOffset(0)]
		public byte key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RemoveActionHandle_FunctionParams
	{
		[FieldOffset(0)]
		public FString actionName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetActionHandle_FunctionParams
	{
		[FieldOffset(0)]
		public FString actionName;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RemoveAxisHandle_FunctionParams
	{
		[FieldOffset(0)]
		public FString axisName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAxisHandle_FunctionParams
	{
		[FieldOffset(0)]
		public FString actionName;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __IsInTouch_FunctionParams
	{
		[FieldOffset(0)]
		public float touchId;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetIsPrintKeyName_FunctionParams
	{
		[FieldOffset(0)]
		public bool bPrintKeyName;
	}

	private Dictionary<string, TsPureActionHandle>? TsActionHandleMap;

	private Dictionary<string, TsPureAxisHandle>? TsAxisHandleMap;

	private Vector2D? CurrentInputPosition;

	private Action<string, bool, FKey>? OnInputActionCallback;

	private Action<string, float>? OnInputAxisCallback;

	private Action<string, float, bool>? OnInputAxisCallbackNew;

	private PlayerInputHandle? PlayerInputHandle;

	private TsPureKeyHandle? TsKeyHandle;

	private TsPureTouchHandle? TsTouchHandle;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Controller/TsBasePlayerController.TsBasePlayerController_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ActionHandleClass;

	private static int __PropertyOffset_AxisHandleClass;

	private static int __PropertyOffset_ActionHandleMap;

	private TMap<string, TsActionHandle>? _ActionHandleMap;

	private static int __PropertyOffset_AxisHandleMap;

	private TMap<string, TsAxisHandle>? _AxisHandleMap;

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe TSubclassOf<TsActionHandle> ActionHandleClass
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<TsActionHandle>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionHandleClass));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionHandleClass), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe TSubclassOf<TsAxisHandle> AxisHandleClass
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<TsAxisHandle>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AxisHandleClass));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private TMap<string, TsActionHandle> ActionHandleMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ActionHandleMap ?? (_ActionHandleMap = new TMap<string, TsActionHandle>(((UnrealObject)this).NativePtr + __PropertyOffset_ActionHandleMap, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private TMap<string, TsAxisHandle> AxisHandleMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AxisHandleMap ?? (_AxisHandleMap = new TMap<string, TsAxisHandle>(((UnrealObject)this).NativePtr + __PropertyOffset_AxisHandleMap, (UnrealObject)(object)this));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveSetupInputComponent()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveSetupInputComponent"), StaticClass(), ref num, ref num2))
		{
			ReceiveSetupInputComponent_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveSetupInputComponent_Implementation()
	{
		InitInputHandle();
		AddInputBinding();
		OnSetupInputComponent();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveBeginPlay_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveBeginPlay_Implementation()
	{
		InitInputHandle();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveDestroyed()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveDestroyed"), StaticClass(), ref num, ref num2))
		{
			ReceiveDestroyed_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveDestroyed_Implementation()
	{
		if (ObjectUtils.IsValid((UObject)(object)this))
		{
			ClearInputBinding();
			if (PlayerInputHandle != null)
			{
				PlayerInputHandle.Clear();
				PlayerInputHandle = null;
			}
			if (TsKeyHandle != null)
			{
				TsKeyHandle.Reset();
				TsKeyHandle = null;
			}
			if (TsTouchHandle != null)
			{
				TsTouchHandle.Reset();
				TsTouchHandle = null;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTick(float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTick"), StaticClass(), ref num, ref num2))
		{
			ReceiveTick_Implementation(deltaSeconds);
			return;
		}
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTick_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTick_Implementation(float deltaSeconds)
	{
		PlayerInputHandle?.Tick(deltaSeconds);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnReceivedPlayer()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnReceivedPlayer"), StaticClass(), ref num, ref num2))
		{
			OnReceivedPlayer_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnReceivedPlayer_Implementation()
	{
		UKuroInputFunctionLibrary.ResetInputMode((APlayerController)(object)this);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void InitInputHandle()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InitInputHandle"), StaticClass(), ref num, ref num2))
		{
			InitInputHandle_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void InitInputHandle_Implementation()
	{
		if (PlayerInputHandle == null)
		{
			PlayerInputHandle = new PlayerInputHandle();
			PlayerInputHandle.Initialize();
			if (TsKeyHandle == null)
			{
				TsKeyHandle = new TsPureKeyHandle();
				TsKeyHandle.Initialize(this, PlayerInputHandle);
			}
			if (TsTouchHandle == null)
			{
				TsTouchHandle = new TsPureTouchHandle();
				TsTouchHandle.Initialize(this, PlayerInputHandle);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddInputBinding()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddInputBinding"), StaticClass(), ref num, ref num2))
		{
			AddInputBinding_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void AddInputBinding_Implementation()
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "添加PlayerController绑定输入", new ReadOnlySpan<(string, object)>(("PlayerController", (object)this)));
		BindActionHandle();
		BindAxisHandle();
		BindKeyHandle();
		BindTouchHandle();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ClearInputBinding()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ClearInputBinding"), StaticClass(), ref num, ref num2))
		{
			ClearInputBinding_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ClearInputBinding_Implementation()
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "清理PlayerController绑定输入", new ReadOnlySpan<(string, object)>(("PlayerController", (object)this)));
		if (Info.Instance.UseFastInputCallback)
		{
			UKuroInputDelegateLibrary.ClearInputBinding((AActor)(object)this);
		}
		else
		{
			((ABasePlayerController)this).ClearActionBindings();
			((ABasePlayerController)this).ClearAxisBindings();
			((ABasePlayerController)this).ClearKeyBindings();
			((ABasePlayerController)this).ClearTouchBindings();
		}
		ClearActionHandle();
		ClearAxisHandle();
		OnInputActionCallback = null;
		OnInputAxisCallback = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void OnSetupInputComponent()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnSetupInputComponent"), StaticClass(), ref num, ref num2))
		{
			OnSetupInputComponent_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void OnSetupInputComponent_Implementation()
	{
		CurrentInputPosition = Vector2D.Create(0.0, 0.0);
	}

	protected virtual void BindActionHandle()
	{
	}

	protected virtual void BindAxisHandle()
	{
	}

	protected virtual void BindKeyHandle()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_005e: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.UseFastInputCallback)
		{
			if (TsKeyHandle != null)
			{
				TsKeyHandle.BindKey();
			}
			else
			{
				Log.Instance.Error((ELogModule)31, (ELogAuthor)37, "BindKeyHandle Failed, TsKeyHandle is null", default(ReadOnlySpan<(string, object)>));
			}
			return;
		}
		FInputChord val = new FInputChord
		{
			Key = new FKey
			{
				KeyName = FNameUtil.GetCheckDynamicFName("AnyKey")
			}
		};
		FName val2 = new FName("OnPressAnyKey");
		((ABasePlayerController)this).AddKeyBinding(ref val, (EInputEvent)0, (UObject)(object)this, ref val2);
		val2 = new FName("OnReleaseAnyKey");
		((ABasePlayerController)this).AddKeyBinding(ref val, (EInputEvent)1, (UObject)(object)this, ref val2);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void BindTouchHandle()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("BindTouchHandle"), StaticClass(), ref num, ref num2))
		{
			BindTouchHandle_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void BindTouchHandle_Implementation()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.UseFastInputCallback)
		{
			if (TsTouchHandle != null)
			{
				TsTouchHandle.BindTouch();
			}
			else
			{
				Log.Instance.Error((ELogModule)31, (ELogAuthor)37, "BindKeyHandle Failed, TsTouchHandle is null", default(ReadOnlySpan<(string, object)>));
			}
			return;
		}
		FName val = new FName("OnTouchBegin");
		((ABasePlayerController)this).AddTouchBinding((EInputEvent)0, (UObject)(object)this, ref val);
		val = new FName("OnTouchEnd");
		((ABasePlayerController)this).AddTouchBinding((EInputEvent)1, (UObject)(object)this, ref val);
		val = new FName("OnTouchMove");
		((ABasePlayerController)this).AddTouchBinding((EInputEvent)2, (UObject)(object)this, ref val);
	}

	protected virtual void OnInputAction(string actionName, bool bPress, FKey key)
	{
		LogReportModel.GetOrCreateInstance().RecordOperateTime();
		PlayerInputHandle.InputAction(actionName, bPress, key);
	}

	protected virtual void OnInputAxis(string axisName, float value, bool alwaysTick = false)
	{
		LogReportModel.GetOrCreateInstance().RecordOperateTime(isCheck: true, axisName, value);
		PlayerInputHandle.InputAxis(axisName, value, alwaysTick);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void OnTouchBegin(ETouchIndex touchIndex, FVector position)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnTouchBegin"), StaticClass(), ref num, ref num2))
		{
			OnTouchBegin_Implementation(touchIndex, position);
			return;
		}
		__OnTouchBegin_FunctionParams* ptr = (__OnTouchBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->touchIndex = (byte)touchIndex;
		Unsafe.Write(&ptr->position, position);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void OnTouchBegin_Implementation(ETouchIndex touchIndex, FVector position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PlayerInputHandle.TouchBegin(touchIndex, position);
		LogReportModel.GetOrCreateInstance().RecordOperateTime();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void OnTouchEnd(ETouchIndex touchIndex, FVector position)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnTouchEnd"), StaticClass(), ref num, ref num2))
		{
			OnTouchEnd_Implementation(touchIndex, position);
			return;
		}
		__OnTouchEnd_FunctionParams* ptr = (__OnTouchEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->touchIndex = (byte)touchIndex;
		Unsafe.Write(&ptr->position, position);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void OnTouchEnd_Implementation(ETouchIndex touchIndex, FVector position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PlayerInputHandle.TouchEnd(touchIndex, position);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void OnTouchMove(ETouchIndex touchIndex, FVector position)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnTouchMove"), StaticClass(), ref num, ref num2))
		{
			OnTouchMove_Implementation(touchIndex, position);
			return;
		}
		__OnTouchMove_FunctionParams* ptr = (__OnTouchMove_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->touchIndex = (byte)touchIndex;
		Unsafe.Write(&ptr->position, position);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void OnTouchMove_Implementation(ETouchIndex touchIndex, FVector position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PlayerInputHandle.TouchMove(touchIndex, position);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void OnPressAnyKey(FKey key)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnPressAnyKey"), StaticClass(), ref num, ref num2))
		{
			OnPressAnyKey_Implementation(key);
			return;
		}
		__OnPressAnyKey_FunctionParams* ptr = (__OnPressAnyKey_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->key), (key != null) ? ((UnrealObject)key).NativePtr : 0, 1, false);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void OnPressAnyKey_Implementation(FKey key)
	{
		LogReportModel.GetOrCreateInstance().RecordOperateTime();
		PlayerInputHandle.PressAnyKey(key);
		PlatformModel.GetOrCreateInstance().OnPressAnyKey(key);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void OnReleaseAnyKey(FKey key)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnReleaseAnyKey"), StaticClass(), ref num, ref num2))
		{
			OnReleaseAnyKey_Implementation(key);
			return;
		}
		__OnReleaseAnyKey_FunctionParams* ptr = (__OnReleaseAnyKey_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->key), (key != null) ? ((UnrealObject)key).NativePtr : 0, 1, false);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void OnReleaseAnyKey_Implementation(FKey key)
	{
		PlayerInputHandle.ReleaseAnyKey(key);
	}

	protected void AddActionHandle(string actionName)
	{
		if (Info.Instance.UseFastInputCallback)
		{
			if (TsActionHandleMap == null)
			{
				TsActionHandleMap = new Dictionary<string, TsPureActionHandle>();
			}
			if (!TsActionHandleMap.TryGetValue(actionName, out TsPureActionHandle value))
			{
				value = new TsPureActionHandle();
				value.Initialize(this);
				TsActionHandleMap[actionName] = value;
			}
			OnInputActionCallback = OnInputAction;
			value.AddActionBinding(actionName, OnInputActionCallback);
		}
		else
		{
			TsActionHandle tsActionHandle = GetActionHandle(actionName);
			if (tsActionHandle == null)
			{
				tsActionHandle = NewActionHandle(actionName);
			}
			if (tsActionHandle != null)
			{
				OnInputActionCallback = OnInputAction;
				tsActionHandle.AddActionBinding(actionName, OnInputActionCallback);
			}
		}
	}

	protected virtual TsActionHandle? NewActionHandle(string actionName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (ActionHandleClass == TSubclassOf<TsActionHandle>.op_Implicit((UClass)null))
		{
			Log.Instance.Error((ELogModule)148, (ELogAuthor)10, "当前Controller中的ActionHandleClass不存在", new ReadOnlySpan<(string, object)>(("ControllerName", (object)this)));
			return null;
		}
		TsActionHandle tsActionHandle = new TsActionHandle();
		tsActionHandle.Initialize(this);
		ActionHandleMap.Add(actionName, tsActionHandle);
		return tsActionHandle;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void RemoveActionHandle(string actionName)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveActionHandle"), StaticClass(), ref num, ref num2))
		{
			RemoveActionHandle_Implementation(actionName);
			return;
		}
		__RemoveActionHandle_FunctionParams* ptr = (__RemoveActionHandle_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->actionName), actionName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void RemoveActionHandle_Implementation(string actionName)
	{
		TsActionHandle actionHandle = GetActionHandle(actionName);
		if (actionHandle != null)
		{
			actionHandle.Reset();
			ActionHandleMap.Remove(actionName);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual TsActionHandle? GetActionHandle(string actionName)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetActionHandle"), StaticClass(), ref num, ref num2))
		{
			return GetActionHandle_Implementation(actionName);
		}
		__GetActionHandle_FunctionParams* ptr = (__GetActionHandle_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->actionName), actionName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		TsActionHandle orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsActionHandle>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return orCreateUObjectByNativePointer;
	}

	protected TsActionHandle? GetActionHandle_Implementation(string actionName)
	{
		return ActionHandleMap?.Get(actionName);
	}

	private void ClearActionHandle()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.UseFastInputCallback)
		{
			if (TsActionHandleMap == null)
			{
				return;
			}
			foreach (KeyValuePair<string, TsPureActionHandle> item in TsActionHandleMap)
			{
				item.Value?.Reset();
			}
			TsActionHandleMap.Clear();
			return;
		}
		Enumerator<string, TsActionHandle> enumerator2 = ActionHandleMap.Values.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current?.Reset();
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		ActionHandleMap.Empty(0);
	}

	protected virtual void AddAxisHandle(string axisName)
	{
		if (Info.Instance.UseFastInputCallback)
		{
			if (TsAxisHandleMap == null)
			{
				TsAxisHandleMap = new Dictionary<string, TsPureAxisHandle>();
			}
			if (!TsAxisHandleMap.TryGetValue(axisName, out TsPureAxisHandle value))
			{
				value = new TsPureAxisHandle();
				value.Initialize(this);
				TsAxisHandleMap[axisName] = value;
			}
			OnInputAxisCallbackNew = OnInputAxis;
			value.AddAxisBinding(axisName, OnInputAxisCallbackNew);
			return;
		}
		TsAxisHandle tsAxisHandle = GetAxisHandle(axisName);
		if (tsAxisHandle == null)
		{
			tsAxisHandle = NewAxisHandle(axisName);
		}
		if (tsAxisHandle != null)
		{
			OnInputAxisCallback = (string axisNameInner, float value2) =>
			{
				OnInputAxis(axisNameInner, value2);
			};
			tsAxisHandle.AddAxisBinding(axisName, OnInputAxisCallback);
		}
	}

	protected virtual TsAxisHandle? NewAxisHandle(string axisName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (AxisHandleClass == TSubclassOf<TsAxisHandle>.op_Implicit((UClass)null))
		{
			Log.Instance.Error((ELogModule)148, (ELogAuthor)10, "当前Controller中的AxisHandleClass不存在", new ReadOnlySpan<(string, object)>(("ControllerName", (object)this)));
			return null;
		}
		TsAxisHandle tsAxisHandle = new TsAxisHandle();
		tsAxisHandle.Initialize(this);
		AxisHandleMap.Add(axisName, tsAxisHandle);
		return tsAxisHandle;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void RemoveAxisHandle(string axisName)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveAxisHandle"), StaticClass(), ref num, ref num2))
		{
			RemoveAxisHandle_Implementation(axisName);
			return;
		}
		__RemoveAxisHandle_FunctionParams* ptr = (__RemoveAxisHandle_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->axisName), axisName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void RemoveAxisHandle_Implementation(string axisName)
	{
		TsAxisHandle axisHandle = GetAxisHandle(axisName);
		if (axisHandle != null)
		{
			axisHandle.Reset();
			AxisHandleMap.Remove(axisName);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual TsAxisHandle? GetAxisHandle(string actionName)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetAxisHandle"), StaticClass(), ref num, ref num2))
		{
			return GetAxisHandle_Implementation(actionName);
		}
		__GetAxisHandle_FunctionParams* ptr = (__GetAxisHandle_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->actionName), actionName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		TsAxisHandle orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsAxisHandle>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return orCreateUObjectByNativePointer;
	}

	protected TsAxisHandle? GetAxisHandle_Implementation(string actionName)
	{
		return AxisHandleMap?.Get(actionName);
	}

	private void ClearAxisHandle()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.UseFastInputCallback)
		{
			if (TsAxisHandleMap == null)
			{
				return;
			}
			foreach (KeyValuePair<string, TsPureAxisHandle> item in TsAxisHandleMap)
			{
				item.Value?.Reset();
			}
			TsAxisHandleMap.Clear();
			return;
		}
		Enumerator<string, TsAxisHandle> enumerator2 = AxisHandleMap.Values.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current?.Reset();
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		AxisHandleMap.Empty(0);
	}

	public virtual Vector2D? GetInputPosition(int touchId = 0)
	{
		if (Info.Instance.IsInKeyBoard())
		{
			return GetCursorPosition();
		}
		if (Info.Instance.IsInTouch())
		{
			return GetTouchPosition(touchId);
		}
		return null;
	}

	public virtual Vector2D? GetCursorPosition()
	{
		float num = 0f;
		float num2 = 0f;
		if (!((APlayerController)this).GetMousePosition(ref num, ref num2))
		{
			return null;
		}
		CurrentInputPosition.X = num;
		CurrentInputPosition.Y = num2;
		return CurrentInputPosition;
	}

	public virtual Vector2D? GetTouchPosition(int touchId)
	{
		float num = 0f;
		float num2 = 0f;
		bool flag = false;
		((APlayerController)this).GetInputTouchState((ETouchIndex)touchId, ref num, ref num2, ref flag);
		CurrentInputPosition.X = num;
		CurrentInputPosition.Y = num2;
		return CurrentInputPosition;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool IsInTouch(float touchId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("IsInTouch"), StaticClass(), ref num, ref num2))
		{
			return IsInTouch_Implementation(touchId);
		}
		__IsInTouch_FunctionParams* ptr = (__IsInTouch_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->touchId = touchId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool IsInTouch_Implementation(float touchId)
	{
		float num = 0f;
		float num2 = 0f;
		bool result = false;
		((APlayerController)this).GetInputTouchState((ETouchIndex)(int)touchId, ref num, ref num2, ref result);
		return result;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetIsPrintKeyName(bool bPrintKeyName)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBasePlayerController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetIsPrintKeyName"), StaticClass(), ref num, ref num2))
		{
			SetIsPrintKeyName_Implementation(bPrintKeyName);
			return;
		}
		__SetIsPrintKeyName_FunctionParams* ptr = (__SetIsPrintKeyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->bPrintKeyName = bPrintKeyName;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetIsPrintKeyName_Implementation(bool bPrintKeyName)
	{
		PlayerInputHandle.IsPrintKeyName = bPrintKeyName;
	}

	public virtual void SimulateTouch(ETouchIndex touchIndex, FVector position, bool isPress)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (isPress)
		{
			PlayerInputHandle.TouchBegin(touchIndex, position);
		}
		else
		{
			PlayerInputHandle.TouchEnd(touchIndex, position);
		}
	}

	public virtual void SetCustomAction(string keyName, string actionName)
	{
		PlayerInputHandle?.SetCustomAction(keyName, actionName);
	}

	public virtual void ResetAllCustomAction(string keyName)
	{
		PlayerInputHandle?.ResetAllCustomAction(keyName);
	}

	public virtual void ResetCustomAction(string keyName, string actionName)
	{
		PlayerInputHandle?.ResetCustomAction(keyName, actionName);
	}

	public virtual void SetActionEnable(string actionName, bool bEnable)
	{
		PlayerInputHandle?.SetActionEnable(actionName, bEnable);
	}

	public virtual List<string>? GetCurrentPlatformCustomActionKeyNameList(string actionName)
	{
		return PlayerInputHandle?.GetCurrentPlatformCustomActionKeyNameList(actionName);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Controller/TsBasePlayerController.TsBasePlayerController_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsBasePlayerController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsBasePlayerController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsBasePlayerController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_ReceiveSetupInputComponent_Implementation()
	{
		ReceiveSetupInputComponent_Implementation();
	}

	protected virtual void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected virtual void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		ReceiveDestroyed_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected virtual void __CPPCALL_OnReceivedPlayer_Implementation()
	{
		OnReceivedPlayer_Implementation();
	}

	protected virtual void __CPPCALL_InitInputHandle_Implementation()
	{
		InitInputHandle_Implementation();
	}

	protected virtual void __CPPCALL_AddInputBinding_Implementation()
	{
		AddInputBinding_Implementation();
	}

	protected virtual void __CPPCALL_ClearInputBinding_Implementation()
	{
		ClearInputBinding_Implementation();
	}

	protected virtual void __CPPCALL_OnSetupInputComponent_Implementation()
	{
		OnSetupInputComponent_Implementation();
	}

	protected virtual void __CPPCALL_BindTouchHandle_Implementation()
	{
		BindTouchHandle_Implementation();
	}

	protected unsafe virtual void __CPPCALL_OnTouchBegin_Implementation(__OnTouchBegin_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		ETouchIndex touchIndex = (ETouchIndex)__Params->touchIndex;
		OnTouchBegin_Implementation(touchIndex, __Params->position);
	}

	protected unsafe virtual void __CPPCALL_OnTouchEnd_Implementation(__OnTouchEnd_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		ETouchIndex touchIndex = (ETouchIndex)__Params->touchIndex;
		OnTouchEnd_Implementation(touchIndex, __Params->position);
	}

	protected unsafe virtual void __CPPCALL_OnTouchMove_Implementation(__OnTouchMove_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		ETouchIndex touchIndex = (ETouchIndex)__Params->touchIndex;
		OnTouchMove_Implementation(touchIndex, __Params->position);
	}

	protected unsafe virtual void __CPPCALL_OnPressAnyKey_Implementation(__OnPressAnyKey_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		FKey key = new FKey((nint)(&__Params->key), true, true);
		OnPressAnyKey_Implementation(key);
	}

	protected unsafe virtual void __CPPCALL_OnReleaseAnyKey_Implementation(__OnReleaseAnyKey_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		FKey key = new FKey((nint)(&__Params->key), true, true);
		OnReleaseAnyKey_Implementation(key);
	}

	protected unsafe virtual void __CPPCALL_RemoveActionHandle_Implementation(__RemoveActionHandle_FunctionParams* __Params)
	{
		string actionName = FString.ToString((void*)(&__Params->actionName));
		RemoveActionHandle_Implementation(actionName);
	}

	protected unsafe virtual void __CPPCALL_GetActionHandle_Implementation(__GetActionHandle_FunctionParams* __Params)
	{
		string actionName = FString.ToString((void*)(&__Params->actionName));
		nint* num = &__Params->__Result;
		TsActionHandle? actionHandle_Implementation = GetActionHandle_Implementation(actionName);
		*num = ((actionHandle_Implementation != null) ? ((UnrealObject)actionHandle_Implementation).NativePtr : 0);
	}

	protected unsafe virtual void __CPPCALL_RemoveAxisHandle_Implementation(__RemoveAxisHandle_FunctionParams* __Params)
	{
		string axisName = FString.ToString((void*)(&__Params->axisName));
		RemoveAxisHandle_Implementation(axisName);
	}

	protected unsafe virtual void __CPPCALL_GetAxisHandle_Implementation(__GetAxisHandle_FunctionParams* __Params)
	{
		string actionName = FString.ToString((void*)(&__Params->actionName));
		nint* num = &__Params->__Result;
		TsAxisHandle? axisHandle_Implementation = GetAxisHandle_Implementation(actionName);
		*num = ((axisHandle_Implementation != null) ? ((UnrealObject)axisHandle_Implementation).NativePtr : 0);
	}

	protected unsafe virtual void __CPPCALL_IsInTouch_Implementation(__IsInTouch_FunctionParams* __Params)
	{
		__Params->__Result = IsInTouch_Implementation(__Params->touchId);
	}

	protected unsafe virtual void __CPPCALL_SetIsPrintKeyName_Implementation(__SetIsPrintKeyName_FunctionParams* __Params)
	{
		SetIsPrintKeyName_Implementation(__Params->bPrintKeyName);
	}
}
