using System;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.MingSu;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/LevelGamePlay/TsLevelGamePlayBridge.TsLevelGamePlayBridge_C")]
public class TsLevelGamePlayBridge : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __UpdateGamePlayTimerBridge_FunctionParams
	{
		[FieldOffset(0)]
		public float inGamePlayTimerId;

		[FieldOffset(4)]
		public float inActivate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetDragonPoolState_FunctionParams
	{
		[FieldOffset(0)]
		public float inDragonId;

		[FieldOffset(4)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ApplyScanEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint inActor;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/LevelGamePlay/TsLevelGamePlayBridge.TsLevelGamePlayBridge_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void UpdateGamePlayTimerBridge(float inGamePlayTimerId, float inActivate)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLevelGamePlayBridge) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("UpdateGamePlayTimerBridge"), StaticClass(), ref num, ref num2))
		{
			UpdateGamePlayTimerBridge_Implementation(inGamePlayTimerId, inActivate);
			return;
		}
		__UpdateGamePlayTimerBridge_FunctionParams* ptr = (__UpdateGamePlayTimerBridge_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->inGamePlayTimerId = inGamePlayTimerId;
		ptr->inActivate = inActivate;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void UpdateGamePlayTimerBridge_Implementation(float inGamePlayTimerId, float inActivate)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float GetDragonPoolState(float inDragonId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLevelGamePlayBridge) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetDragonPoolState"), StaticClass(), ref num, ref num2))
		{
			return GetDragonPoolState_Implementation(inDragonId);
		}
		__GetDragonPoolState_FunctionParams* ptr = (__GetDragonPoolState_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->inDragonId = inDragonId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float GetDragonPoolState_Implementation(float inDragonId)
	{
		return MingSuModel.Instance.GetTargetDragonPoolActiveById((int)inDragonId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ApplyScanEffect(AActor inActor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLevelGamePlayBridge) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ApplyScanEffect"), StaticClass(), ref num, ref num2))
		{
			ApplyScanEffect_Implementation(inActor);
			return;
		}
		__ApplyScanEffect_FunctionParams* ptr = (__ApplyScanEffect_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->inActor = ((inActor != null) ? ((UnrealObject)inActor).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ApplyScanEffect_Implementation(AActor inActor)
	{
		LevelGamePlayController.Instance.HandleScanResponse(inActor);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ClearAllScanEffects()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLevelGamePlayBridge) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ClearAllScanEffects"), StaticClass(), ref num, ref num2))
		{
			ClearAllScanEffects_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ClearAllScanEffects_Implementation()
	{
		LevelGamePlayController.Instance.HandleClearAllScanEffect();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/LevelGamePlay/TsLevelGamePlayBridge.TsLevelGamePlayBridge_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsLevelGamePlayBridge()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsLevelGamePlayBridge(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsLevelGamePlayBridge(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_UpdateGamePlayTimerBridge_Implementation(__UpdateGamePlayTimerBridge_FunctionParams* __Params)
	{
		UpdateGamePlayTimerBridge_Implementation(__Params->inGamePlayTimerId, __Params->inActivate);
	}

	protected unsafe virtual void __CPPCALL_GetDragonPoolState_Implementation(__GetDragonPoolState_FunctionParams* __Params)
	{
		__Params->__Result = GetDragonPoolState_Implementation(__Params->inDragonId);
	}

	protected unsafe virtual void __CPPCALL_ApplyScanEffect_Implementation(__ApplyScanEffect_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->inActor);
		ApplyScanEffect_Implementation(orCreateUObjectByNativePointer);
	}

	protected virtual void __CPPCALL_ClearAllScanEffects_Implementation()
	{
		ClearAllScanEffects_Implementation();
	}
}
