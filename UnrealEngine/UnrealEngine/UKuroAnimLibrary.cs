using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroAnimLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAnimLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroAnimLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnimLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnimLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static string GetGameplayAbpPath(UObject? BaseAbp, string GameplayTypeName)
	{
		FString GameplayTypeName2 = FString.AllocTemp(GameplayTypeName);
		string result = FString.ToStringAndDeleteNativePtr(__GetGameplayAbpPath_Internal(BaseAbp?.NativePtr ?? IntPtr.Zero, in GameplayTypeName2));
		FString.NativeDestruct(&GameplayTypeName2);
		return result;
	}

	public unsafe static FTransform GetDefaultBoneLocalPoseByName(USkeletalMeshComponent? SkelMeshComp, in FName BoneName)
	{
		fixed (FName* ptr = &BoneName)
		{
			void* ptr2 = ptr;
			return __GetDefaultBoneLocalPoseByName_Internal(SkelMeshComp?.NativePtr ?? IntPtr.Zero, in BoneName);
		}
	}

	public unsafe static FTransform GetDefaultBoneComponentPoseByName(USkeletalMeshComponent? SkelMeshComp, in FName BoneName)
	{
		fixed (FName* ptr = &BoneName)
		{
			void* ptr2 = ptr;
			return __GetDefaultBoneComponentPoseByName_Internal(SkelMeshComp?.NativePtr ?? IntPtr.Zero, in BoneName);
		}
	}

	public unsafe static int GetAnimationCurveId(UAnimSequence? Animation, in FName CurveName)
	{
		fixed (FName* ptr = &CurveName)
		{
			void* ptr2 = ptr;
			return __GetAnimationCurveId_Internal(Animation?.NativePtr ?? IntPtr.Zero, in CurveName);
		}
	}

	public static float EvaluateAnimationCurve(UAnimSequence? Animation, int CurveId, float Time)
	{
		return __EvaluateAnimationCurve_Internal(Animation?.NativePtr ?? IntPtr.Zero, CurveId, Time);
	}

	public static void EndAnimNotifyStates(UAnimInstance? AnimInstance)
	{
		__EndAnimNotifyStates_Internal(AnimInstance?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetGameplayAbpPath_Internal(nint BaseAbp, in FString GameplayTypeName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetDefaultBoneLocalPoseByName_Internal(nint SkelMeshComp, in FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetDefaultBoneComponentPoseByName_Internal(nint SkelMeshComp, in FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAnimationCurveId_Internal(nint Animation, in FName CurveName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __EvaluateAnimationCurve_Internal(nint Animation, int CurveId, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndAnimNotifyStates_Internal(nint AnimInstance);

	static UKuroAnimLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroAnimLibrary");
	}

	protected UKuroAnimLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
