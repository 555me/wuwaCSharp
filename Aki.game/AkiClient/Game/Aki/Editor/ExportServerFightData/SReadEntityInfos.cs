using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SReadEntityInfos.SReadEntityInfos")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReadEntityInfos : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SReadEntityInfos.SReadEntityInfos";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BlueprintConfig;

	private TMap<string, SReadEntityInfo>? _BlueprintConfig;

	public TMap<string, SReadEntityInfo> BlueprintConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BlueprintConfig ?? (_BlueprintConfig = new TMap<string, SReadEntityInfo>(((UnrealObject)this).NativePtr + __PropertyOffset_BlueprintConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<string, SReadEntityInfo>(BlueprintConfig, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SReadEntityInfos.SReadEntityInfos", ref _ScriptStructPtr));
	}

	public SReadEntityInfos()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReadEntityInfos(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReadEntityInfos(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReadEntityInfos(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReadEntityInfos(Pointer, MemoryOwner);
	}
}
