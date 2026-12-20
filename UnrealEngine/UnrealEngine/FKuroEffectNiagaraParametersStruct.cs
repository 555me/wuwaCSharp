#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroEffectNiagaraParametersStruct")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 96)]
public class FKuroEffectNiagaraParametersStruct : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.KuroEffectNiagaraParametersStruct";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_UserParameterFloat;

	private TArray<FKuroParameterFloat>? _UserParameterFloat;

	internal static int __PropertyOffset_UserParameterColor;

	private TArray<FKuroParameterLinearColor>? _UserParameterColor;

	internal static int __PropertyOffset_UserParameterVector;

	private TArray<FKuroParameterVector>? _UserParameterVector;

	internal static int __PropertyOffset_UserParameterArrayVector;

	private TArray<FKuroParameterArrayVector>? _UserParameterArrayVector;

	internal static int __PropertyOffset_MaterialParameterFloat;

	private TArray<FKuroParameterFloat>? _MaterialParameterFloat;

	internal static int __PropertyOffset_MaterialParameterColor;

	private TArray<FKuroParameterLinearColor>? _MaterialParameterColor;

	public TArray<FKuroParameterFloat> UserParameterFloat
	{
		get
		{
			FastCheckIsValid();
			return _UserParameterFloat ?? (_UserParameterFloat = new TArray<FKuroParameterFloat>(NativePtr + __PropertyOffset_UserParameterFloat, MemoryOwner ?? this));
		}
		set
		{
			UserParameterFloat.CopyAssign(value);
		}
	}

	public TArray<FKuroParameterLinearColor> UserParameterColor
	{
		get
		{
			FastCheckIsValid();
			return _UserParameterColor ?? (_UserParameterColor = new TArray<FKuroParameterLinearColor>(NativePtr + __PropertyOffset_UserParameterColor, MemoryOwner ?? this));
		}
		set
		{
			UserParameterColor.CopyAssign(value);
		}
	}

	public TArray<FKuroParameterVector> UserParameterVector
	{
		get
		{
			FastCheckIsValid();
			return _UserParameterVector ?? (_UserParameterVector = new TArray<FKuroParameterVector>(NativePtr + __PropertyOffset_UserParameterVector, MemoryOwner ?? this));
		}
		set
		{
			UserParameterVector.CopyAssign(value);
		}
	}

	public TArray<FKuroParameterArrayVector> UserParameterArrayVector
	{
		get
		{
			FastCheckIsValid();
			return _UserParameterArrayVector ?? (_UserParameterArrayVector = new TArray<FKuroParameterArrayVector>(NativePtr + __PropertyOffset_UserParameterArrayVector, MemoryOwner ?? this));
		}
		set
		{
			UserParameterArrayVector.CopyAssign(value);
		}
	}

	public TArray<FKuroParameterFloat> MaterialParameterFloat
	{
		get
		{
			FastCheckIsValid();
			return _MaterialParameterFloat ?? (_MaterialParameterFloat = new TArray<FKuroParameterFloat>(NativePtr + __PropertyOffset_MaterialParameterFloat, MemoryOwner ?? this));
		}
		set
		{
			MaterialParameterFloat.CopyAssign(value);
		}
	}

	public TArray<FKuroParameterLinearColor> MaterialParameterColor
	{
		get
		{
			FastCheckIsValid();
			return _MaterialParameterColor ?? (_MaterialParameterColor = new TArray<FKuroParameterLinearColor>(NativePtr + __PropertyOffset_MaterialParameterColor, MemoryOwner ?? this));
		}
		set
		{
			MaterialParameterColor.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroEffectNiagaraParametersStruct", ref _ScriptStructPtr);
	}

	public FKuroEffectNiagaraParametersStruct()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroEffectNiagaraParametersStruct(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroEffectNiagaraParametersStruct(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroEffectNiagaraParametersStruct(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroEffectNiagaraParametersStruct(Pointer, MemoryOwner);
	}
}
