using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataInteraction.SReBulletDataInteraction")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReBulletDataInteraction : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataInteraction.SReBulletDataInteraction";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_场景物件交互;

	public TSoftObjectPtr<BP_SceneBattleInteract_C> 场景物件交互
	{
		get
		{
			return new TSoftObjectPtr<BP_SceneBattleInteract_C>(((UnrealObject)this).NativePtr + __PropertyOffset_场景物件交互, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_场景物件交互, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataInteraction.SReBulletDataInteraction", ref _ScriptStructPtr));
	}

	public SReBulletDataInteraction()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReBulletDataInteraction(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReBulletDataInteraction(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataInteraction(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataInteraction(Pointer, MemoryOwner);
	}
}
