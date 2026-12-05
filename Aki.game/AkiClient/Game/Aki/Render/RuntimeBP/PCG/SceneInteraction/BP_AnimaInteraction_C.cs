using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interface;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG.SceneInteraction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/SceneInteraction/BP_AnimaInteraction.BP_AnimaInteraction_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_AnimaInteraction_C : AKuroBPEditorTickActor, IUnrealUObject, IUnrealObject, IBPI_DayNightEvent_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OnNotifyEnd_142B7BB44212D48928074EA2B856E6F8_FunctionParams
	{
		[FieldOffset(0)]
		public FName NotifyName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OnNotifyBegin_142B7BB44212D48928074EA2B856E6F8_FunctionParams
	{
		[FieldOffset(0)]
		public FName NotifyName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OnInterrupted_142B7BB44212D48928074EA2B856E6F8_FunctionParams
	{
		[FieldOffset(0)]
		public FName NotifyName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OnBlendOut_142B7BB44212D48928074EA2B856E6F8_FunctionParams
	{
		[FieldOffset(0)]
		public FName NotifyName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OnCompleted_142B7BB44212D48928074EA2B856E6F8_FunctionParams
	{
		[FieldOffset(0)]
		public FName NotifyName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OnNotifyEnd_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams
	{
		[FieldOffset(0)]
		public FName NotifyName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OnNotifyBegin_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams
	{
		[FieldOffset(0)]
		public FName NotifyName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OnInterrupted_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams
	{
		[FieldOffset(0)]
		public FName NotifyName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OnBlendOut_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams
	{
		[FieldOffset(0)]
		public FName NotifyName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OnCompleted_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams
	{
		[FieldOffset(0)]
		public FName NotifyName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/SceneInteraction/BP_AnimaInteraction.BP_AnimaInteraction_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SK_Col_Bui_42AM;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Delta_Seconds;

	internal static int __PropertyOffset_IsDaytime;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __OnNotifyEnd_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr;

	private static nint __OnNotifyBegin_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr;

	private static nint __OnInterrupted_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr;

	private static nint __OnBlendOut_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr;

	private static nint __OnCompleted_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr;

	private static nint __OnNotifyEnd_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr;

	private static nint __OnNotifyBegin_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr;

	private static nint __OnInterrupted_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr;

	private static nint __OnBlendOut_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr;

	private static nint __OnCompleted_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr;

	private static nint __OnEnterNight_NativeFunctionPtr;

	private static nint __OnEnterDay_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	public unsafe USkeletalMeshComponent? SK_Col_Bui_42AM
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SK_Col_Bui_42AM));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SK_Col_Bui_42AM), (IUnrealUObject)(object)value);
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

	public unsafe float Delta_Seconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Delta_Seconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Delta_Seconds) = value;
		}
	}

	public unsafe bool IsDaytime
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDaytime);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDaytime) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/PCG/SceneInteraction/BP_AnimaInteraction.BP_AnimaInteraction_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_AnimaInteraction_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_AnimaInteraction_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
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
	public unsafe virtual void OnNotifyEnd_142B7BB44212D48928074EA2B856E6F8(FName NotifyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnNotifyEnd_142B7BB44212D48928074EA2B856E6F8_FunctionParams* ptr = (__OnNotifyEnd_142B7BB44212D48928074EA2B856E6F8_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnNotifyEnd_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NotifyName, NotifyName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnNotifyEnd_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnNotifyBegin_142B7BB44212D48928074EA2B856E6F8(FName NotifyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnNotifyBegin_142B7BB44212D48928074EA2B856E6F8_FunctionParams* ptr = (__OnNotifyBegin_142B7BB44212D48928074EA2B856E6F8_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnNotifyBegin_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NotifyName, NotifyName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnNotifyBegin_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnInterrupted_142B7BB44212D48928074EA2B856E6F8(FName NotifyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnInterrupted_142B7BB44212D48928074EA2B856E6F8_FunctionParams* ptr = (__OnInterrupted_142B7BB44212D48928074EA2B856E6F8_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnInterrupted_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NotifyName, NotifyName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnInterrupted_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnBlendOut_142B7BB44212D48928074EA2B856E6F8(FName NotifyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnBlendOut_142B7BB44212D48928074EA2B856E6F8_FunctionParams* ptr = (__OnBlendOut_142B7BB44212D48928074EA2B856E6F8_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnBlendOut_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NotifyName, NotifyName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnBlendOut_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnCompleted_142B7BB44212D48928074EA2B856E6F8(FName NotifyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnCompleted_142B7BB44212D48928074EA2B856E6F8_FunctionParams* ptr = (__OnCompleted_142B7BB44212D48928074EA2B856E6F8_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnCompleted_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NotifyName, NotifyName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnCompleted_142B7BB44212D48928074EA2B856E6F8_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnNotifyEnd_194B232544CEDB40C8F0FA9B8B995E7B(FName NotifyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnNotifyEnd_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams* ptr = (__OnNotifyEnd_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnNotifyEnd_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NotifyName, NotifyName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnNotifyEnd_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnNotifyBegin_194B232544CEDB40C8F0FA9B8B995E7B(FName NotifyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnNotifyBegin_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams* ptr = (__OnNotifyBegin_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnNotifyBegin_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NotifyName, NotifyName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnNotifyBegin_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnInterrupted_194B232544CEDB40C8F0FA9B8B995E7B(FName NotifyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnInterrupted_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams* ptr = (__OnInterrupted_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnInterrupted_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NotifyName, NotifyName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnInterrupted_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnBlendOut_194B232544CEDB40C8F0FA9B8B995E7B(FName NotifyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnBlendOut_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams* ptr = (__OnBlendOut_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnBlendOut_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NotifyName, NotifyName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnBlendOut_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnCompleted_194B232544CEDB40C8F0FA9B8B995E7B(FName NotifyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnCompleted_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams* ptr = (__OnCompleted_194B232544CEDB40C8F0FA9B8B995E7B_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnCompleted_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NotifyName, NotifyName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnCompleted_194B232544CEDB40C8F0FA9B8B995E7B_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnEnterNight()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnEnterNight_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnEnterDay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnEnterDay_NativeFunctionPtr, (void*)null);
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
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_AnimaInteraction_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
