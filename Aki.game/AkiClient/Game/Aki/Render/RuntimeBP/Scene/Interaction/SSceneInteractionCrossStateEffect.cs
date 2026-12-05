using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionCrossStateEffect.SSceneInteractionCrossStateEffect")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSceneInteractionCrossStateEffect : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionCrossStateEffect.SSceneInteractionCrossStateEffect";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Effect;

	internal static int __PropertyOffset_EffectExtraState;

	public unsafe BP_EffectActor_C? Effect
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_EffectActor_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Effect));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Effect), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int EffectExtraState
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectExtraState);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectExtraState) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionCrossStateEffect.SSceneInteractionCrossStateEffect", ref _ScriptStructPtr));
	}

	public SSceneInteractionCrossStateEffect()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSceneInteractionCrossStateEffect(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSceneInteractionCrossStateEffect(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionCrossStateEffect(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionCrossStateEffect(Pointer, MemoryOwner);
	}
}
