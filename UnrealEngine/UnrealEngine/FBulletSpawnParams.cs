using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.BulletSpawnParams")]
[UnrealStructLayout(96, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 96)]
public class FBulletSpawnParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroBulletCore.BulletSpawnParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_InitialTransform;

	internal static int __PropertyOffset_InheritedVelocity;

	internal static int __PropertyOffset_SpeedFactor;

	internal static int __PropertyOffset_ActionBeforeInit;

	public unsafe FTransformDouble InitialTransform
	{
		get
		{
			return *(FTransformDouble*)(NativePtr + __PropertyOffset_InitialTransform);
		}
		set
		{
			*(FTransformDouble*)(NativePtr + __PropertyOffset_InitialTransform) = value;
		}
	}

	public unsafe FVector InheritedVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_InheritedVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_InheritedVelocity) = value;
		}
	}

	public unsafe float SpeedFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpeedFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpeedFactor) = value;
		}
	}

	public unsafe UBulletActionBase? ActionBeforeInit
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBulletActionBase>((void**)(NativePtr + __PropertyOffset_ActionBeforeInit));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ActionBeforeInit), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroBulletCore.BulletSpawnParams", ref _ScriptStructPtr);
	}

	public FBulletSpawnParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBulletSpawnParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBulletSpawnParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBulletSpawnParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBulletSpawnParams(Pointer, MemoryOwner);
	}
}
