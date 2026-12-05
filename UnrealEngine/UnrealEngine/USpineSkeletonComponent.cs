#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SpinePlugin.SpineSkeletonComponent")]
[UnrealStructLayout(368, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 368)]
public class USpineSkeletonComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SpinePlugin.SpineSkeletonComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Atlas;

	internal static int __PropertyOffset_SkeletonData;

	internal static int __PropertyOffset_BeforeUpdateWorldTransform;

	private FSpineBeforeUpdateWorldTransformDelegate? _BeforeUpdateWorldTransform;

	internal static int __PropertyOffset_AfterUpdateWorldTransform;

	private FSpineAfterUpdateWorldTransformDelegate? _AfterUpdateWorldTransform;

	public unsafe USpineAtlasAsset? Atlas
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USpineAtlasAsset>((void**)(NativePtr + __PropertyOffset_Atlas));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Atlas), value);
		}
	}

	public unsafe USpineSkeletonDataAsset? SkeletonData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USpineSkeletonDataAsset>((void**)(NativePtr + __PropertyOffset_SkeletonData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkeletonData), value);
		}
	}

	public FSpineBeforeUpdateWorldTransformDelegate BeforeUpdateWorldTransform
	{
		get
		{
			FastCheckIsValid();
			return _BeforeUpdateWorldTransform ?? (_BeforeUpdateWorldTransform = new FSpineBeforeUpdateWorldTransformDelegate(NativePtr + __PropertyOffset_BeforeUpdateWorldTransform, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_BeforeUpdateWorldTransform, value?.NativePtr ?? 0);
		}
	}

	public FSpineAfterUpdateWorldTransformDelegate AfterUpdateWorldTransform
	{
		get
		{
			FastCheckIsValid();
			return _AfterUpdateWorldTransform ?? (_AfterUpdateWorldTransform = new FSpineAfterUpdateWorldTransformDelegate(NativePtr + __PropertyOffset_AfterUpdateWorldTransform, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AfterUpdateWorldTransform, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USpineSkeletonComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USpineSkeletonComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateWorldTransform()
	{
		__UpdateWorldTransform_Internal(NativePtr);
	}

	public void SetToSetupPose()
	{
		__SetToSetupPose_Internal(NativePtr);
	}

	public void SetSlotsToSetupPose()
	{
		__SetSlotsToSetupPose_Internal(NativePtr);
	}

	public unsafe void SetSlotColor(string SlotName, FColor color)
	{
		FString SlotName2 = FString.AllocTemp(SlotName);
		__SetSlotColor_Internal(NativePtr, in SlotName2, color);
		FString.NativeDestruct(&SlotName2);
	}

	public bool SetSkins(ref TArray<string>? SkinNames)
	{
		return __SetSkins_Internal(NativePtr, (SkinNames ?? new TArray<string>()).NativePtr);
	}

	public unsafe bool SetSkin(string SkinName)
	{
		FString SkinName2 = FString.AllocTemp(SkinName);
		bool result = __SetSkin_Internal(NativePtr, in SkinName2);
		FString.NativeDestruct(&SkinName2);
		return result;
	}

	public void SetScaleY(float scaleY)
	{
		__SetScaleY_Internal(NativePtr, scaleY);
	}

	public void SetScaleX(float scaleX)
	{
		__SetScaleX_Internal(NativePtr, scaleX);
	}

	public unsafe void SetBoneWorldPosition(string BoneName, in FVector position)
	{
		FString BoneName2 = FString.AllocTemp(BoneName);
		__SetBoneWorldPosition_Internal(NativePtr, in BoneName2, in position);
		FString.NativeDestruct(&BoneName2);
	}

	public void SetBonesToSetupPose()
	{
		__SetBonesToSetupPose_Internal(NativePtr);
	}

	public unsafe bool SetAttachment(string slotName, string attachmentName)
	{
		FString slotName2 = FString.AllocTemp(slotName);
		FString attachmentName2 = FString.AllocTemp(attachmentName);
		bool result = __SetAttachment_Internal(NativePtr, in slotName2, in attachmentName2);
		FString.NativeDestruct(&slotName2);
		FString.NativeDestruct(&attachmentName2);
		return result;
	}

	public unsafe bool HasSlot(string SlotName)
	{
		FString SlotName2 = FString.AllocTemp(SlotName);
		bool result = __HasSlot_Internal(NativePtr, in SlotName2);
		FString.NativeDestruct(&SlotName2);
		return result;
	}

	public unsafe bool HasSkin(string SkinName)
	{
		FString SkinName2 = FString.AllocTemp(SkinName);
		bool result = __HasSkin_Internal(NativePtr, in SkinName2);
		FString.NativeDestruct(&SkinName2);
		return result;
	}

	public unsafe bool HasBone(string BoneName)
	{
		FString BoneName2 = FString.AllocTemp(BoneName);
		bool result = __HasBone_Internal(NativePtr, in BoneName2);
		FString.NativeDestruct(&BoneName2);
		return result;
	}

	public unsafe bool HasAnimation(string AnimationName)
	{
		FString AnimationName2 = FString.AllocTemp(AnimationName);
		bool result = __HasAnimation_Internal(NativePtr, in AnimationName2);
		FString.NativeDestruct(&AnimationName2);
		return result;
	}

	public void GetSlots(ref TArray<string>? Slots)
	{
		__GetSlots_Internal(NativePtr, (Slots ?? new TArray<string>()).NativePtr);
	}

	public void GetSkins(ref TArray<string>? Skins)
	{
		__GetSkins_Internal(NativePtr, (Skins ?? new TArray<string>()).NativePtr);
	}

	public float GetScaleY()
	{
		return __GetScaleY_Internal(NativePtr);
	}

	public float GetScaleX()
	{
		return __GetScaleX_Internal(NativePtr);
	}

	public unsafe FTransform GetBoneWorldTransform(string BoneName)
	{
		FString BoneName2 = FString.AllocTemp(BoneName);
		FTransform result = __GetBoneWorldTransform_Internal(NativePtr, in BoneName2);
		FString.NativeDestruct(&BoneName2);
		return result;
	}

	public void GetBones(ref TArray<string>? Bones)
	{
		__GetBones_Internal(NativePtr, (Bones ?? new TArray<string>()).NativePtr);
	}

	public void GetAnimations(ref TArray<string>? Animations)
	{
		__GetAnimations_Internal(NativePtr, (Animations ?? new TArray<string>()).NativePtr);
	}

	public unsafe float GetAnimationDuration(string AnimationName)
	{
		FString AnimationName2 = FString.AllocTemp(AnimationName);
		float result = __GetAnimationDuration_Internal(NativePtr, in AnimationName2);
		FString.NativeDestruct(&AnimationName2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateWorldTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToSetupPose_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSlotsToSetupPose_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSlotColor_Internal(nint @this, in FString SlotName, FColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetSkins_Internal(nint @this, nint SkinNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetSkin_Internal(nint @this, in FString SkinName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScaleY_Internal(nint @this, float scaleY);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScaleX_Internal(nint @this, float scaleX);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoneWorldPosition_Internal(nint @this, in FString BoneName, in FVector position);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBonesToSetupPose_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetAttachment_Internal(nint @this, in FString slotName, in FString attachmentName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasSlot_Internal(nint @this, in FString SlotName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasSkin_Internal(nint @this, in FString SkinName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasBone_Internal(nint @this, in FString BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasAnimation_Internal(nint @this, in FString AnimationName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSlots_Internal(nint @this, nint Slots);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSkins_Internal(nint @this, nint Skins);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetScaleY_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetScaleX_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetBoneWorldTransform_Internal(nint @this, in FString BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetBones_Internal(nint @this, nint Bones);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAnimations_Internal(nint @this, nint Animations);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnimationDuration_Internal(nint @this, in FString AnimationName);

	static USpineSkeletonComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SpinePlugin.SpineSkeletonComponent");
	}

	protected USpineSkeletonComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
