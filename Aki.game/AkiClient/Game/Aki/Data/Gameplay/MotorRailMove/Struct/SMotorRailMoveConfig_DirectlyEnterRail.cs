using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMoveConfig_DirectlyEnterRail.SMotorRailMoveConfig_DirectlyEnterRail")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMotorRailMoveConfig_DirectlyEnterRail : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMoveConfig_DirectlyEnterRail.SMotorRailMoveConfig_DirectlyEnterRail";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CommonConfig;

	private SMotorRailMove_CommonConfig? _CommonConfig;

	internal static int __PropertyOffset_MaxAbsorbDist;

	internal static int __PropertyOffset_EnterCondition;

	internal static int __PropertyOffset_LinearMove;

	public SMotorRailMove_CommonConfig CommonConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CommonConfig ?? (_CommonConfig = new SMotorRailMove_CommonConfig(((UnrealObject)this).NativePtr + __PropertyOffset_CommonConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMotorRailMove_CommonConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CommonConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float MaxAbsorbDist
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAbsorbDist);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAbsorbDist) = value;
		}
	}

	public unsafe SMotorRailMove_EnterRailCondition EnterCondition
	{
		get
		{
			return *(SMotorRailMove_EnterRailCondition*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterCondition);
		}
		set
		{
			*(SMotorRailMove_EnterRailCondition*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterCondition) = value;
		}
	}

	public unsafe SMotorRailMove_LinearMove LinearMove
	{
		get
		{
			return *(SMotorRailMove_LinearMove*)(((UnrealObject)this).NativePtr + __PropertyOffset_LinearMove);
		}
		set
		{
			*(SMotorRailMove_LinearMove*)(((UnrealObject)this).NativePtr + __PropertyOffset_LinearMove) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMoveConfig_DirectlyEnterRail.SMotorRailMoveConfig_DirectlyEnterRail", ref _ScriptStructPtr));
	}

	public SMotorRailMoveConfig_DirectlyEnterRail()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMotorRailMoveConfig_DirectlyEnterRail(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMotorRailMoveConfig_DirectlyEnterRail(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMotorRailMoveConfig_DirectlyEnterRail(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMotorRailMoveConfig_DirectlyEnterRail(Pointer, MemoryOwner);
	}
}
