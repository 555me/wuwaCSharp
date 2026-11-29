using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportSkinReplaceData.SExportSkinReplaceData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportSkinReplaceData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportSkinReplaceData.SExportSkinReplaceData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SkinId;

	internal static int __PropertyOffset_MontageReplaceMap;

	private TMap<int, int>? _MontageReplaceMap;

	public unsafe int SkinId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkinId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkinId) = value;
		}
	}

	public TMap<int, int> MontageReplaceMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MontageReplaceMap ?? (_MontageReplaceMap = new TMap<int, int>(((UnrealObject)this).NativePtr + __PropertyOffset_MontageReplaceMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<int, int>(MontageReplaceMap, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportSkinReplaceData.SExportSkinReplaceData", ref _ScriptStructPtr));
	}

	public SExportSkinReplaceData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportSkinReplaceData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportSkinReplaceData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportSkinReplaceData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportSkinReplaceData(Pointer, MemoryOwner);
	}
}
