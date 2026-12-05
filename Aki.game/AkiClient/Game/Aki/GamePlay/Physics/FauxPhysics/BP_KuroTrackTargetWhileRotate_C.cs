using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.Physics.FauxPhysics;

[UnrealObjectPath("/Game/Aki/GamePlay/Physics/FauxPhysics/BP_KuroTrackTargetWhileRotate.BP_KuroTrackTargetWhileRotate_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KuroTrackTargetWhileRotate_C : AActor, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/Physics/FauxPhysics/BP_KuroTrackTargetWhileRotate.BP_KuroTrackTargetWhileRotate_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KuroFauxPhysicsAxisRotate;

	internal static int __PropertyOffset_KuroFauxPhysicsConeRotate;

	internal static int __PropertyOffset_KuroFauxPhysicsFreeRotate;

	internal static int __PropertyOffset_KuroFauxPhysicsTrackTarget;

	public unsafe UKuroFauxPhysicsAxisRotateComponent? KuroFauxPhysicsAxisRotate
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroFauxPhysicsAxisRotateComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFauxPhysicsAxisRotate));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFauxPhysicsAxisRotate), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroFauxPhysicsConeRotateComponent? KuroFauxPhysicsConeRotate
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroFauxPhysicsConeRotateComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFauxPhysicsConeRotate));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFauxPhysicsConeRotate), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroFauxPhysicsFreeRotateComponent? KuroFauxPhysicsFreeRotate
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroFauxPhysicsFreeRotateComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFauxPhysicsFreeRotate));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFauxPhysicsFreeRotate), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroFauxPhysicsTrackTargetComponent? KuroFauxPhysicsTrackTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroFauxPhysicsTrackTargetComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFauxPhysicsTrackTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFauxPhysicsTrackTarget), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/Physics/FauxPhysics/BP_KuroTrackTargetWhileRotate.BP_KuroTrackTargetWhileRotate_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KuroTrackTargetWhileRotate_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KuroTrackTargetWhileRotate_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_KuroTrackTargetWhileRotate_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
