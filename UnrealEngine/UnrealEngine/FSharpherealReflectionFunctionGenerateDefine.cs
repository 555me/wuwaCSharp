#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.SharpherealReflectionFunctionGenerateDefine")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 80)]
public class FSharpherealReflectionFunctionGenerateDefine : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Sharphereal.SharpherealReflectionFunctionGenerateDefine";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_FuncFlags;

	internal static int __PropertyOffset_ReturnType;

	private FSharpherealReflectionFunctionParamGenerateDefine? _ReturnType;

	internal static int __PropertyOffset_ParamType;

	private TArray<FSharpherealReflectionFunctionParamGenerateDefine>? _ParamType;

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe uint FuncFlags
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_FuncFlags);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_FuncFlags) = value;
		}
	}

	public FSharpherealReflectionFunctionParamGenerateDefine ReturnType
	{
		get
		{
			FastCheckIsValid();
			return _ReturnType ?? (_ReturnType = new FSharpherealReflectionFunctionParamGenerateDefine(NativePtr + __PropertyOffset_ReturnType, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealReflectionFunctionParamGenerateDefine.StaticStruct(), NativePtr + __PropertyOffset_ReturnType, value.NativePtr);
		}
	}

	public TArray<FSharpherealReflectionFunctionParamGenerateDefine> ParamType
	{
		get
		{
			FastCheckIsValid();
			return _ParamType ?? (_ParamType = new TArray<FSharpherealReflectionFunctionParamGenerateDefine>(NativePtr + __PropertyOffset_ParamType, MemoryOwner ?? this));
		}
		set
		{
			ParamType.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Sharphereal.SharpherealReflectionFunctionGenerateDefine", ref _ScriptStructPtr);
	}

	public FSharpherealReflectionFunctionGenerateDefine()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealReflectionFunctionGenerateDefine(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealReflectionFunctionGenerateDefine(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealReflectionFunctionGenerateDefine(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealReflectionFunctionGenerateDefine(Pointer, MemoryOwner);
	}
}
