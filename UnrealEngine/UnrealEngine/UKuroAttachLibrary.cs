using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroAttachLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAttachLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroAttachLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAttachLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAttachLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SetSkipParentTransformUpdate(USceneComponent? Component, bool bSkip, bool bSyncOnRestore)
	{
		__SetSkipParentTransformUpdate_Internal(Component?.NativePtr ?? IntPtr.Zero, bSkip, bSyncOnRestore);
	}

	public unsafe static bool KuroAttachToComponentWithLocationAxisFilter(AActor? Child, USceneComponent? ParentComponent, in FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies, bool bIgnoreTargetLocationX, bool bIgnoreTargetLocationY, bool bIgnoreTargetLocationZ)
	{
		fixed (FName* ptr = &SocketName)
		{
			void* ptr2 = ptr;
			return __KuroAttachToComponentWithLocationAxisFilter_Internal(Child?.NativePtr ?? IntPtr.Zero, ParentComponent?.NativePtr ?? IntPtr.Zero, in SocketName, LocationRule, RotationRule, ScaleRule, bWeldSimulatedBodies, bIgnoreTargetLocationX, bIgnoreTargetLocationY, bIgnoreTargetLocationZ);
		}
	}

	public unsafe static bool KuroAttachToActorWithLocationAxisFilter(AActor? Child, AActor? Parent, in FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies, bool bIgnoreTargetLocationX, bool bIgnoreTargetLocationY, bool bIgnoreTargetLocationZ)
	{
		fixed (FName* ptr = &SocketName)
		{
			void* ptr2 = ptr;
			return __KuroAttachToActorWithLocationAxisFilter_Internal(Child?.NativePtr ?? IntPtr.Zero, Parent?.NativePtr ?? IntPtr.Zero, in SocketName, LocationRule, RotationRule, ScaleRule, bWeldSimulatedBodies, bIgnoreTargetLocationX, bIgnoreTargetLocationY, bIgnoreTargetLocationZ);
		}
	}

	public static void ClearKuroLocationAxisFilteredAttach(AActor? Child)
	{
		__ClearKuroLocationAxisFilteredAttach_Internal(Child?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkipParentTransformUpdate_Internal(nint Component, bool bSkip, bool bSyncOnRestore);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __KuroAttachToComponentWithLocationAxisFilter_Internal(nint Child, nint ParentComponent, in FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies, bool bIgnoreTargetLocationX, bool bIgnoreTargetLocationY, bool bIgnoreTargetLocationZ);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __KuroAttachToActorWithLocationAxisFilter_Internal(nint Child, nint Parent, in FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies, bool bIgnoreTargetLocationX, bool bIgnoreTargetLocationY, bool bIgnoreTargetLocationZ);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearKuroLocationAxisFilteredAttach_Internal(nint Child);

	static UKuroAttachLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroAttachLibrary");
	}

	protected UKuroAttachLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
