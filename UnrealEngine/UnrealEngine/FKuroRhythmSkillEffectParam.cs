#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmSkillEffectParam")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FKuroRhythmSkillEffectParam : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRhythmGame.KuroRhythmSkillEffectParam";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_EffectType;

	internal static int __PropertyOffset_EffectParams;

	private TArray<string>? _EffectParams;

	public unsafe int EffectType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EffectType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EffectType) = value;
		}
	}

	public TArray<string> EffectParams
	{
		get
		{
			FastCheckIsValid();
			return _EffectParams ?? (_EffectParams = new TArray<string>(NativePtr + __PropertyOffset_EffectParams, MemoryOwner ?? this));
		}
		set
		{
			EffectParams.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRhythmGame.KuroRhythmSkillEffectParam", ref _ScriptStructPtr);
	}

	public FKuroRhythmSkillEffectParam()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroRhythmSkillEffectParam(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroRhythmSkillEffectParam(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroRhythmSkillEffectParam(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroRhythmSkillEffectParam(Pointer, MemoryOwner);
	}
}
