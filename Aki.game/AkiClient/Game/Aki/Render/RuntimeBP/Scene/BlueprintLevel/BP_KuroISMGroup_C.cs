using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.BlueprintLevel;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/BlueprintLevel/BP_KuroISMGroup.BP_KuroISMGroup_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KuroISMGroup_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __Timer_FunctionParams
	{
		[FieldOffset(0)]
		public float ElapsedTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 280)]
	protected ref struct __MaterialParameterGradient_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltalTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 5)]
	protected ref struct __IsEditor_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsEditor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/BlueprintLevel/BP_KuroISMGroup.BP_KuroISMGroup_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_HideLogicallyOnBeginPlay;

	internal static int __PropertyOffset_DitherProgress;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_IsTick;

	internal static int __PropertyOffset_DeltaSeconds;

	internal static int __PropertyOffset_Time;

	internal static int __PropertyOffset_IsShow;

	internal static int __PropertyOffset_ParameterName;

	internal static int __PropertyOffset_FloatPar_Start;

	internal static int __PropertyOffset_FloatPar_End;

	private static nint __Timer_NativeFunctionPtr;

	private static nint __MaterialParameterGradient_NativeFunctionPtr;

	private static nint __SeyLogicallyShowForAllChildren_NativeFunctionPtr;

	private static nint __SeyLogicallyHiddenForAllChildren_NativeFunctionPtr;

	private static nint __EditorValidCheck_NativeFunctionPtr;

	private static nint __IsEditor_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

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

	public unsafe bool HideLogicallyOnBeginPlay
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideLogicallyOnBeginPlay);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideLogicallyOnBeginPlay) = value;
		}
	}

	public unsafe float DitherProgress
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DitherProgress);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DitherProgress) = value;
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe bool IsTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTick) = value;
		}
	}

	public unsafe float DeltaSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaSeconds) = value;
		}
	}

	public unsafe float Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time) = value;
		}
	}

	public unsafe bool IsShow
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShow);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShow) = value;
		}
	}

	public unsafe FName ParameterName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParameterName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParameterName), value);
		}
	}

	public unsafe float FloatPar_Start
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatPar_Start);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatPar_Start) = value;
		}
	}

	public unsafe float FloatPar_End
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatPar_End);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatPar_End) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Scene/BlueprintLevel/BP_KuroISMGroup.BP_KuroISMGroup_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KuroISMGroup_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KuroISMGroup_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void Timer(ref float ElapsedTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Timer_FunctionParams* ptr = (__Timer_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Timer_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ElapsedTime = ElapsedTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Timer_NativeFunctionPtr, (void*)ptr);
		ElapsedTime = ptr->ElapsedTime;
	}

	[SkipLocalsInit]
	public unsafe virtual void MaterialParameterGradient(float DeltalTime)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__MaterialParameterGradient_FunctionParams* ptr = (__MaterialParameterGradient_FunctionParams*)(((long)stackalloc byte[295] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__MaterialParameterGradient_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltalTime = DeltalTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __MaterialParameterGradient_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SeyLogicallyShowForAllChildren()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SeyLogicallyShowForAllChildren_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SeyLogicallyHiddenForAllChildren()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SeyLogicallyHiddenForAllChildren_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EditorValidCheck()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorValidCheck_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void IsEditor(ref bool IsEditor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IsEditor_FunctionParams* ptr = (__IsEditor_FunctionParams*)(((long)stackalloc byte[20] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsEditor_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsEditor = IsEditor;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsEditor_NativeFunctionPtr, (void*)ptr);
		IsEditor = ptr->IsEditor;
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

	protected BP_KuroISMGroup_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
