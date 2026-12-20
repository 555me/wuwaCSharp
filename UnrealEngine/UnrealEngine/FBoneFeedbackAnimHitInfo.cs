#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.BoneFeedbackAnimHitInfo")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 80)]
public class FBoneFeedbackAnimHitInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAnim.BoneFeedbackAnimHitInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FirstHitBoneNames;

	private TArray<FName>? _FirstHitBoneNames;

	internal static int __PropertyOffset_HitBoneNames;

	private TArray<FName>? _HitBoneNames;

	internal static int __PropertyOffset_AttackPoint;

	internal static int __PropertyOffset_HitVector;

	internal static int __PropertyOffset_StateType;

	internal static int __PropertyOffset_HitType;

	public TArray<FName> FirstHitBoneNames
	{
		get
		{
			FastCheckIsValid();
			return _FirstHitBoneNames ?? (_FirstHitBoneNames = new TArray<FName>(NativePtr + __PropertyOffset_FirstHitBoneNames, MemoryOwner ?? this));
		}
		set
		{
			FirstHitBoneNames.CopyAssign(value);
		}
	}

	public TArray<FName> HitBoneNames
	{
		get
		{
			FastCheckIsValid();
			return _HitBoneNames ?? (_HitBoneNames = new TArray<FName>(NativePtr + __PropertyOffset_HitBoneNames, MemoryOwner ?? this));
		}
		set
		{
			HitBoneNames.CopyAssign(value);
		}
	}

	public unsafe FVectorDouble AttackPoint
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_AttackPoint);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_AttackPoint) = value;
		}
	}

	public unsafe FVector HitVector
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_HitVector);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_HitVector) = value;
		}
	}

	public unsafe int StateType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StateType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StateType) = value;
		}
	}

	public unsafe int HitType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_HitType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_HitType) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAnim.BoneFeedbackAnimHitInfo", ref _ScriptStructPtr);
	}

	public FBoneFeedbackAnimHitInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBoneFeedbackAnimHitInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBoneFeedbackAnimHitInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBoneFeedbackAnimHitInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBoneFeedbackAnimHitInfo(Pointer, MemoryOwner);
	}
}
