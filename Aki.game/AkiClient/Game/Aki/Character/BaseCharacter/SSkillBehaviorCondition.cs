using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SSkillBehaviorCondition.SSkillBehaviorCondition")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSkillBehaviorCondition : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SSkillBehaviorCondition.SSkillBehaviorCondition";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ConditionType;

	internal static int __PropertyOffset_IgnoreZ;

	internal static int __PropertyOffset_Sign;

	internal static int __PropertyOffset_ComparisonLogic;

	internal static int __PropertyOffset_Value;

	internal static int __PropertyOffset_RangeL;

	internal static int __PropertyOffset_RangeR;

	internal static int __PropertyOffset_AttributeId1;

	internal static int __PropertyOffset_AttributeId2;

	internal static int __PropertyOffset_AttributeRate;

	internal static int __PropertyOffset_TagToCheck;

	private FGameplayTagContainer? _TagToCheck;

	internal static int __PropertyOffset_AnyTag;

	internal static int __PropertyOffset_Reverse;

	public unsafe TEnumAsByte<ESkillBehaviorConditionType> ConditionType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillBehaviorConditionType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionType), value);
		}
	}

	public unsafe bool IgnoreZ
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreZ);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreZ) = value;
		}
	}

	public unsafe bool Sign
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sign);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sign) = value;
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

	public unsafe float Value
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Value);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Value) = value;
		}
	}

	public unsafe float RangeL
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeL);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeL) = value;
		}
	}

	public unsafe float RangeR
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeR);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeR) = value;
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

	public FGameplayTagContainer TagToCheck
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _TagToCheck;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_TagToCheck, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_TagToCheck = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TagToCheck, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool AnyTag
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnyTag);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnyTag) = value;
		}
	}

	public unsafe bool Reverse
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Reverse);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Reverse) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SSkillBehaviorCondition.SSkillBehaviorCondition", ref _ScriptStructPtr));
	}

	public SSkillBehaviorCondition()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSkillBehaviorCondition(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSkillBehaviorCondition(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillBehaviorCondition(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillBehaviorCondition(Pointer, MemoryOwner);
	}
}
