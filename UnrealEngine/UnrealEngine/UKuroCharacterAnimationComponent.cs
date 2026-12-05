using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroCharacterAnimationComponent")]
[UnrealStructLayout(560, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 560)]
public class UKuroCharacterAnimationComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SetOriginLocation_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __GetTransformOffsetInWorld_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform Child;

		[FieldOffset(48)]
		public FTransform Parent;

		[FieldOffset(96)]
		public bool InUseLocalMode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __D_GetTransformOffsetInWorld_FunctionParams
	{
		[FieldOffset(0)]
		public FTransformDouble Child;

		[FieldOffset(64)]
		public FTransformDouble Parent;

		[FieldOffset(128)]
		public bool InUseLocalMode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __AddModelQuat_FunctionParams
	{
		[FieldOffset(0)]
		public FQuat Quat;

		[FieldOffset(16)]
		public bool LockCenter;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __AddModelLocation_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Offset;
	}

	public new const string __ObjectPath = "/Script/KuroComponent.KuroCharacterAnimationComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BufferTimeLength;

	internal static int __PropertyOffset_BufferNowTime;

	private static nint __StopModelBuffer_NativeFunctionPtr;

	private static nint __SetOriginLocation_NativeFunctionPtr;

	private static nint __ResetModelQuat_NativeFunctionPtr;

	private static nint __ResetModelLocation_NativeFunctionPtr;

	private static nint __GetTransformOffsetInWorld_NativeFunctionPtr;

	private static nint __D_GetTransformOffsetInWorld_NativeFunctionPtr;

	private static nint __AddModelQuat_NativeFunctionPtr;

	private static nint __AddModelLocation_NativeFunctionPtr;

	public unsafe float BufferTimeLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BufferTimeLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BufferTimeLength) = value;
		}
	}

	public unsafe float BufferNowTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BufferNowTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BufferNowTime) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCharacterAnimationComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCharacterAnimationComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void StopModelBuffer()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __StopModelBuffer_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void SetOriginLocation(FVector Location)
	{
		__SetOriginLocation_FunctionParams* ptr = (__SetOriginLocation_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetOriginLocation_NativeFunctionPtr, ptr);
		ptr->Location = Location;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetOriginLocation_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void ResetModelQuat()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ResetModelQuat_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void ResetModelLocation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ResetModelLocation_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void GetTransformOffsetInWorld(FTransform Child, FTransform Parent, bool InUseLocalMode = false)
	{
		__GetTransformOffsetInWorld_FunctionParams* ptr = (__GetTransformOffsetInWorld_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTransformOffsetInWorld_NativeFunctionPtr, ptr);
		ptr->Child = Child;
		ptr->Parent = Parent;
		ptr->InUseLocalMode = InUseLocalMode;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTransformOffsetInWorld_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void D_GetTransformOffsetInWorld(FTransformDouble Child, FTransformDouble Parent, bool InUseLocalMode = false)
	{
		__D_GetTransformOffsetInWorld_FunctionParams* ptr = (__D_GetTransformOffsetInWorld_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__D_GetTransformOffsetInWorld_NativeFunctionPtr, ptr);
		ptr->Child = Child;
		ptr->Parent = Parent;
		ptr->InUseLocalMode = InUseLocalMode;
		UnrealReflectionUtils.CallUFunction(NativePtr, __D_GetTransformOffsetInWorld_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void AddModelQuat(FQuat Quat, bool LockCenter)
	{
		__AddModelQuat_FunctionParams* ptr = (__AddModelQuat_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddModelQuat_NativeFunctionPtr, ptr);
		ptr->Quat = Quat;
		ptr->LockCenter = LockCenter;
		UnrealReflectionUtils.CallUFunction(NativePtr, __AddModelQuat_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void AddModelLocation(FVector Offset)
	{
		__AddModelLocation_FunctionParams* ptr = (__AddModelLocation_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddModelLocation_NativeFunctionPtr, ptr);
		ptr->Offset = Offset;
		UnrealReflectionUtils.CallUFunction(NativePtr, __AddModelLocation_NativeFunctionPtr, ptr);
	}

	static UKuroCharacterAnimationComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroCharacterAnimationComponent");
	}

	protected UKuroCharacterAnimationComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
