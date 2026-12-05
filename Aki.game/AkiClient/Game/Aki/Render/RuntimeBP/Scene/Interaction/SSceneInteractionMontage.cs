using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionMontage.SSceneInteractionMontage")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSceneInteractionMontage : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionMontage.SSceneInteractionMontage";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SkeletalMesh;

	internal static int __PropertyOffset_Montage;

	internal static int __PropertyOffset_Loop;

	internal static int __PropertyOffset_PlayRate;

	public unsafe ASkeletalMeshActor? SkeletalMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ASkeletalMeshActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAnimMontage? Montage
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimMontage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Montage));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Montage), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool Loop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Loop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Loop) = value;
		}
	}

	public unsafe float PlayRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayRate) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionMontage.SSceneInteractionMontage", ref _ScriptStructPtr));
	}

	public SSceneInteractionMontage()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSceneInteractionMontage(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSceneInteractionMontage(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionMontage(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionMontage(Pointer, MemoryOwner);
	}
}
