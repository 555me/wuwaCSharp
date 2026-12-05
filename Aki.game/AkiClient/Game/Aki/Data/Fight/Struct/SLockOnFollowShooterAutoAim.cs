using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SLockOnFollowShooterAutoAim.SLockOnFollowShooterAutoAim")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SLockOnFollowShooterAutoAim : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SLockOnFollowShooterAutoAim.SLockOnFollowShooterAutoAim";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ShouldAimAtLockOnTargetName;

	internal static int __PropertyOffset_RotationInterpSpeed;

	internal static int __PropertyOffset_AutoShootAngle;

	internal static int __PropertyOffset_AutoShootGapTime;

	internal static int __PropertyOffset_RotateOffset;

	internal static int __PropertyOffset_MapAttachToFollowingWhileHasTag;

	private TMap<FGameplayTag, SLockOnFollowShooterAttachmentRule>? _MapAttachToFollowingWhileHasTag;

	internal static int __PropertyOffset_StopUpdateRotationWhileHasTags;

	private FGameplayTagContainer? _StopUpdateRotationWhileHasTags;

	internal static int __PropertyOffset_AutoShootSkillId;

	internal static int __PropertyOffset_HideWhileHasTags;

	private FGameplayTagContainer? _HideWhileHasTags;

	public unsafe FName ShouldAimAtLockOnTargetName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShouldAimAtLockOnTargetName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShouldAimAtLockOnTargetName), value);
		}
	}

	public unsafe float RotationInterpSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationInterpSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationInterpSpeed) = value;
		}
	}

	public unsafe float AutoShootAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoShootAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoShootAngle) = value;
		}
	}

	public unsafe float AutoShootGapTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoShootGapTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoShootGapTime) = value;
		}
	}

	public unsafe FRotator RotateOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateOffset), value);
		}
	}

	public TMap<FGameplayTag, SLockOnFollowShooterAttachmentRule> MapAttachToFollowingWhileHasTag
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MapAttachToFollowingWhileHasTag ?? (_MapAttachToFollowingWhileHasTag = new TMap<FGameplayTag, SLockOnFollowShooterAttachmentRule>(((UnrealObject)this).NativePtr + __PropertyOffset_MapAttachToFollowingWhileHasTag, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, SLockOnFollowShooterAttachmentRule>(MapAttachToFollowingWhileHasTag, value);
		}
	}

	public FGameplayTagContainer StopUpdateRotationWhileHasTags
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _StopUpdateRotationWhileHasTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_StopUpdateRotationWhileHasTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_StopUpdateRotationWhileHasTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_StopUpdateRotationWhileHasTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe int AutoShootSkillId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoShootSkillId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoShootSkillId) = value;
		}
	}

	public FGameplayTagContainer HideWhileHasTags
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _HideWhileHasTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_HideWhileHasTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_HideWhileHasTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_HideWhileHasTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SLockOnFollowShooterAutoAim.SLockOnFollowShooterAutoAim", ref _ScriptStructPtr));
	}

	public SLockOnFollowShooterAutoAim()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SLockOnFollowShooterAutoAim(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SLockOnFollowShooterAutoAim(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SLockOnFollowShooterAutoAim(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SLockOnFollowShooterAutoAim(Pointer, MemoryOwner);
	}
}
