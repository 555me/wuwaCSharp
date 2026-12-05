using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.DangoBrawl.Structure;

[UnrealObjectPath("/Game/Aki/Data/DangoBrawl/Structure/SDangoBrawlSkillEffectInfo.SDangoBrawlSkillEffectInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SDangoBrawlSkillEffectInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/DangoBrawl/Structure/SDangoBrawlSkillEffectInfo.SDangoBrawlSkillEffectInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Id;

	internal static int __PropertyOffset_WeaponAssetPath;

	internal static int __PropertyOffset_WeaponTargetSelf;

	internal static int __PropertyOffset_WeaponOffset;

	internal static int __PropertyOffset_SkillAssetPath;

	internal static int __PropertyOffset_SkillTargetSelf;

	internal static int __PropertyOffset_SkillOffset;

	internal static int __PropertyOffset_SkillMoveTime;

	internal static int __PropertyOffset_SkillCurve;

	internal static int __PropertyOffset_HitAssetPath;

	internal static int __PropertyOffset_HitTargetSelf;

	internal static int __PropertyOffset_HitOffset;

	internal static int __PropertyOffset_OffsetGroupName;

	internal static int __PropertyOffset_RandomDistance;

	internal static int __PropertyOffset_OffsetMax;

	internal static int __PropertyOffset_OffsetMin;

	internal static int __PropertyOffset_PlayTimeDelay;

	internal static int __PropertyOffset_DamageHitDelay;

	private TArray<float>? _DamageHitDelay;

	internal static int __PropertyOffset_PlayRate;

	internal static int __PropertyOffset_MontageLoopTime;

	internal static int __PropertyOffset_TowardOpposite;

	public unsafe int Id
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Id);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Id) = value;
		}
	}

	public TSoftObjectPtr<UPrimaryDataAsset> WeaponAssetPath
	{
		get
		{
			return new TSoftObjectPtr<UPrimaryDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponAssetPath, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponAssetPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool WeaponTargetSelf
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponTargetSelf);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponTargetSelf) = value;
		}
	}

	public unsafe FVector WeaponOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponOffset), value);
		}
	}

	public TSoftObjectPtr<UPrimaryDataAsset> SkillAssetPath
	{
		get
		{
			return new TSoftObjectPtr<UPrimaryDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillAssetPath, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SkillAssetPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool SkillTargetSelf
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillTargetSelf);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillTargetSelf) = value;
		}
	}

	public unsafe FVector SkillOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillOffset), value);
		}
	}

	public unsafe float SkillMoveTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillMoveTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillMoveTime) = value;
		}
	}

	public unsafe UCurveFloat? SkillCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillCurve), (IUnrealUObject)(object)value);
		}
	}

	public TSoftObjectPtr<UPrimaryDataAsset> HitAssetPath
	{
		get
		{
			return new TSoftObjectPtr<UPrimaryDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_HitAssetPath, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_HitAssetPath, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool HitTargetSelf
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitTargetSelf);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitTargetSelf) = value;
		}
	}

	public unsafe FVector HitOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitOffset), value);
		}
	}

	public unsafe string OffsetGroupName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetGroupName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetGroupName), value);
		}
	}

	public unsafe float RandomDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDistance) = value;
		}
	}

	public unsafe FVector OffsetMax
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetMax));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetMax), value);
		}
	}

	public unsafe FVector OffsetMin
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetMin));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetMin), value);
		}
	}

	public unsafe float PlayTimeDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayTimeDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayTimeDelay) = value;
		}
	}

	public TArray<float> DamageHitDelay
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DamageHitDelay ?? (_DamageHitDelay = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_DamageHitDelay, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(DamageHitDelay, value);
		}
	}

	public unsafe float PlayRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayRate) = value;
		}
	}

	public unsafe float MontageLoopTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageLoopTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageLoopTime) = value;
		}
	}

	public unsafe bool TowardOpposite
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TowardOpposite);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TowardOpposite) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/DangoBrawl/Structure/SDangoBrawlSkillEffectInfo.SDangoBrawlSkillEffectInfo", ref _ScriptStructPtr));
	}

	public SDangoBrawlSkillEffectInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SDangoBrawlSkillEffectInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SDangoBrawlSkillEffectInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SDangoBrawlSkillEffectInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SDangoBrawlSkillEffectInfo(Pointer, MemoryOwner);
	}
}
