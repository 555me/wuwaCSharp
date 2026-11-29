using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/Npc/SNpcHookPartMaterial.SNpcHookPartMaterial")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SNpcHookPartMaterial : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/Npc/SNpcHookPartMaterial.SNpcHookPartMaterial";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SlotID;

	internal static int __PropertyOffset_Material;

	public unsafe int SlotID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlotID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlotID) = value;
		}
	}

	public unsafe UMaterialInstance? Material
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Material));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Material), (IUnrealUObject)(object)value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Character/Npc/SNpcHookPartMaterial.SNpcHookPartMaterial", ref _ScriptStructPtr));
	}

	public SNpcHookPartMaterial()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SNpcHookPartMaterial(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SNpcHookPartMaterial(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SNpcHookPartMaterial(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SNpcHookPartMaterial(Pointer, MemoryOwner);
	}
}
