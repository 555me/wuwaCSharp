using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroBudClimbingCruiseParams")]
[UnrealStructLayout(28, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 28)]
public class FKuroBudClimbingCruiseParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMovement.KuroBudClimbingCruiseParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bUseCruiseSpeed;

	internal static int __PropertyOffset_CruiseSpeed;

	internal static int __PropertyOffset_CruiseAcceleration;

	internal static int __PropertyOffset_EnterBlendAcceleration;

	internal static int __PropertyOffset_FacingTurnSpeed;

	internal static int __PropertyOffset_LaunchDirectionHold;

	internal static int __PropertyOffset_ArriveDirectionLead;

	public unsafe bool bUseCruiseSpeed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseCruiseSpeed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseCruiseSpeed) = value;
		}
	}

	public unsafe float CruiseSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CruiseSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CruiseSpeed) = value;
		}
	}

	public unsafe float CruiseAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CruiseAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CruiseAcceleration) = value;
		}
	}

	public unsafe float EnterBlendAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EnterBlendAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EnterBlendAcceleration) = value;
		}
	}

	public unsafe float FacingTurnSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FacingTurnSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FacingTurnSpeed) = value;
		}
	}

	public unsafe float LaunchDirectionHold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LaunchDirectionHold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LaunchDirectionHold) = value;
		}
	}

	public unsafe float ArriveDirectionLead
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ArriveDirectionLead);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ArriveDirectionLead) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMovement.KuroBudClimbingCruiseParams", ref _ScriptStructPtr);
	}

	public FKuroBudClimbingCruiseParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroBudClimbingCruiseParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroBudClimbingCruiseParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroBudClimbingCruiseParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroBudClimbingCruiseParams(Pointer, MemoryOwner);
	}
}
