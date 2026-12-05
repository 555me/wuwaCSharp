#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimSequence")]
[UnrealStructLayout(1104, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1104)]
public class UAnimSequence : UAnimSequenceBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.AnimSequence";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NumFrames;

	internal static int __PropertyOffset_RefPoseSeq;

	internal static int __PropertyOffset_RefFrameIndex;

	internal static int __PropertyOffset_RetargetSource;

	internal static int __PropertyOffset_bHasNonUniformScale;

	internal static int __PropertyOffset_bApplyRootOffset;

	internal static int __PropertyOffset_RootOffset;

	internal static int __PropertyOffset_bEnableRootMotion;

	internal static int __PropertyOffset_bForceRootLock;

	internal static int __PropertyOffset_bUseNormalizedRootMotionScale;

	internal static int __PropertyOffset_bRootMotionSettingsCopiedFromMontage;

	internal static int __PropertyOffset_bForceFlyMotion;

	internal static int __PropertyOffset_ForceFlyMotionTimeArray;

	private TArray<float>? _ForceFlyMotionTimeArray;

	internal static int __PropertyOffset_RootMotionMask;

	public unsafe int NumFrames
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumFrames);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumFrames) = value;
		}
	}

	public unsafe UAnimSequence? RefPoseSeq
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequence>((void**)(NativePtr + __PropertyOffset_RefPoseSeq));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RefPoseSeq), value);
		}
	}

	public unsafe int RefFrameIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_RefFrameIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_RefFrameIndex) = value;
		}
	}

	public unsafe FName RetargetSource
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_RetargetSource);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_RetargetSource) = value;
		}
	}

	public unsafe bool bHasNonUniformScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHasNonUniformScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHasNonUniformScale) = value;
		}
	}

	public unsafe bool bApplyRootOffset
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bApplyRootOffset);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bApplyRootOffset) = value;
		}
	}

	public unsafe FTransform RootOffset
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_RootOffset);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_RootOffset) = value;
		}
	}

	public unsafe bool bEnableRootMotion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableRootMotion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableRootMotion) = value;
		}
	}

	public unsafe bool bForceRootLock
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceRootLock);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceRootLock) = value;
		}
	}

	public unsafe bool bUseNormalizedRootMotionScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseNormalizedRootMotionScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseNormalizedRootMotionScale) = value;
		}
	}

	public unsafe bool bRootMotionSettingsCopiedFromMontage
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRootMotionSettingsCopiedFromMontage);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRootMotionSettingsCopiedFromMontage) = value;
		}
	}

	public unsafe bool bForceFlyMotion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceFlyMotion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceFlyMotion) = value;
		}
	}

	public TArray<float> ForceFlyMotionTimeArray
	{
		get
		{
			FastCheckIsValid();
			return _ForceFlyMotionTimeArray ?? (_ForceFlyMotionTimeArray = new TArray<float>(NativePtr + __PropertyOffset_ForceFlyMotionTimeArray, this));
		}
		set
		{
			ForceFlyMotionTimeArray.CopyAssign(value);
		}
	}

	public unsafe byte RootMotionMask
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_RootMotionMask);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_RootMotionMask) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAnimSequence()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAnimSequence(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetUseNormalizedRootMotionScale(bool bInbUseNormalizedRootMotionScale)
	{
		__SetUseNormalizedRootMotionScale_Internal(NativePtr, bInbUseNormalizedRootMotionScale);
	}

	public void SetKuroRootMotionSettings(bool ForceFlyMotion)
	{
		__SetKuroRootMotionSettings_Internal(NativePtr, ForceFlyMotion);
	}

	public void SetForceRootLock(bool bInForceRootLock)
	{
		__SetForceRootLock_Internal(NativePtr, bInForceRootLock);
	}

	public void SetEnableRootMotion(bool bInEnableRootMotion)
	{
		__SetEnableRootMotion_Internal(NativePtr, bInEnableRootMotion);
	}

	public unsafe void GetKuroRootMotionSettings(ref bool ForceFlyMotion)
	{
		fixed (bool* ptr = &ForceFlyMotion)
		{
			void* ptr2 = ptr;
			__GetKuroRootMotionSettings_Internal(NativePtr, ref ForceFlyMotion);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseNormalizedRootMotionScale_Internal(nint @this, bool bInbUseNormalizedRootMotionScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroRootMotionSettings_Internal(nint @this, bool ForceFlyMotion);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceRootLock_Internal(nint @this, bool bInForceRootLock);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableRootMotion_Internal(nint @this, bool bInEnableRootMotion);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetKuroRootMotionSettings_Internal(nint @this, ref bool ForceFlyMotion);

	static UAnimSequence()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AnimSequence");
	}

	protected UAnimSequence(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
