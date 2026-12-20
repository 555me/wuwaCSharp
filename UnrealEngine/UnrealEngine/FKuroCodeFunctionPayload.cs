#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroCodeFunctionPayload")]
[UnrealStructLayout(880, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 880)]
public class FKuroCodeFunctionPayload : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.KuroCodeFunctionPayload";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IntValues;

	private TMap<string, int>? _IntValues;

	internal static int __PropertyOffset_Int64Values;

	private TMap<string, long>? _Int64Values;

	internal static int __PropertyOffset_FloatValues;

	private TMap<string, float>? _FloatValues;

	internal static int __PropertyOffset_BoolValues;

	private TMap<string, bool>? _BoolValues;

	internal static int __PropertyOffset_StringValues;

	private TMap<string, string>? _StringValues;

	internal static int __PropertyOffset_NameValues;

	private TMap<string, FName>? _NameValues;

	internal static int __PropertyOffset_VectorValues;

	private TMap<string, FVector>? _VectorValues;

	internal static int __PropertyOffset_RotatorValues;

	private TMap<string, FRotator>? _RotatorValues;

	internal static int __PropertyOffset_TransformValues;

	private TMap<string, FTransform>? _TransformValues;

	internal static int __PropertyOffset_GameplayTagValues;

	private TMap<string, FGameplayTag>? _GameplayTagValues;

	internal static int __PropertyOffset_ObjectValues;

	private TMap<string, UObject>? _ObjectValues;

	public TMap<string, int> IntValues
	{
		get
		{
			FastCheckIsValid();
			return _IntValues ?? (_IntValues = new TMap<string, int>(NativePtr + __PropertyOffset_IntValues, MemoryOwner ?? this));
		}
		set
		{
			IntValues.CopyAssign(value);
		}
	}

	public TMap<string, long> Int64Values
	{
		get
		{
			FastCheckIsValid();
			return _Int64Values ?? (_Int64Values = new TMap<string, long>(NativePtr + __PropertyOffset_Int64Values, MemoryOwner ?? this));
		}
		set
		{
			Int64Values.CopyAssign(value);
		}
	}

	public TMap<string, float> FloatValues
	{
		get
		{
			FastCheckIsValid();
			return _FloatValues ?? (_FloatValues = new TMap<string, float>(NativePtr + __PropertyOffset_FloatValues, MemoryOwner ?? this));
		}
		set
		{
			FloatValues.CopyAssign(value);
		}
	}

	public TMap<string, bool> BoolValues
	{
		get
		{
			FastCheckIsValid();
			return _BoolValues ?? (_BoolValues = new TMap<string, bool>(NativePtr + __PropertyOffset_BoolValues, MemoryOwner ?? this));
		}
		set
		{
			BoolValues.CopyAssign(value);
		}
	}

	public TMap<string, string> StringValues
	{
		get
		{
			FastCheckIsValid();
			return _StringValues ?? (_StringValues = new TMap<string, string>(NativePtr + __PropertyOffset_StringValues, MemoryOwner ?? this));
		}
		set
		{
			StringValues.CopyAssign(value);
		}
	}

	public TMap<string, FName> NameValues
	{
		get
		{
			FastCheckIsValid();
			return _NameValues ?? (_NameValues = new TMap<string, FName>(NativePtr + __PropertyOffset_NameValues, MemoryOwner ?? this));
		}
		set
		{
			NameValues.CopyAssign(value);
		}
	}

	public TMap<string, FVector> VectorValues
	{
		get
		{
			FastCheckIsValid();
			return _VectorValues ?? (_VectorValues = new TMap<string, FVector>(NativePtr + __PropertyOffset_VectorValues, MemoryOwner ?? this));
		}
		set
		{
			VectorValues.CopyAssign(value);
		}
	}

	public TMap<string, FRotator> RotatorValues
	{
		get
		{
			FastCheckIsValid();
			return _RotatorValues ?? (_RotatorValues = new TMap<string, FRotator>(NativePtr + __PropertyOffset_RotatorValues, MemoryOwner ?? this));
		}
		set
		{
			RotatorValues.CopyAssign(value);
		}
	}

	public TMap<string, FTransform> TransformValues
	{
		get
		{
			FastCheckIsValid();
			return _TransformValues ?? (_TransformValues = new TMap<string, FTransform>(NativePtr + __PropertyOffset_TransformValues, MemoryOwner ?? this));
		}
		set
		{
			TransformValues.CopyAssign(value);
		}
	}

	public TMap<string, FGameplayTag> GameplayTagValues
	{
		get
		{
			FastCheckIsValid();
			return _GameplayTagValues ?? (_GameplayTagValues = new TMap<string, FGameplayTag>(NativePtr + __PropertyOffset_GameplayTagValues, MemoryOwner ?? this));
		}
		set
		{
			GameplayTagValues.CopyAssign(value);
		}
	}

	public TMap<string, UObject> ObjectValues
	{
		get
		{
			FastCheckIsValid();
			return _ObjectValues ?? (_ObjectValues = new TMap<string, UObject>(NativePtr + __PropertyOffset_ObjectValues, MemoryOwner ?? this));
		}
		set
		{
			ObjectValues.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroCodeFunctionPayload", ref _ScriptStructPtr);
	}

	public FKuroCodeFunctionPayload()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroCodeFunctionPayload(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroCodeFunctionPayload(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroCodeFunctionPayload(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroCodeFunctionPayload(Pointer, MemoryOwner);
	}
}
