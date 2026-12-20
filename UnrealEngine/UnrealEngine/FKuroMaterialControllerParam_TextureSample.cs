using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerParam_TextureSample")]
[UnrealStructLayout(5784, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 5784)]
public class FKuroMaterialControllerParam_TextureSample : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerParam_TextureSample";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MaskTexture;

	internal static int __PropertyOffset_bUseAlphaToMask;

	internal static int __PropertyOffset_UvSelection;

	public unsafe UTexture2D? MaskTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_MaskTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaskTexture), value);
		}
	}

	public unsafe bool bUseAlphaToMask
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAlphaToMask);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAlphaToMask) = value;
		}
	}

	public unsafe ECharacterControllerUVSwitch UvSelection
	{
		get
		{
			return *(ECharacterControllerUVSwitch*)(NativePtr + __PropertyOffset_UvSelection);
		}
		set
		{
			*(ECharacterControllerUVSwitch*)(NativePtr + __PropertyOffset_UvSelection) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerParam_TextureSample", ref _ScriptStructPtr);
	}

	public FKuroMaterialControllerParam_TextureSample()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroMaterialControllerParam_TextureSample(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroMaterialControllerParam_TextureSample(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroMaterialControllerParam_TextureSample(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroMaterialControllerParam_TextureSample(Pointer, MemoryOwner);
	}
}
