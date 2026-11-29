using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/Npc/SNpcHookPart.SNpcHookPart")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SNpcHookPart : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/Npc/SNpcHookPart.SNpcHookPart";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Mesh;

	internal static int __PropertyOffset_Transform;

	internal static int __PropertyOffset_MorphTargets;

	private TArray<FMorphTargetPreviewItem>? _MorphTargets;

	internal static int __PropertyOffset_MaterialInfos;

	private TArray<SNpcHookPartMaterial>? _MaterialInfos;

	public unsafe USkeletalMesh? Mesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Mesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Mesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FTransform Transform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Transform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Transform), value);
		}
	}

	public TArray<FMorphTargetPreviewItem> MorphTargets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MorphTargets ?? (_MorphTargets = new TArray<FMorphTargetPreviewItem>(((UnrealObject)this).NativePtr + __PropertyOffset_MorphTargets, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FMorphTargetPreviewItem>(MorphTargets, value);
		}
	}

	public TArray<SNpcHookPartMaterial> MaterialInfos
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MaterialInfos ?? (_MaterialInfos = new TArray<SNpcHookPartMaterial>(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialInfos, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPartMaterial>(MaterialInfos, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Character/Npc/SNpcHookPart.SNpcHookPart", ref _ScriptStructPtr));
	}

	public SNpcHookPart()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SNpcHookPart(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SNpcHookPart(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SNpcHookPart(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SNpcHookPart(Pointer, MemoryOwner);
	}
}
