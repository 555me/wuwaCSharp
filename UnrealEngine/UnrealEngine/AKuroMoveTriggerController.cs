#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroMoveTriggerController")]
[UnrealStructLayout(1080, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1080)]
public class AKuroMoveTriggerController : AInfo, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __RegisterController_FunctionParams
	{
		[FieldOffset(0)]
		public nint ControllerPtr;
	}

	public new const string __ObjectPath = "/Script/KuroMovement.KuroMoveTriggerController";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Callback;

	private FOnKuroMovementTrigger? _Callback;

	internal static int __PropertyOffset_Records;

	private TArray<FOverlapActorRecord>? _Records;

	private static nint __UnRegisterController_NativeFunctionPtr;

	private static nint __RegisterController_NativeFunctionPtr;

	private static nint __InitAllTriggers_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static void UnRegisterController()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnRegisterController_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void RegisterController(AKuroMoveTriggerController? ControllerPtr)
	{
		__RegisterController_FunctionParams* ptr = (__RegisterController_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterController_NativeFunctionPtr, ptr);
		ptr->ControllerPtr = ControllerPtr?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterController_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InitAllTriggers()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __InitAllTriggers_NativeFunctionPtr, null);
	}

	static AKuroMoveTriggerController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroMoveTriggerController");
	}

	protected AKuroMoveTriggerController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
