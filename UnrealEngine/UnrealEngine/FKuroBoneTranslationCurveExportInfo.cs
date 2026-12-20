using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroBoneTranslationCurveExportInfo")]
[UnrealStructLayout(28, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 28)]
public class FKuroBoneTranslationCurveExportInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAnim.KuroBoneTranslationCurveExportInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CurveName;

	internal static int __PropertyOffset_SourceBoneName;

	public unsafe FName CurveName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_CurveName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_CurveName) = value;
		}
	}

	public unsafe FName SourceBoneName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SourceBoneName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SourceBoneName) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAnim.KuroBoneTranslationCurveExportInfo", ref _ScriptStructPtr);
	}

	public FKuroBoneTranslationCurveExportInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroBoneTranslationCurveExportInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroBoneTranslationCurveExportInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroBoneTranslationCurveExportInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroBoneTranslationCurveExportInfo(Pointer, MemoryOwner);
	}
}
