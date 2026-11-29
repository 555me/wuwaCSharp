using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroData.KuroTraceLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroTraceLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroData.KuroTraceLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTraceLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTraceLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static bool SphereTrace(UTraceSphereElement? Element, string ProfileKey)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		bool result = __SphereTrace_Internal(Element?.NativePtr ?? IntPtr.Zero, in ProfileKey2);
		FString.NativeDestruct(&ProfileKey2);
		return result;
	}

	public unsafe static bool ShapeTrace(UShapeComponent? InShapeComp, UTraceBaseElement? Element, in FName TraceTagName, string ProfileKey)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		fixed (FName* ptr = &TraceTagName)
		{
			void* ptr2 = ptr;
			bool result = __ShapeTrace_Internal(InShapeComp?.NativePtr ?? IntPtr.Zero, Element?.NativePtr ?? IntPtr.Zero, in TraceTagName, in ProfileKey2);
			FString.NativeDestruct(&ProfileKey2);
			return result;
		}
	}

	public unsafe static bool LineTrace(UTraceLineElement? Element, string ProfileKey)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		bool result = __LineTrace_Internal(Element?.NativePtr ?? IntPtr.Zero, in ProfileKey2);
		FString.NativeDestruct(&ProfileKey2);
		return result;
	}

	public unsafe static bool CapsuleTrace(UTraceCapsuleElement? Element, string ProfileKey)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		bool result = __CapsuleTrace_Internal(Element?.NativePtr ?? IntPtr.Zero, in ProfileKey2);
		FString.NativeDestruct(&ProfileKey2);
		return result;
	}

	public unsafe static bool BoxTrace(UTraceBoxElement? Element, string ProfileKey)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		bool result = __BoxTrace_Internal(Element?.NativePtr ?? IntPtr.Zero, in ProfileKey2);
		FString.NativeDestruct(&ProfileKey2);
		return result;
	}

	public unsafe static void AsyncSphereTrace(UTraceSphereElement? Element, string ProfileKey, in FAsyncTraceDelegate? Delegate, double Frame, double Index)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		__AsyncSphereTrace_Internal(Element?.NativePtr ?? IntPtr.Zero, in ProfileKey2, Delegate?.NativePtr ?? 0, Frame, Index);
		FString.NativeDestruct(&ProfileKey2);
	}

	public unsafe static void AsyncLineTrace(UTraceLineElement? Element, string ProfileKey, in FAsyncTraceDelegate? Delegate, double Frame, double Index)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		__AsyncLineTrace_Internal(Element?.NativePtr ?? IntPtr.Zero, in ProfileKey2, Delegate?.NativePtr ?? 0, Frame, Index);
		FString.NativeDestruct(&ProfileKey2);
	}

	public unsafe static void AsyncCapsuleTrace(UTraceCapsuleElement? Element, string ProfileKey, in FAsyncTraceDelegate? Delegate, double Frame, double Index)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		__AsyncCapsuleTrace_Internal(Element?.NativePtr ?? IntPtr.Zero, in ProfileKey2, Delegate?.NativePtr ?? 0, Frame, Index);
		FString.NativeDestruct(&ProfileKey2);
	}

	public unsafe static void AsyncBoxTrace(UTraceBoxElement? Element, string ProfileKey, in FAsyncTraceDelegate? Delegate, double Frame, double Index)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		__AsyncBoxTrace_Internal(Element?.NativePtr ?? IntPtr.Zero, in ProfileKey2, Delegate?.NativePtr ?? 0, Frame, Index);
		FString.NativeDestruct(&ProfileKey2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SphereTrace_Internal(nint Element, in FString ProfileKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ShapeTrace_Internal(nint InShapeComp, nint Element, in FName TraceTagName, in FString ProfileKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LineTrace_Internal(nint Element, in FString ProfileKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CapsuleTrace_Internal(nint Element, in FString ProfileKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxTrace_Internal(nint Element, in FString ProfileKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AsyncSphereTrace_Internal(nint Element, in FString ProfileKey, nint Delegate, double Frame, double Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AsyncLineTrace_Internal(nint Element, in FString ProfileKey, nint Delegate, double Frame, double Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AsyncCapsuleTrace_Internal(nint Element, in FString ProfileKey, nint Delegate, double Frame, double Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AsyncBoxTrace_Internal(nint Element, in FString ProfileKey, nint Delegate, double Frame, double Index);

	static UKuroTraceLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroData.KuroTraceLibrary");
	}

	protected UKuroTraceLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
