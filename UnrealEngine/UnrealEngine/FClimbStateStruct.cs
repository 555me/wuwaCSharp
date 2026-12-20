using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.ClimbStateStruct")]
[UnrealStructLayout(3, 1, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 3)]
public class FClimbStateStruct : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAnim.ClimbStateStruct";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ClimbState;

	internal static int __PropertyOffset_EnterClimbType;

	internal static int __PropertyOffset_ExitClimbType;

	public unsafe EClimbStateType ClimbState
	{
		get
		{
			return *(EClimbStateType*)(NativePtr + __PropertyOffset_ClimbState);
		}
		set
		{
			*(EClimbStateType*)(NativePtr + __PropertyOffset_ClimbState) = value;
		}
	}

	public unsafe EEnterClimbType EnterClimbType
	{
		get
		{
			return *(EEnterClimbType*)(NativePtr + __PropertyOffset_EnterClimbType);
		}
		set
		{
			*(EEnterClimbType*)(NativePtr + __PropertyOffset_EnterClimbType) = value;
		}
	}

	public unsafe EExitClimbType ExitClimbType
	{
		get
		{
			return *(EExitClimbType*)(NativePtr + __PropertyOffset_ExitClimbType);
		}
		set
		{
			*(EExitClimbType*)(NativePtr + __PropertyOffset_ExitClimbType) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAnim.ClimbStateStruct", ref _ScriptStructPtr);
	}

	public FClimbStateStruct()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FClimbStateStruct(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FClimbStateStruct(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FClimbStateStruct(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FClimbStateStruct(Pointer, MemoryOwner);
	}
}
