#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBullet.BulletHitWorldEntityOperation")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FBulletHitWorldEntityOperation : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroBullet.BulletHitWorldEntityOperation";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_OperationType;

	internal static int __PropertyOffset_ExtraParam;

	private FWorldEntityBulletParam? _ExtraParam;

	internal static int __PropertyOffset_CasterEntityId;

	internal static int __PropertyOffset_EntityId;

	internal static int __PropertyOffset_LongParam1;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Rotation;

	public unsafe EBulletHitWorldEntityOperation OperationType
	{
		get
		{
			return *(EBulletHitWorldEntityOperation*)(NativePtr + __PropertyOffset_OperationType);
		}
		set
		{
			*(EBulletHitWorldEntityOperation*)(NativePtr + __PropertyOffset_OperationType) = value;
		}
	}

	public FWorldEntityBulletParam ExtraParam
	{
		get
		{
			FastCheckIsValid();
			return _ExtraParam ?? (_ExtraParam = new FWorldEntityBulletParam(NativePtr + __PropertyOffset_ExtraParam, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FWorldEntityBulletParam.StaticStruct(), NativePtr + __PropertyOffset_ExtraParam, value.NativePtr);
		}
	}

	public unsafe int CasterEntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CasterEntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CasterEntityId) = value;
		}
	}

	public unsafe int EntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EntityId) = value;
		}
	}

	public unsafe long LongParam1
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_LongParam1);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_LongParam1) = value;
		}
	}

	public unsafe FVectorDouble Location
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe FRotator Rotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_Rotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_Rotation) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroBullet.BulletHitWorldEntityOperation", ref _ScriptStructPtr);
	}

	public FBulletHitWorldEntityOperation()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBulletHitWorldEntityOperation(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBulletHitWorldEntityOperation(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBulletHitWorldEntityOperation(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBulletHitWorldEntityOperation(Pointer, MemoryOwner);
	}
}
