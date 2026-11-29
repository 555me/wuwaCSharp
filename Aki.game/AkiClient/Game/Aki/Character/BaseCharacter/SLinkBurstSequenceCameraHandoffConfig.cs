using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SLinkBurstSequenceCameraHandoffConfig.SLinkBurstSequenceCameraHandoffConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SLinkBurstSequenceCameraHandoffConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SLinkBurstSequenceCameraHandoffConfig.SLinkBurstSequenceCameraHandoffConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Enable;

	internal static int __PropertyOffset_Timeout;

	public unsafe bool Enable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable) = value;
		}
	}

	public unsafe float Timeout
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Timeout);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Timeout) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SLinkBurstSequenceCameraHandoffConfig.SLinkBurstSequenceCameraHandoffConfig", ref _ScriptStructPtr));
	}

	public SLinkBurstSequenceCameraHandoffConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SLinkBurstSequenceCameraHandoffConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SLinkBurstSequenceCameraHandoffConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SLinkBurstSequenceCameraHandoffConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SLinkBurstSequenceCameraHandoffConfig(Pointer, MemoryOwner);
	}
}
