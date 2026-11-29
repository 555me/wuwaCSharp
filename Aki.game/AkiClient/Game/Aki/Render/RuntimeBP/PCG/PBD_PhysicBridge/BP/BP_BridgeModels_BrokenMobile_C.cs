using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG.PBD_PhysicBridge.BP;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/PBD_PhysicBridge/BP/BP_BridgeModels_BrokenMobile.BP_BridgeModels_BrokenMobile_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_BridgeModels_BrokenMobile_C : AKuroBPActor, IUnrealUObject, IUnrealObject, IBPI_BridgeModels_BrokenMobile_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 560)]
	protected ref struct __GetBridgeLink_FunctionParams
	{
		[FieldOffset(0)]
		public int idx;

		[FieldOffset(8)]
		public byte tempArray1;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Completed_92BA8E5D417BEAC0CD4FF88EAA5B9EC5_FunctionParams
	{
		[FieldOffset(0)]
		public int PlayingID;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 184)]
	protected ref struct __BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_1_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public int OtherBodyIndex;

		[FieldOffset(28)]
		public bool bFromSweep;

		[FieldOffset(32)]
		public byte SweepResult;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_2_ComponentEndOverlapSignature__DelegateSignature_FunctionParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public int OtherBodyIndex;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/PBD_PhysicBridge/BP/BP_BridgeModels_BrokenMobile.BP_BridgeModels_BrokenMobile_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __custom__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_Box;

	internal static int __PropertyOffset_SM_Gel_Pro_305AM_FX;

	internal static int __PropertyOffset_SM_Gel_Pro_304AM_FX;

	internal static int __PropertyOffset_SM_MB_Gel_Bri_04TL;

	internal static int __PropertyOffset_SM_Gel_Bri_04IL;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_custom;

	private custom? _custom;

	internal static int __PropertyOffset_NewVar_0;

	internal static int __PropertyOffset_CustomTime;

	internal static int __PropertyOffset_IsBroken;

	internal static int __PropertyOffset_InterpTime;

	private static nint __BreakTest_NativeFunctionPtr;

	private static nint __Reset_NativeFunctionPtr;

	private static nint __GetBridgeLink_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __Completed_92BA8E5D417BEAC0CD4FF88EAA5B9EC5_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __BreakEvent_NativeFunctionPtr;

	private static nint __BreakTrigger_NativeFunctionPtr;

	private static nint __BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_1_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr;

	private static nint __BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_2_ComponentEndOverlapSignature__DelegateSignature_NativeFunctionPtr;

	public unsafe UBoxComponent? Box
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Box));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Box), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Gel_Pro_305AM_FX
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Gel_Pro_305AM_FX));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Gel_Pro_305AM_FX), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Gel_Pro_304AM_FX
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Gel_Pro_304AM_FX));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Gel_Pro_304AM_FX), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_MB_Gel_Bri_04TL
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_MB_Gel_Bri_04TL));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_MB_Gel_Bri_04TL), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Gel_Bri_04IL
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Gel_Bri_04IL));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Gel_Bri_04IL), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public custom custom
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _custom ?? (_custom = new custom(((UnrealObject)this).NativePtr + __PropertyOffset_custom, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_custom, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe FVector NewVar_0
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NewVar_0));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NewVar_0), value);
		}
	}

	public unsafe float CustomTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomTime) = value;
		}
	}

	public unsafe bool IsBroken
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBroken);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBroken) = value;
		}
	}

	public unsafe float InterpTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InterpTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InterpTime) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/PCG/PBD_PhysicBridge/BP/BP_BridgeModels_BrokenMobile.BP_BridgeModels_BrokenMobile_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_BridgeModels_BrokenMobile_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_BridgeModels_BrokenMobile_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void BreakTest()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BreakTest_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Reset()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Reset_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetBridgeLink(int idx, ref TArray<UChildActorComponent>? tempArray1)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		__GetBridgeLink_FunctionParams* ptr = (__GetBridgeLink_FunctionParams*)(((long)stackalloc byte[575] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetBridgeLink_NativeFunctionPtr), (void*)ptr, 1);
		ptr->idx = idx;
		TArray<UChildActorComponent>? obj = tempArray1;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<UChildActorComponent>(obj, (nint)(&ptr->tempArray1));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetBridgeLink_NativeFunctionPtr, (void*)ptr);
		TArray<UChildActorComponent>? obj2 = tempArray1;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->tempArray1));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetBridgeLink_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Completed_92BA8E5D417BEAC0CD4FF88EAA5B9EC5(int PlayingID)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Completed_92BA8E5D417BEAC0CD4FF88EAA5B9EC5_FunctionParams* ptr = (__Completed_92BA8E5D417BEAC0CD4FF88EAA5B9EC5_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Completed_92BA8E5D417BEAC0CD4FF88EAA5B9EC5_NativeFunctionPtr), (void*)ptr, 1);
		ptr->PlayingID = PlayingID;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Completed_92BA8E5D417BEAC0CD4FF88EAA5B9EC5_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void BreakEvent()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BreakEvent_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void BreakTrigger()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BreakTrigger_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_1_ComponentBeginOverlapSignature__DelegateSignature(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex, bool bFromSweep, in FHitResult? SweepResult)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		__BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_1_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams* ptr = (__BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_1_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams*)(((long)stackalloc byte[199] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_1_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OverlappedComponent = ((OverlappedComponent != null) ? ((UnrealObject)OverlappedComponent).NativePtr : IntPtr.Zero);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		ptr->OtherComp = ((OtherComp != null) ? ((UnrealObject)OtherComp).NativePtr : IntPtr.Zero);
		ptr->OtherBodyIndex = OtherBodyIndex;
		ptr->bFromSweep = bFromSweep;
		if ((UnrealScriptStructProxy)(object)SweepResult != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->SweepResult), ((UnrealObject)SweepResult).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_1_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_2_ComponentEndOverlapSignature__DelegateSignature(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_2_ComponentEndOverlapSignature__DelegateSignature_FunctionParams* ptr = (__BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_2_ComponentEndOverlapSignature__DelegateSignature_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_2_ComponentEndOverlapSignature__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OverlappedComponent = ((OverlappedComponent != null) ? ((UnrealObject)OverlappedComponent).NativePtr : IntPtr.Zero);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		ptr->OtherComp = ((OtherComp != null) ? ((UnrealObject)OtherComp).NativePtr : IntPtr.Zero);
		ptr->OtherBodyIndex = OtherBodyIndex;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BndEvt__BP_BridgeModels_BrokenMobile_Box_K2Node_ComponentBoundEvent_2_ComponentEndOverlapSignature__DelegateSignature_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_BridgeModels_BrokenMobile_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
