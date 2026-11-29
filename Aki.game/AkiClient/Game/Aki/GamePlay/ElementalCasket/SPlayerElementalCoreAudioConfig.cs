using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.GamePlay.ElementalCasket;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/GamePlay/ElementalCasket/SPlayerElementalCoreAudioConfig.SPlayerElementalCoreAudioConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SPlayerElementalCoreAudioConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/ElementalCasket/SPlayerElementalCoreAudioConfig.SPlayerElementalCoreAudioConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_WhooshEventName;

	internal static int __PropertyOffset_LoopEventName;

	public unsafe string WhooshEventName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WhooshEventName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WhooshEventName), value);
		}
	}

	public unsafe string LoopEventName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopEventName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopEventName), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/GamePlay/ElementalCasket/SPlayerElementalCoreAudioConfig.SPlayerElementalCoreAudioConfig", ref _ScriptStructPtr));
	}

	public SPlayerElementalCoreAudioConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SPlayerElementalCoreAudioConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SPlayerElementalCoreAudioConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SPlayerElementalCoreAudioConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SPlayerElementalCoreAudioConfig(Pointer, MemoryOwner);
	}
}
