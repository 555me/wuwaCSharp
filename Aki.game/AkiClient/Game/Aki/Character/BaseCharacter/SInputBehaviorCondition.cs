using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SInputBehaviorCondition.SInputBehaviorCondition")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SInputBehaviorCondition : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SInputBehaviorCondition.SInputBehaviorCondition";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ConditionType;

	internal static int __PropertyOffset_InputType;

	internal static int __PropertyOffset_MinReleaseTime;

	internal static int __PropertyOffset_MaxReleaseTime;

	internal static int __PropertyOffset_bRequirePressInNotify;

	internal static int __PropertyOffset_HoldDuration;

	internal static int __PropertyOffset_TagsToCheck;

	private FGameplayTagContainer? _TagsToCheck;

	internal static int __PropertyOffset_bAnyTag;

	internal static int __PropertyOffset_ComparisonLogic;

	internal static int __PropertyOffset_ComparisonValue;

	internal static int __PropertyOffset_AttributeId1;

	internal static int __PropertyOffset_AttributeId2;

	internal static int __PropertyOffset_AttributeRate;

	internal static int __PropertyOffset_bReverse;

	public unsafe TEnumAsByte<EInputBehaviorConditionType> ConditionType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EInputBehaviorConditionType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionType), value);
		}
	}

	public unsafe TEnumAsByte<EInputBehaviorInputAction> InputType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EInputBehaviorInputAction>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputType), value);
		}
	}

	public unsafe float MinReleaseTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinReleaseTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinReleaseTime) = value;
		}
	}

	public unsafe float MaxReleaseTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxReleaseTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxReleaseTime) = value;
		}
	}

	public unsafe bool bRequirePressInNotify
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bRequirePressInNotify);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bRequirePressInNotify) = value;
		}
	}

	public unsafe float HoldDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HoldDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HoldDuration) = value;
		}
	}

	public FGameplayTagContainer TagsToCheck
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _TagsToCheck;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_TagsToCheck, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_TagsToCheck = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TagsToCheck, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool bAnyTag
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bAnyTag);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bAnyTag) = value;
		}
	}

	public unsafe TEnumAsByte<ESkillBehaviorComparisonLogic> ComparisonLogic
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillBehaviorComparisonLogic>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ComparisonLogic));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ComparisonLogic), value);
		}
	}

	public unsafe float ComparisonValue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ComparisonValue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ComparisonValue) = value;
		}
	}

	public unsafe int AttributeId1
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttributeId1);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttributeId1) = value;
		}
	}

	public unsafe int AttributeId2
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttributeId2);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttributeId2) = value;
		}
	}

	public unsafe int AttributeRate
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttributeRate);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttributeRate) = value;
		}
	}

	public unsafe bool bReverse
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bReverse);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bReverse) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SInputBehaviorCondition.SInputBehaviorCondition", ref _ScriptStructPtr));
	}

	public SInputBehaviorCondition()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SInputBehaviorCondition(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SInputBehaviorCondition(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SInputBehaviorCondition(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SInputBehaviorCondition(Pointer, MemoryOwner);
	}
}
