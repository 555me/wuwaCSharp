using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.InteractiveObject;

[UnrealObjectPath("/Game/Aki/GamePlay/InteractiveObject/BP_PhysicInteractProxy.BP_PhysicInteractProxy_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_PhysicInteractProxy_C : AKuroGameBudgetBlueprintActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetRadiusAndHeight_FunctionParams
	{
		[FieldOffset(0)]
		public float radius;

		[FieldOffset(4)]
		public float height;
	}

	public const string __ObjectPath = "/Game/Aki/GamePlay/InteractiveObject/BP_PhysicInteractProxy.BP_PhysicInteractProxy_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Capsule;

	private static nint __SetRadiusAndHeight_NativeFunctionPtr;

	public unsafe UCapsuleComponent? Capsule
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCapsuleComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Capsule));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Capsule), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/InteractiveObject/BP_PhysicInteractProxy.BP_PhysicInteractProxy_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_PhysicInteractProxy_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_PhysicInteractProxy_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetRadiusAndHeight(float radius, float height)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetRadiusAndHeight_FunctionParams* ptr = (__SetRadiusAndHeight_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetRadiusAndHeight_NativeFunctionPtr), (void*)ptr, 1);
		ptr->radius = radius;
		ptr->height = height;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetRadiusAndHeight_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_PhysicInteractProxy_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
