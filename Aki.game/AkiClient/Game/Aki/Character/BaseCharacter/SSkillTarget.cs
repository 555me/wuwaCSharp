using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SSkillTarget.SSkillTarget")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSkillTarget : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SSkillTarget.SSkillTarget";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LockOnConfigId;

	internal static int __PropertyOffset_SkillTargetPriority;

	internal static int __PropertyOffset_ShowTarget;

	internal static int __PropertyOffset_HateOrLockOnChanged;

	internal static int __PropertyOffset_TargetDied;

	internal static int __PropertyOffset_GlobalTarget;

	internal static int __PropertyOffset_BlackboardKey;

	internal static int __PropertyOffset_SkillTargetRemainTime;

	public unsafe int LockOnConfigId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockOnConfigId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockOnConfigId) = value;
		}
	}

	public unsafe TEnumAsByte<ESkillTargetPriority> SkillTargetPriority
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillTargetPriority>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillTargetPriority));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillTargetPriority), value);
		}
	}

	public unsafe bool ShowTarget
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowTarget);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowTarget) = value;
		}
	}

	public unsafe bool HateOrLockOnChanged
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HateOrLockOnChanged);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HateOrLockOnChanged) = value;
		}
	}

	public unsafe bool TargetDied
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetDied);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetDied) = value;
		}
	}

	public unsafe bool GlobalTarget
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalTarget);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalTarget) = value;
		}
	}

	public unsafe string BlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKey), value);
		}
	}

	public unsafe float SkillTargetRemainTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillTargetRemainTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillTargetRemainTime) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SSkillTarget.SSkillTarget", ref _ScriptStructPtr));
	}

	public SSkillTarget()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSkillTarget(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSkillTarget(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillTarget(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillTarget(Pointer, MemoryOwner);
	}
}
