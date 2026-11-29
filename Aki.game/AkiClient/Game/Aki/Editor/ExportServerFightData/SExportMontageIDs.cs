using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportMontageIDs.SExportMontageIDs")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportMontageIDs : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportMontageIDs.SExportMontageIDs";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ID;

	private TArray<int>? _ID;

	public TArray<int> ID
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ID ?? (_ID = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_ID, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(ID, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportMontageIDs.SExportMontageIDs", ref _ScriptStructPtr));
	}

	public SExportMontageIDs()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportMontageIDs(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportMontageIDs(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportMontageIDs(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportMontageIDs(Pointer, MemoryOwner);
	}
}
