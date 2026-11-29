using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportSkillDatas.SExportSkillDatas")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportSkillDatas : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportSkillDatas.SExportSkillDatas";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SkillData;

	private TArray<SExportSkillData>? _SkillData;

	public TArray<SExportSkillData> SkillData
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillData ?? (_SkillData = new TArray<SExportSkillData>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillData, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SExportSkillData>(SkillData, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportSkillDatas.SExportSkillDatas", ref _ScriptStructPtr));
	}

	public SExportSkillDatas()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportSkillDatas(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportSkillDatas(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportSkillDatas(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportSkillDatas(Pointer, MemoryOwner);
	}
}
