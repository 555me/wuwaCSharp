using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroParameterVector")]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FKuroParameterVector : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.KuroParameterVector";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_Value;

	public unsafe FName Name
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Name);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Name) = value;
		}
	}

	public unsafe FVector Value
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Value);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Value) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroParameterVector", ref _ScriptStructPtr);
	}

	public FKuroParameterVector()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroParameterVector(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroParameterVector(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroParameterVector(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroParameterVector(Pointer, MemoryOwner);
	}
}
