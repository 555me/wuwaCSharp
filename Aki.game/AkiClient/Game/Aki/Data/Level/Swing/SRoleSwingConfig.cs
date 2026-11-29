using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Level.Swing;

[UnrealObjectPath("/Game/Aki/Data/Level/Swing/SRoleSwingConfig.SRoleSwingConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SRoleSwingConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/Swing/SRoleSwingConfig.SRoleSwingConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_RoleId;

	private TArray<int>? _RoleId;

	internal static int __PropertyOffset_SwingMontage;

	public TArray<int> RoleId
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RoleId ?? (_RoleId = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_RoleId, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(RoleId, value);
		}
	}

	public TSoftObjectPtr<UAnimMontage> SwingMontage
	{
		get
		{
			return new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_SwingMontage, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SwingMontage, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Level/Swing/SRoleSwingConfig.SRoleSwingConfig", ref _ScriptStructPtr));
	}

	public SRoleSwingConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SRoleSwingConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SRoleSwingConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SRoleSwingConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SRoleSwingConfig(Pointer, MemoryOwner);
	}
}
