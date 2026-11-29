using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportAIWeapon.SExportAIWeapon")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportAIWeapon : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportAIWeapon.SExportAIWeapon";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ModelTagMap;

	private TMap<int, FName>? _ModelTagMap;

	public TMap<int, FName> ModelTagMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModelTagMap ?? (_ModelTagMap = new TMap<int, FName>(((UnrealObject)this).NativePtr + __PropertyOffset_ModelTagMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<int, FName>(ModelTagMap, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportAIWeapon.SExportAIWeapon", ref _ScriptStructPtr));
	}

	public SExportAIWeapon()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportAIWeapon(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportAIWeapon(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportAIWeapon(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportAIWeapon(Pointer, MemoryOwner);
	}
}
