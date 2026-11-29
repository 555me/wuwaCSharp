using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SSkillCooldownInfo.SSkillCooldownInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSkillCooldownInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SSkillCooldownInfo.SSkillCooldownInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CdTime;

	internal static int __PropertyOffset_CdDelay;

	internal static int __PropertyOffset_IsShareAllCdSkill;

	internal static int __PropertyOffset_MaxCount;

	internal static int __PropertyOffset_ShareGroupId;

	internal static int __PropertyOffset_SectionCount;

	internal static int __PropertyOffset_SectionRemaining;

	internal static int __PropertyOffset_NextSkillId;

	internal static int __PropertyOffset_StartTime;

	internal static int __PropertyOffset_StopTime;

	internal static int __PropertyOffset_IsReset;

	internal static int __PropertyOffset_IsResetOnChangeRole;

	internal static int __PropertyOffset_CdTags;

	private TArray<FGameplayTag>? _CdTags;

	public unsafe float CdTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CdTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CdTime) = value;
		}
	}

	public unsafe float CdDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CdDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CdDelay) = value;
		}
	}

	public unsafe bool IsShareAllCdSkill
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShareAllCdSkill);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShareAllCdSkill) = value;
		}
	}

	public unsafe int MaxCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxCount) = value;
		}
	}

	public unsafe int ShareGroupId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShareGroupId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShareGroupId) = value;
		}
	}

	public unsafe int SectionCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SectionCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SectionCount) = value;
		}
	}

	public unsafe int SectionRemaining
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SectionRemaining);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SectionRemaining) = value;
		}
	}

	public unsafe long NextSkillId
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_NextSkillId);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_NextSkillId) = value;
		}
	}

	public unsafe float StartTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTime) = value;
		}
	}

	public unsafe float StopTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopTime) = value;
		}
	}

	public unsafe bool IsReset
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsReset);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsReset) = value;
		}
	}

	public unsafe bool IsResetOnChangeRole
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetOnChangeRole);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetOnChangeRole) = value;
		}
	}

	public TArray<FGameplayTag> CdTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CdTags ?? (_CdTags = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_CdTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(CdTags, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SSkillCooldownInfo.SSkillCooldownInfo", ref _ScriptStructPtr));
	}

	public SSkillCooldownInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSkillCooldownInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSkillCooldownInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillCooldownInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillCooldownInfo(Pointer, MemoryOwner);
	}
}
