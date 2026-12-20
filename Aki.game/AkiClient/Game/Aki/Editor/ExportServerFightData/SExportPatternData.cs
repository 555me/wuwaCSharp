using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportPatternData.SExportPatternData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportPatternData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportPatternData.SExportPatternData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_HashID;

	internal static int __PropertyOffset_AssetPath;

	internal static int __PropertyOffset_Emitters;

	private TArray<SExportEmitterData>? _Emitters;

	public unsafe int HashID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HashID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HashID) = value;
		}
	}

	public unsafe string AssetPath
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPath));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPath), value);
		}
	}

	public TArray<SExportEmitterData> Emitters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Emitters ?? (_Emitters = new TArray<SExportEmitterData>(((UnrealObject)this).NativePtr + __PropertyOffset_Emitters, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SExportEmitterData>(Emitters, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportPatternData.SExportPatternData", ref _ScriptStructPtr));
	}

	public SExportPatternData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportPatternData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportPatternData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportPatternData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportPatternData(Pointer, MemoryOwner);
	}
}
