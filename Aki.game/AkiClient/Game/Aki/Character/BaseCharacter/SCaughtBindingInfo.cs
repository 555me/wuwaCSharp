using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SCaughtBindingInfo.SCaughtBindingInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCaughtBindingInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SCaughtBindingInfo.SCaughtBindingInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BulletId;

	internal static int __PropertyOffset_DestroyBullet;

	internal static int __PropertyOffset_SummonChildBullet;

	internal static int __PropertyOffset_EndBulletId;

	internal static int __PropertyOffset_TargetMontagePath;

	internal static int __PropertyOffset_TargetBoneName;

	internal static int __PropertyOffset_CaughtDirectionType;

	internal static int __PropertyOffset_CollisionResponseToChannel;

	private TMap<TEnumAsByte<ECollisionChannel>, TEnumAsByte<ECollisionResponse>>? _CollisionResponseToChannel;

	internal static int __PropertyOffset_SourceBuffIds;

	private TArray<long>? _SourceBuffIds;

	internal static int __PropertyOffset_TargetBuffIds;

	private TArray<long>? _TargetBuffIds;

	public unsafe string BulletId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletId), value);
		}
	}

	public unsafe bool DestroyBullet
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyBullet);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyBullet) = value;
		}
	}

	public unsafe bool SummonChildBullet
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SummonChildBullet);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SummonChildBullet) = value;
		}
	}

	public unsafe string EndBulletId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndBulletId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndBulletId), value);
		}
	}

	public unsafe string TargetMontagePath
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetMontagePath));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetMontagePath), value);
		}
	}

	public unsafe string TargetBoneName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetBoneName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetBoneName), value);
		}
	}

	public unsafe TEnumAsByte<ECaughtDirectionType> CaughtDirectionType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECaughtDirectionType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtDirectionType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtDirectionType), value);
		}
	}

	public TMap<TEnumAsByte<ECollisionChannel>, TEnumAsByte<ECollisionResponse>> CollisionResponseToChannel
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CollisionResponseToChannel ?? (_CollisionResponseToChannel = new TMap<TEnumAsByte<ECollisionChannel>, TEnumAsByte<ECollisionResponse>>(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionResponseToChannel, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ECollisionChannel>, TEnumAsByte<ECollisionResponse>>(CollisionResponseToChannel, value);
		}
	}

	public TArray<long> SourceBuffIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SourceBuffIds ?? (_SourceBuffIds = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_SourceBuffIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(SourceBuffIds, value);
		}
	}

	public TArray<long> TargetBuffIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TargetBuffIds ?? (_TargetBuffIds = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_TargetBuffIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(TargetBuffIds, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SCaughtBindingInfo.SCaughtBindingInfo", ref _ScriptStructPtr));
	}

	public SCaughtBindingInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCaughtBindingInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCaughtBindingInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCaughtBindingInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCaughtBindingInfo(Pointer, MemoryOwner);
	}
}
