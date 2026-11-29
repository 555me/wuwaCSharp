using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/BP_InteractionMaterialController.BP_InteractionMaterialController_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_InteractionMaterialController_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __ChangeVectorParameter_FunctionParams
	{
		[FieldOffset(0)]
		public FLinearColor VectorParameter;

		[FieldOffset(16)]
		public FString VectorParameterName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __ChangeScalarParameter_FunctionParams
	{
		[FieldOffset(0)]
		public float FloatParameter;

		[FieldOffset(8)]
		public FString FloatParameterName;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/BP_InteractionMaterialController.BP_InteractionMaterialController_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Float;

	internal static int __PropertyOffset_ScalarName;

	internal static int __PropertyOffset_Actor;

	private TArray<AActor>? _Actor;

	internal static int __PropertyOffset_VectorName;

	internal static int __PropertyOffset_Vector;

	private static nint __ChangeVectorParameter_NativeFunctionPtr;

	private static nint __ChangeScalarParameter_NativeFunctionPtr;

	private static nint __ForEach_NativeFunctionPtr;

	private static nint __Test_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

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

	public unsafe float Float
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Float);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Float) = value;
		}
	}

	public unsafe string ScalarName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScalarName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScalarName), value);
		}
	}

	public TArray<AActor> Actor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Actor ?? (_Actor = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_Actor, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(Actor, value);
		}
	}

	public unsafe string VectorName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VectorName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VectorName), value);
		}
	}

	public unsafe FLinearColor Vector
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Vector));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Vector), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Scene/Interaction/BP_InteractionMaterialController.BP_InteractionMaterialController_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_InteractionMaterialController_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_InteractionMaterialController_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void ChangeVectorParameter(FLinearColor VectorParameter, string VectorParameterName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		__ChangeVectorParameter_FunctionParams* ptr = (__ChangeVectorParameter_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ChangeVectorParameter_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->VectorParameter, VectorParameter);
		FString.CopyFrom((void*)(&ptr->VectorParameterName), VectorParameterName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ChangeVectorParameter_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__ChangeVectorParameter_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void ChangeScalarParameter(float FloatParameter, string FloatParameterName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		__ChangeScalarParameter_FunctionParams* ptr = (__ChangeScalarParameter_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ChangeScalarParameter_NativeFunctionPtr), (void*)ptr, 1);
		ptr->FloatParameter = FloatParameter;
		FString.CopyFrom((void*)(&ptr->FloatParameterName), FloatParameterName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ChangeScalarParameter_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__ChangeScalarParameter_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void ForEach()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ForEach_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Test()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Test_NativeFunctionPtr, (void*)null);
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

	protected BP_InteractionMaterialController_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
