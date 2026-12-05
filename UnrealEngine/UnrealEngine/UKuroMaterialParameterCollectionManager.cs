using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialParameterCollectionManager")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UKuroMaterialParameterCollectionManager : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetVectorParameterValueTimeCurve_FunctionParams
	{
		[FieldOffset(0)]
		public nint WorldContextObject;

		[FieldOffset(8)]
		public nint Collection;

		[FieldOffset(16)]
		public FName ParameterName;

		[FieldOffset(28)]
		public FLinearColor ParameterValueTarget;

		[FieldOffset(44)]
		public FLinearColor ParameterValueStart;

		[FieldOffset(60)]
		public float Duration;

		[FieldOffset(64)]
		public nint World;

		[FieldOffset(72)]
		public bool UseStartVal;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __SetScalarParameterValueTimeCurve_FunctionParams
	{
		[FieldOffset(0)]
		public nint WorldContextObject;

		[FieldOffset(8)]
		public nint Collection;

		[FieldOffset(16)]
		public FName ParameterName;

		[FieldOffset(28)]
		public float ParameterValueTarget;

		[FieldOffset(32)]
		public float ParameterValueStart;

		[FieldOffset(36)]
		public float Duration;

		[FieldOffset(40)]
		public nint World;

		[FieldOffset(48)]
		public bool UseStartVal;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialParameterCollectionManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SetVectorParameterValueTimeCurve_NativeFunctionPtr;

	private static nint __SetScalarParameterValueTimeCurve_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMaterialParameterCollectionManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMaterialParameterCollectionManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void SetVectorParameterValueTimeCurve(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, FLinearColor ParameterValueTarget, FLinearColor ParameterValueStart, float Duration, UWorld? World, bool UseStartVal)
	{
		__SetVectorParameterValueTimeCurve_FunctionParams* ptr = (__SetVectorParameterValueTimeCurve_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetVectorParameterValueTimeCurve_NativeFunctionPtr, ptr);
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->Collection = Collection?.NativePtr ?? IntPtr.Zero;
		ptr->ParameterName = ParameterName;
		ptr->ParameterValueTarget = ParameterValueTarget;
		ptr->ParameterValueStart = ParameterValueStart;
		ptr->Duration = Duration;
		ptr->World = World?.NativePtr ?? IntPtr.Zero;
		ptr->UseStartVal = UseStartVal;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetVectorParameterValueTimeCurve_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetScalarParameterValueTimeCurve(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, float ParameterValueTarget, float ParameterValueStart, float Duration, UWorld? World, bool UseStartVal)
	{
		__SetScalarParameterValueTimeCurve_FunctionParams* ptr = (__SetScalarParameterValueTimeCurve_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetScalarParameterValueTimeCurve_NativeFunctionPtr, ptr);
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->Collection = Collection?.NativePtr ?? IntPtr.Zero;
		ptr->ParameterName = ParameterName;
		ptr->ParameterValueTarget = ParameterValueTarget;
		ptr->ParameterValueStart = ParameterValueStart;
		ptr->Duration = Duration;
		ptr->World = World?.NativePtr ?? IntPtr.Zero;
		ptr->UseStartVal = UseStartVal;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetScalarParameterValueTimeCurve_NativeFunctionPtr, ptr);
	}

	static UKuroMaterialParameterCollectionManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialParameterCollectionManager");
	}

	protected UKuroMaterialParameterCollectionManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
