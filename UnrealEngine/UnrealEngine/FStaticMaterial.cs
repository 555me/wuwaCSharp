using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.StaticMaterial")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FStaticMaterial : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.StaticMaterial";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MaterialInterface;

	internal static int __PropertyOffset_MaterialSlotName;

	internal static int __PropertyOffset_ImportedMaterialSlotName;

	public unsafe UMaterialInterface? MaterialInterface
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_MaterialInterface));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialInterface), value);
		}
	}

	public unsafe FName MaterialSlotName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_MaterialSlotName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_MaterialSlotName) = value;
		}
	}

	public unsafe FName ImportedMaterialSlotName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_ImportedMaterialSlotName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_ImportedMaterialSlotName) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.StaticMaterial", ref _ScriptStructPtr);
	}

	public FStaticMaterial()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FStaticMaterial(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FStaticMaterial(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FStaticMaterial(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FStaticMaterial(Pointer, MemoryOwner);
	}
}
