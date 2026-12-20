using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TextureParameterValue")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 96)]
public class FTextureParameterValue : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.TextureParameterValue";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ParameterValue;

	internal static int __PropertyOffset_ExpressionGUID;

	public unsafe UTexture? ParameterValue
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_ParameterValue));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ParameterValue), value);
		}
	}

	public unsafe FGuid ExpressionGUID
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_ExpressionGUID);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_ExpressionGUID) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.TextureParameterValue", ref _ScriptStructPtr);
	}

	public FTextureParameterValue()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FTextureParameterValue(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTextureParameterValue(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FTextureParameterValue(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FTextureParameterValue(Pointer, MemoryOwner);
	}
}
