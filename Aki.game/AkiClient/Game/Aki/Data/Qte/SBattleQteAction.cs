using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Qte;

[UnrealObjectPath("/Game/Aki/Data/Qte/SBattleQteAction.SBattleQteAction")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SBattleQteAction : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SBattleQteAction.SBattleQteAction";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Target;

	internal static int __PropertyOffset_TagConditions;

	private TArray<FGameplayTag>? _TagConditions;

	internal static int __PropertyOffset_AddTags;

	private TArray<FGameplayTag>? _AddTags;

	internal static int __PropertyOffset_RemoveTags;

	private TArray<FGameplayTag>? _RemoveTags;

	internal static int __PropertyOffset_AddBuffs;

	private TArray<long>? _AddBuffs;

	internal static int __PropertyOffset_RemoveBuffs;

	private TArray<long>? _RemoveBuffs;

	internal static int __PropertyOffset_AddBullets;

	private TArray<long>? _AddBullets;

	internal static int __PropertyOffset_UseSkillId;

	internal static int __PropertyOffset_ChangeMainSkillPriority;

	internal static int __PropertyOffset_CustomAction;

	internal static int __PropertyOffset_CustomActionParam;

	public unsafe int Target
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target) = value;
		}
	}

	public TArray<FGameplayTag> TagConditions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TagConditions ?? (_TagConditions = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_TagConditions, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(TagConditions, value);
		}
	}

	public TArray<FGameplayTag> AddTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddTags ?? (_AddTags = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_AddTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(AddTags, value);
		}
	}

	public TArray<FGameplayTag> RemoveTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RemoveTags ?? (_RemoveTags = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_RemoveTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(RemoveTags, value);
		}
	}

	public TArray<long> AddBuffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddBuffs ?? (_AddBuffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_AddBuffs, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(AddBuffs, value);
		}
	}

	public TArray<long> RemoveBuffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RemoveBuffs ?? (_RemoveBuffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_RemoveBuffs, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(RemoveBuffs, value);
		}
	}

	public TArray<long> AddBullets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddBullets ?? (_AddBullets = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_AddBullets, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(AddBullets, value);
		}
	}

	public unsafe int UseSkillId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseSkillId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseSkillId) = value;
		}
	}

	public unsafe int ChangeMainSkillPriority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeMainSkillPriority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeMainSkillPriority) = value;
		}
	}

	public unsafe TEnumAsByte<EBattleQteCustomAction> CustomAction
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBattleQteCustomAction>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomAction));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomAction), value);
		}
	}

	public unsafe string CustomActionParam
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomActionParam));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomActionParam), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SBattleQteAction.SBattleQteAction", ref _ScriptStructPtr));
	}

	public SBattleQteAction()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SBattleQteAction(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SBattleQteAction(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SBattleQteAction(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SBattleQteAction(Pointer, MemoryOwner);
	}
}
