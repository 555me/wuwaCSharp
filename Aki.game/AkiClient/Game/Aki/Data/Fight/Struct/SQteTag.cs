using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SQteTag.SQteTag")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQteTag : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SQteTag.SQteTag";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_QteTag;

	internal static int __PropertyOffset_NoTag;

	internal static int __PropertyOffset_QteTrigger;

	internal static int __PropertyOffset_ExitSkillTrigger;

	internal static int __PropertyOffset_Energy;

	internal static int __PropertyOffset_QteBuffs;

	private TArray<long>? _QteBuffs;

	internal static int __PropertyOffset_ConsumeBuffs;

	private TArray<long>? _ConsumeBuffs;

	internal static int __PropertyOffset_ChangeRoleOnQte;

	internal static int __PropertyOffset_ChangeRole;

	internal static int __PropertyOffset_Priority;

	public unsafe FGameplayTag QteTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_QteTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_QteTag), value);
		}
	}

	public unsafe FGameplayTag NoTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoTag), value);
		}
	}

	public unsafe FGameplayTag QteTrigger
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_QteTrigger));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_QteTrigger), value);
		}
	}

	public unsafe FGameplayTag ExitSkillTrigger
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitSkillTrigger));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitSkillTrigger), value);
		}
	}

	public unsafe int Energy
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Energy);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Energy) = value;
		}
	}

	public TArray<long> QteBuffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _QteBuffs ?? (_QteBuffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_QteBuffs, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(QteBuffs, value);
		}
	}

	public TArray<long> ConsumeBuffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ConsumeBuffs ?? (_ConsumeBuffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_ConsumeBuffs, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(ConsumeBuffs, value);
		}
	}

	public unsafe bool ChangeRoleOnQte
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeRoleOnQte);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeRoleOnQte) = value;
		}
	}

	public unsafe bool ChangeRole
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeRole);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeRole) = value;
		}
	}

	public unsafe byte Priority
	{
		get
		{
			return *(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SQteTag.SQteTag", ref _ScriptStructPtr));
	}

	public SQteTag()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQteTag(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQteTag(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQteTag(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQteTag(Pointer, MemoryOwner);
	}
}
