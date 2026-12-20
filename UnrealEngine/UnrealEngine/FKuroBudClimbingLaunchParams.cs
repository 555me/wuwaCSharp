using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroBudClimbingLaunchParams")]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 8)]
public class FKuroBudClimbingLaunchParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMovement.KuroBudClimbingLaunchParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LeftHandLaunchDrift;

	internal static int __PropertyOffset_RightHandLaunchDrift;

	public unsafe float LeftHandLaunchDrift
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LeftHandLaunchDrift);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LeftHandLaunchDrift) = value;
		}
	}

	public unsafe float RightHandLaunchDrift
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RightHandLaunchDrift);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RightHandLaunchDrift) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMovement.KuroBudClimbingLaunchParams", ref _ScriptStructPtr);
	}

	public FKuroBudClimbingLaunchParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroBudClimbingLaunchParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroBudClimbingLaunchParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroBudClimbingLaunchParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroBudClimbingLaunchParams(Pointer, MemoryOwner);
	}
}
