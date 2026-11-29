#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.RichCurve")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 128)]
public class FRichCurve : FRealCurve, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.RichCurve";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Keys;

	private TArray<FRichCurveKey>? _Keys;

	public TArray<FRichCurveKey> Keys
	{
		get
		{
			FastCheckIsValid();
			return _Keys ?? (_Keys = new TArray<FRichCurveKey>(NativePtr + __PropertyOffset_Keys, MemoryOwner ?? this));
		}
		set
		{
			Keys.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.RichCurve", ref _ScriptStructPtr);
	}

	public FRichCurve()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FRichCurve(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FRichCurve(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FRichCurve(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FRichCurve(Pointer, MemoryOwner);
	}
}
