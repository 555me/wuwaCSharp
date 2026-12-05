using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroSubLevelVisibleSubsystem")]
[UnrealStructLayout(192, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 192)]
public class UKuroSubLevelVisibleSubsystem : UGameInstanceSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroSubLevelVisibleSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSubLevelVisibleSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSubLevelVisibleSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetOneFrameExecuteCount(int Count)
	{
		__SetOneFrameExecuteCount_Internal(NativePtr, Count);
	}

	public bool SetLevelActorsVisible(int LinkId, bool Visible, FSetVisibleFinishDelegate? FinishCallback)
	{
		return __SetLevelActorsVisible_Internal(NativePtr, LinkId, Visible, FinishCallback?.NativePtr ?? 0);
	}

	public void RemoveLevel(int LinkId)
	{
		__RemoveLevel_Internal(NativePtr, LinkId);
	}

	public static UKuroSubLevelVisibleSubsystem? GetSubSystem(UGameInstance? GameInstance)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroSubLevelVisibleSubsystem>(__GetSubSystem_Internal(GameInstance?.NativePtr ?? IntPtr.Zero));
	}

	public void AddLevel(int LinkId, ULevel? Level)
	{
		__AddLevel_Internal(NativePtr, LinkId, Level?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOneFrameExecuteCount_Internal(nint @this, int Count);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetLevelActorsVisible_Internal(nint @this, int LinkId, bool Visible, nint FinishCallback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveLevel_Internal(nint @this, int LinkId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSubSystem_Internal(nint GameInstance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddLevel_Internal(nint @this, int LinkId, nint Level);

	static UKuroSubLevelVisibleSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroSubLevelVisibleSubsystem");
	}

	protected UKuroSubLevelVisibleSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
