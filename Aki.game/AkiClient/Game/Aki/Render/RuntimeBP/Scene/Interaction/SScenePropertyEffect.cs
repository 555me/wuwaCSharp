using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SScenePropertyEffect.SScenePropertyEffect")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SScenePropertyEffect : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/SScenePropertyEffect.SScenePropertyEffect";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Material;

	private SSceneInteractionMaterialController? _Material;

	internal static int __PropertyOffset_Effect;

	public SSceneInteractionMaterialController Material
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Material ?? (_Material = new SSceneInteractionMaterialController(((UnrealObject)this).NativePtr + __PropertyOffset_Material, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSceneInteractionMaterialController.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Material, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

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

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SScenePropertyEffect.SScenePropertyEffect", ref _ScriptStructPtr));
	}

	public SScenePropertyEffect()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SScenePropertyEffect(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SScenePropertyEffect(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SScenePropertyEffect(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SScenePropertyEffect(Pointer, MemoryOwner);
	}
}
