using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KismetInputLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKismetInputLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.KismetInputLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKismetInputLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKismetInputLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static bool Key_IsVectorAxis(in FKey? Key)
	{
		return __Key_IsVectorAxis_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsValid(in FKey? Key)
	{
		return __Key_IsValid_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsMouseButton(in FKey? Key)
	{
		return __Key_IsMouseButton_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsModifierKey(in FKey? Key)
	{
		return __Key_IsModifierKey_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsKeyboardKey(in FKey? Key)
	{
		return __Key_IsKeyboardKey_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsGamepadKey(in FKey? Key)
	{
		return __Key_IsGamepadKey_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsDigital(in FKey? Key)
	{
		return __Key_IsDigital_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsButtonAxis(in FKey? Key)
	{
		return __Key_IsButtonAxis_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsAxis3D(in FKey? Key)
	{
		return __Key_IsAxis3D_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsAxis2D(in FKey? Key)
	{
		return __Key_IsAxis2D_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsAxis1D(in FKey? Key)
	{
		return __Key_IsAxis1D_Internal((Key ?? new FKey()).NativePtr);
	}

	public static bool Key_IsAnalog(in FKey? Key)
	{
		return __Key_IsAnalog_Internal((Key ?? new FKey()).NativePtr);
	}

	public static FText Key_GetDisplayName(in FKey? Key)
	{
		return new FText(__Key_GetDisplayName_Internal((Key ?? new FKey()).NativePtr), null);
	}

	public static FText InputChord_GetDisplayName(in FInputChord? Key)
	{
		return new FText(__InputChord_GetDisplayName_Internal((Key ?? new FInputChord()).NativePtr), null);
	}

	public static bool EqualEqual_KeyKey(FKey? A, FKey? B)
	{
		return __EqualEqual_KeyKey_Internal((A ?? new FKey()).NativePtr, (B ?? new FKey()).NativePtr);
	}

	public static bool EqualEqual_InputChordInputChord(FInputChord? A, FInputChord? B)
	{
		return __EqualEqual_InputChordInputChord_Internal((A ?? new FInputChord()).NativePtr, (B ?? new FInputChord()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CalibrateTilt();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsVectorAxis_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsValid_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsMouseButton_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsModifierKey_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsKeyboardKey_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsGamepadKey_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsDigital_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsButtonAxis_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsAxis3D_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsAxis2D_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsAxis1D_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Key_IsAnalog_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Key_GetDisplayName_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __InputChord_GetDisplayName_Internal(nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_KeyKey_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_InputChordInputChord_Internal(nint A, nint B);

	static UKismetInputLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KismetInputLibrary");
	}

	protected UKismetInputLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
