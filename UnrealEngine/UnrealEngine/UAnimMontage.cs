#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimMontage")]
[UnrealStructLayout(776, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 776)]
public class UAnimMontage : UAnimCompositeBase, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetDefaultBlendOutTime_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.AnimMontage";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BlendIn;

	private FAlphaBlend? _BlendIn;

	internal static int __PropertyOffset_BlendInTime_DEPRECATED;

	internal static int __PropertyOffset_BlendOut;

	private FAlphaBlend? _BlendOut;

	internal static int __PropertyOffset_BlendOutTime_DEPRECATED;

	internal static int __PropertyOffset_BlendOutTriggerTime;

	internal static int __PropertyOffset_SyncGroup;

	internal static int __PropertyOffset_SyncSlotIndex;

	internal static int __PropertyOffset_CompositeSections;

	private TArray<FCompositeSection>? _CompositeSections;

	internal static int __PropertyOffset_SlotAnimTracks;

	private TArray<FSlotAnimationTrack>? _SlotAnimTracks;

	internal static int __PropertyOffset_bEnableRootMotionTranslation;

	internal static int __PropertyOffset_bEnableRootMotionRotation;

	internal static int __PropertyOffset_bEnableAutoBlendOut;

	internal static int __PropertyOffset_BranchingPointStateNotifyIndices;

	private TArray<int>? _BranchingPointStateNotifyIndices;

	internal static int __PropertyOffset_TimeStretchCurveName;

	private static nint __GetDefaultBlendOutTime_NativeFunctionPtr;

	public FAlphaBlend BlendIn
	{
		get
		{
			FastCheckIsValid();
			return _BlendIn ?? (_BlendIn = new FAlphaBlend(NativePtr + __PropertyOffset_BlendIn, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FAlphaBlend.StaticStruct(), NativePtr + __PropertyOffset_BlendIn, value.NativePtr);
		}
	}

	public unsafe float BlendInTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendInTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendInTime_DEPRECATED) = value;
		}
	}

	public FAlphaBlend BlendOut
	{
		get
		{
			FastCheckIsValid();
			return _BlendOut ?? (_BlendOut = new FAlphaBlend(NativePtr + __PropertyOffset_BlendOut, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FAlphaBlend.StaticStruct(), NativePtr + __PropertyOffset_BlendOut, value.NativePtr);
		}
	}

	public unsafe float BlendOutTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendOutTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendOutTime_DEPRECATED) = value;
		}
	}

	public unsafe float BlendOutTriggerTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendOutTriggerTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendOutTriggerTime) = value;
		}
	}

	public unsafe FName SyncGroup
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SyncGroup);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SyncGroup) = value;
		}
	}

	public unsafe int SyncSlotIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SyncSlotIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SyncSlotIndex) = value;
		}
	}

	public TArray<FCompositeSection> CompositeSections
	{
		get
		{
			FastCheckIsValid();
			return _CompositeSections ?? (_CompositeSections = new TArray<FCompositeSection>(NativePtr + __PropertyOffset_CompositeSections, this));
		}
		set
		{
			CompositeSections.CopyAssign(value);
		}
	}

	public TArray<FSlotAnimationTrack> SlotAnimTracks
	{
		get
		{
			FastCheckIsValid();
			return _SlotAnimTracks ?? (_SlotAnimTracks = new TArray<FSlotAnimationTrack>(NativePtr + __PropertyOffset_SlotAnimTracks, this));
		}
		set
		{
			SlotAnimTracks.CopyAssign(value);
		}
	}

	public unsafe bool bEnableRootMotionTranslation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableRootMotionTranslation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableRootMotionTranslation) = value;
		}
	}

	public unsafe bool bEnableRootMotionRotation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableRootMotionRotation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableRootMotionRotation) = value;
		}
	}

	public unsafe bool bEnableAutoBlendOut
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableAutoBlendOut);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableAutoBlendOut) = value;
		}
	}

	public TArray<int> BranchingPointStateNotifyIndices
	{
		get
		{
			FastCheckIsValid();
			return _BranchingPointStateNotifyIndices ?? (_BranchingPointStateNotifyIndices = new TArray<int>(NativePtr + __PropertyOffset_BranchingPointStateNotifyIndices, this));
		}
		set
		{
			BranchingPointStateNotifyIndices.CopyAssign(value);
		}
	}

	public unsafe FName TimeStretchCurveName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_TimeStretchCurveName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_TimeStretchCurveName) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAnimMontage()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAnimMontage(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe float GetDefaultBlendOutTime()
	{
		__GetDefaultBlendOutTime_FunctionParams* ptr = (__GetDefaultBlendOutTime_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDefaultBlendOutTime_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetDefaultBlendOutTime_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UAnimMontage()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AnimMontage");
	}

	protected UAnimMontage(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
