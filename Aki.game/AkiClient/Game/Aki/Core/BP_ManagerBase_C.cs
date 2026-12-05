using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.UI.Manager;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core;

[UnrealObjectPath("/Game/Aki/Core/BP_ManagerBase.BP_ManagerBase_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_ManagerBase_C : UObject, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/BP_ManagerBase.BP_ManagerBase_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_界面管理器;

	internal static int __PropertyOffset_事件管理器;

	private static nint __OnLeaveWorld_NativeFunctionPtr;

	public unsafe UObject? 界面管理器
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_界面管理器));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_界面管理器), (IUnrealUObject)(object)value);
		}
	}

	public unsafe BP_EventManager_C? 事件管理器
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_EventManager_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_事件管理器));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_事件管理器), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Core/BP_ManagerBase.BP_ManagerBase_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_ManagerBase_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_ManagerBase_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void OnLeaveWorld()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnLeaveWorld_NativeFunctionPtr, (void*)null);
	}

	protected BP_ManagerBase_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
