#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.QualifiedFrameTime")]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FQualifiedFrameTime : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.QualifiedFrameTime";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Time;

	private FFrameTime? _Time;

	internal static int __PropertyOffset_Rate;

	public FFrameTime Time
	{
		get
		{
			FastCheckIsValid();
			return _Time ?? (_Time = new FFrameTime(NativePtr + __PropertyOffset_Time, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameTime.StaticStruct(), NativePtr + __PropertyOffset_Time, value.NativePtr);
		}
	}

	public unsafe FFrameRate Rate
	{
		get
		{
			return *(FFrameRate*)(NativePtr + __PropertyOffset_Rate);
		}
		set
		{
			*(FFrameRate*)(NativePtr + __PropertyOffset_Rate) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.QualifiedFrameTime", ref _ScriptStructPtr);
	}

	public FQualifiedFrameTime()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FQualifiedFrameTime(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FQualifiedFrameTime(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FQualifiedFrameTime(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FQualifiedFrameTime(Pointer, MemoryOwner);
	}
}
