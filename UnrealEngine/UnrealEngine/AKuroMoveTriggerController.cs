#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroMoveTriggerController")]
[UnrealStructLayout(1080, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1080)]
public class AKuroMoveTriggerController : AInfo, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMovement.KuroMoveTriggerController";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Callback;

	private FOnKuroMovementTrigger? _Callback;

	internal static int __PropertyOffset_Records;

	private TArray<FOverlapActorRecord>? _Records;

	public FOnKuroMovementTrigger Callback
	{
		get
		{
			FastCheckIsValid();
			return _Callback ?? (_Callback = new FOnKuroMovementTrigger(NativePtr + __PropertyOffset_Callback, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_Callback, value?.NativePtr ?? 0);
		}
	}

	public TArray<FOverlapActorRecord> Records
	{
		get
		{
			FastCheckIsValid();
			return _Records ?? (_Records = new TArray<FOverlapActorRecord>(NativePtr + __PropertyOffset_Records, this));
		}
		set
		{
			Records.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroMoveTriggerController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroMoveTriggerController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnRegisterController();

	public static void RegisterController(AKuroMoveTriggerController? ControllerPtr)
	{
		__RegisterController_Internal(ControllerPtr?.NativePtr ?? IntPtr.Zero);
	}

	public void InitAllTriggers()
	{
		__InitAllTriggers_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterController_Internal(nint ControllerPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitAllTriggers_Internal(nint @this);

	static AKuroMoveTriggerController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroMoveTriggerController");
	}

	protected AKuroMoveTriggerController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
