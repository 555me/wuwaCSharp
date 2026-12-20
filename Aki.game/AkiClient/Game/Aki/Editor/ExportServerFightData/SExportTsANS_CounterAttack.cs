using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportTsANS_CounterAttack.SExportTsANS_CounterAttack")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportTsANS_CounterAttack : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportTsANS_CounterAttack.SExportTsANS_CounterAttack";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ReduceToughRate;

	internal static int __PropertyOffset_BuffIdAttackerApply;

	internal static int __PropertyOffset_BuffIdVictimApply;

	internal static int __PropertyOffset_BuffIdVictimHeld;

	internal static int __PropertyOffset_TagEnd;

	internal static int __PropertyOffset_BulletId;

	public unsafe float ReduceToughRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReduceToughRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReduceToughRate) = value;
		}
	}

	public unsafe long BuffIdAttackerApply
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdAttackerApply);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdAttackerApply) = value;
		}
	}

	public unsafe long BuffIdVictimApply
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdVictimApply);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdVictimApply) = value;
		}
	}

	public unsafe long BuffIdVictimHeld
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdVictimHeld);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIdVictimHeld) = value;
		}
	}

	public unsafe string TagEnd
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TagEnd));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TagEnd), value);
		}
	}

	public unsafe long BulletId
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletId);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletId) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportTsANS_CounterAttack.SExportTsANS_CounterAttack", ref _ScriptStructPtr));
	}

	public SExportTsANS_CounterAttack()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportTsANS_CounterAttack(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportTsANS_CounterAttack(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportTsANS_CounterAttack(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportTsANS_CounterAttack(Pointer, MemoryOwner);
	}
}
