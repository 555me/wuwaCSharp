using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.LoadMapNotify")]
[UnrealStructLayout(392, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 392)]
public class ULoadMapNotify : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.LoadMapNotify";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULoadMapNotify()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULoadMapNotify(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe int UnloadStreamLevel(in FName Path, bool bShouldBlockOnLoad)
	{
		fixed (FName* ptr = &Path)
		{
			void* ptr2 = ptr;
			return __UnloadStreamLevel_Internal(NativePtr, in Path, bShouldBlockOnLoad);
		}
	}

	public void OnUnLoadStreamLevel(int LinkID)
	{
		__OnUnLoadStreamLevel_Internal(NativePtr, LinkID);
	}

	public void OnLoadStreamLevel(int LinkID)
	{
		__OnLoadStreamLevel_Internal(NativePtr, LinkID);
	}

	public unsafe int LoadStreamLevel(in FName Path, bool bMakeVisibleAfterLoad, bool bShouldBlockOnLoad)
	{
		fixed (FName* ptr = &Path)
		{
			void* ptr2 = ptr;
			return __LoadStreamLevel_Internal(NativePtr, in Path, bMakeVisibleAfterLoad, bShouldBlockOnLoad);
		}
	}

	public void Clear()
	{
		__Clear_Internal(NativePtr);
	}

	public void BindUnLoadStreamLevel(FUnLoadStreamLevelDelegate? UnLoadStreamLevelHandler)
	{
		__BindUnLoadStreamLevel_Internal(NativePtr, UnLoadStreamLevelHandler?.NativePtr ?? 0);
	}

	public void BindLoadStreamLevel(FLoadStreamLevelDelegate? LoadStreamLevelHandler)
	{
		__BindLoadStreamLevel_Internal(NativePtr, LoadStreamLevelHandler?.NativePtr ?? 0);
	}

	public void BindEndLoadTransitionMap(FEndLoadTransitionMapDelegate? EndLoadTransitionMapHandler)
	{
		__BindEndLoadTransitionMap_Internal(NativePtr, EndLoadTransitionMapHandler?.NativePtr ?? 0);
	}

	public void BindEndLoadMap(FEndLoadMapDelegate? EndLoadMapHandler)
	{
		__BindEndLoadMap_Internal(NativePtr, EndLoadMapHandler?.NativePtr ?? 0);
	}

	public void BindBeginTravelLoadMap(FBeginTravelLoadMapDelegate? BeginTravelLoadMapHandler)
	{
		__BindBeginTravelLoadMap_Internal(NativePtr, BeginTravelLoadMapHandler?.NativePtr ?? 0);
	}

	public void BindBeginLoadMap(FBeginLoadMapDelegate? BeginLoadMapHandler)
	{
		__BindBeginLoadMap_Internal(NativePtr, BeginLoadMapHandler?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UnloadStreamLevel_Internal(nint @this, in FName Path, bool bShouldBlockOnLoad);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUnLoadStreamLevel_Internal(nint @this, int LinkID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLoadStreamLevel_Internal(nint @this, int LinkID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __LoadStreamLevel_Internal(nint @this, in FName Path, bool bMakeVisibleAfterLoad, bool bShouldBlockOnLoad);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Clear_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindUnLoadStreamLevel_Internal(nint @this, nint UnLoadStreamLevelHandler);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindLoadStreamLevel_Internal(nint @this, nint LoadStreamLevelHandler);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindEndLoadTransitionMap_Internal(nint @this, nint EndLoadTransitionMapHandler);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindEndLoadMap_Internal(nint @this, nint EndLoadMapHandler);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindBeginTravelLoadMap_Internal(nint @this, nint BeginTravelLoadMapHandler);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindBeginLoadMap_Internal(nint @this, nint BeginLoadMapHandler);

	static ULoadMapNotify()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.LoadMapNotify");
	}

	protected ULoadMapNotify(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
