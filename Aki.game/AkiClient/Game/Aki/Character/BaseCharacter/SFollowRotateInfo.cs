using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SFollowRotateInfo.SFollowRotateInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SFollowRotateInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SFollowRotateInfo.SFollowRotateInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_RotateSpeed;

	internal static int __PropertyOffset_RotateType;

	internal static int __PropertyOffset_CameraDistance;

	internal static int __PropertyOffset_EntityIdBlackboardKey;

	internal static int __PropertyOffset_NotSyncAxisList;

	private TArray<TEnumAsByte<ECommonAxis>>? _NotSyncAxisList;

	public unsafe int RotateSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateSpeed) = value;
		}
	}

	public unsafe TEnumAsByte<EFollowRotateType> RotateType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EFollowRotateType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateType), value);
		}
	}

	public unsafe int CameraDistance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraDistance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraDistance) = value;
		}
	}

	public unsafe string EntityIdBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityIdBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityIdBlackboardKey), value);
		}
	}

	public TArray<TEnumAsByte<ECommonAxis>> NotSyncAxisList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NotSyncAxisList ?? (_NotSyncAxisList = new TArray<TEnumAsByte<ECommonAxis>>(((UnrealObject)this).NativePtr + __PropertyOffset_NotSyncAxisList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<ECommonAxis>>(NotSyncAxisList, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SFollowRotateInfo.SFollowRotateInfo", ref _ScriptStructPtr));
	}

	public SFollowRotateInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SFollowRotateInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SFollowRotateInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SFollowRotateInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SFollowRotateInfo(Pointer, MemoryOwner);
	}
}
