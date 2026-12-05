using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionMaterialController.SSceneInteractionMaterialController")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSceneInteractionMaterialController : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionMaterialController.SSceneInteractionMaterialController";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Actors;

	private TArray<AActor>? _Actors;

	internal static int __PropertyOffset_Data;

	internal static int __PropertyOffset_TailIndex;

	internal static int __PropertyOffset_Materials;

	internal static int __PropertyOffset_IsRevertMaterial;

	public TArray<AActor> Actors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Actors ?? (_Actors = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_Actors, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(Actors, value);
		}
	}

	public unsafe ItemMaterialControllerActorData? Data
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ItemMaterialControllerActorData>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Data));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Data), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float TailIndex
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TailIndex);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TailIndex) = value;
		}
	}

	public unsafe UMaterialInstance? Materials
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Materials));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Materials), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsRevertMaterial
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRevertMaterial);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRevertMaterial) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionMaterialController.SSceneInteractionMaterialController", ref _ScriptStructPtr));
	}

	public SSceneInteractionMaterialController()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSceneInteractionMaterialController(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSceneInteractionMaterialController(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionMaterialController(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionMaterialController(Pointer, MemoryOwner);
	}
}
