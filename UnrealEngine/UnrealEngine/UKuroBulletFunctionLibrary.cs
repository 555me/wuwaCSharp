using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.KuroBulletFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroBulletFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBulletCore.KuroBulletFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBulletFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBulletFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static int SpawnPattern(IBulletContext? PatternContext, UKuroBulletPatternDataAsset? PatternDA)
	{
		FScriptInterface PatternContext2 = new FScriptInterface(PatternContext, PatternContext?.InterfaceOffset() ?? 0);
		return __SpawnPattern_Internal(in PatternContext2, PatternDA?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetShowEmitterDebugDraw(bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetShowBulletCollision(bool Value);

	public static void DestroyPatternsByOwner(AActor? Owner)
	{
		__DestroyPatternsByOwner_Internal(Owner?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyPattern(int PatternId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyBulletById(int BulletEntityId, bool ClearOwner = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnPattern_Internal(in FScriptInterface PatternContext, nint PatternDA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyPatternsByOwner_Internal(nint Owner);

	static UKuroBulletFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBulletCore.KuroBulletFunctionLibrary");
	}

	protected UKuroBulletFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
