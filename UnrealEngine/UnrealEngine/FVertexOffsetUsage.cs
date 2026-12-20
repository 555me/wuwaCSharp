using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.VertexOffsetUsage")]
[UnrealStructLayout(4, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 4)]
public class FVertexOffsetUsage : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.VertexOffsetUsage";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Usage;

	public unsafe int Usage
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Usage);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Usage) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.VertexOffsetUsage", ref _ScriptStructPtr);
	}

	public FVertexOffsetUsage()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FVertexOffsetUsage(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FVertexOffsetUsage(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FVertexOffsetUsage(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FVertexOffsetUsage(Pointer, MemoryOwner);
	}
}
