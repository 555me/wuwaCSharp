#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroActorStreamingHandle")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public class UKuroActorStreamingHandle : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroActorStreamingHandle";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnCompleted;

	private FKuroActorStreamingCompleted? _OnCompleted;

	public FKuroActorStreamingCompleted OnCompleted
	{
		get
		{
			FastCheckIsValid();
			return _OnCompleted ?? (_OnCompleted = new FKuroActorStreamingCompleted(NativePtr + __PropertyOffset_OnCompleted, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnCompleted, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroActorStreamingHandle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroActorStreamingHandle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool IsCompleted()
	{
		return __IsCompleted_Internal(NativePtr);
	}

	public bool IsCancelled()
	{
		return __IsCancelled_Internal(NativePtr);
	}

	public int GetRequestedCount()
	{
		return __GetRequestedCount_Internal(NativePtr);
	}

	public int GetLoadedCount()
	{
		return __GetLoadedCount_Internal(NativePtr);
	}

	public void Cancel()
	{
		__Cancel_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsCompleted_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsCancelled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetRequestedCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetLoadedCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Cancel_Internal(nint @this);

	static UKuroActorStreamingHandle()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroActorStreamingHandle");
	}

	protected UKuroActorStreamingHandle(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
