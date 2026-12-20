using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CameraModifier")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UCameraModifier : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2672)]
	protected ref struct __BlueprintModifyPostProcess_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;

		[FieldOffset(4)]
		public float PostProcessBlendWeight;

		[FieldOffset(16)]
		public byte PostProcessSettings;
	}

	[StructLayout(LayoutKind.Explicit, Size = 60)]
	protected ref struct __BlueprintModifyCamera_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;

		[FieldOffset(4)]
		public FVector ViewLocation;

		[FieldOffset(16)]
		public FRotator ViewRotation;

		[FieldOffset(28)]
		public float FOV;

		[FieldOffset(32)]
		public FVector NewViewLocation;

		[FieldOffset(44)]
		public FRotator NewViewRotation;

		[FieldOffset(56)]
		public float NewFOV;
	}

	public new const string __ObjectPath = "/Script/Engine.CameraModifier";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bDebug;

	internal static byte __PropertyMask_bDebug;

	internal static int __PropertyOffset_bExclusive;

	internal static byte __PropertyMask_bExclusive;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_CameraOwner;

	internal static int __PropertyOffset_AlphaInTime;

	internal static int __PropertyOffset_AlphaOutTime;

	internal static int __PropertyOffset_Alpha;

	public unsafe bool bDebug
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDebug) & __PropertyMask_bDebug) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDebug) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDebug) & ~__PropertyMask_bDebug) | (value ? __PropertyMask_bDebug : 0));
		}
	}

	public unsafe bool bExclusive
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bExclusive) & __PropertyMask_bExclusive) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bExclusive) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bExclusive) & ~__PropertyMask_bExclusive) | (value ? __PropertyMask_bExclusive : 0));
		}
	}

	public unsafe byte Priority
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe APlayerCameraManager? CameraOwner
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<APlayerCameraManager>((void**)(NativePtr + __PropertyOffset_CameraOwner));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CameraOwner), value);
		}
	}

	public unsafe float AlphaInTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AlphaInTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AlphaInTime) = value;
		}
	}

	public unsafe float AlphaOutTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AlphaOutTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AlphaOutTime) = value;
		}
	}

	public unsafe float Alpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Alpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Alpha) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCameraModifier()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCameraModifier(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool IsDisabled()
	{
		return __IsDisabled_Internal(NativePtr);
	}

	public AActor? GetViewTarget()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetViewTarget_Internal(NativePtr));
	}

	public void EnableModifier()
	{
		__EnableModifier_Internal(NativePtr);
	}

	public void DisableModifier(bool bImmediate = false)
	{
		__DisableModifier_Internal(NativePtr, bImmediate);
	}

	public unsafe virtual void BlueprintModifyPostProcess(float DeltaTime, ref float PostProcessBlendWeight, ref FPostProcessSettings? PostProcessSettings)
	{
		fixed (float* ptr = &PostProcessBlendWeight)
		{
			void* ptr2 = ptr;
			__BlueprintModifyPostProcess_Internal(NativePtr, DeltaTime, ref PostProcessBlendWeight, (PostProcessSettings ?? new FPostProcessSettings()).NativePtr);
		}
	}

	public unsafe virtual void BlueprintModifyCamera(float DeltaTime, FVector ViewLocation, FRotator ViewRotation, float FOV, ref FVector NewViewLocation, ref FRotator NewViewRotation, ref float NewFOV)
	{
		fixed (FVector* ptr = &NewViewLocation)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &NewViewRotation)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &NewFOV)
				{
					void* ptr6 = ptr5;
					__BlueprintModifyCamera_Internal(NativePtr, DeltaTime, ViewLocation, ViewRotation, FOV, ref NewViewLocation, ref NewViewRotation, ref NewFOV);
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDisabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetViewTarget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableModifier_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DisableModifier_Internal(nint @this, bool bImmediate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BlueprintModifyPostProcess_Internal(nint @this, float DeltaTime, ref float PostProcessBlendWeight, nint PostProcessSettings);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BlueprintModifyCamera_Internal(nint @this, float DeltaTime, FVector ViewLocation, FRotator ViewRotation, float FOV, ref FVector NewViewLocation, ref FRotator NewViewRotation, ref float NewFOV);

	static UCameraModifier()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CameraModifier");
	}

	protected UCameraModifier(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
