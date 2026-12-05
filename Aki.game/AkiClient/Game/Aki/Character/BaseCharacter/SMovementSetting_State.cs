using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SMovementSetting_State.SMovementSetting_State")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMovementSetting_State : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SMovementSetting_State.SMovementSetting_State";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FaceDirection;

	private SMovementSetting_Posture? _FaceDirection;

	internal static int __PropertyOffset_LockDirection;

	private SMovementSetting_Posture? _LockDirection;

	internal static int __PropertyOffset_AimDirection;

	private SMovementSetting_Posture? _AimDirection;

	internal static int __PropertyOffset_CustomSetting00;

	private SMovementSetting_Posture? _CustomSetting00;

	internal static int __PropertyOffset_CustomSetting01;

	private SMovementSetting_Posture? _CustomSetting01;

	internal static int __PropertyOffset_CustomSetting02;

	private SMovementSetting_Posture? _CustomSetting02;

	internal static int __PropertyOffset_CustomSetting03;

	private SMovementSetting_Posture? _CustomSetting03;

	internal static int __PropertyOffset_CustomSetting04;

	private SMovementSetting_Posture? _CustomSetting04;

	internal static int __PropertyOffset_CustomSetting05;

	private SMovementSetting_Posture? _CustomSetting05;

	internal static int __PropertyOffset_WanderDirection;

	internal static int __PropertyOffset_EnableTag;

	internal static int __PropertyOffset_WalkableFloorAngle;

	internal static int __PropertyOffset_CustomMovementDataTableMap;

	private TMap<int, TSoftObjectPtr<UDataTable>>? _CustomMovementDataTableMap;

	internal static int __PropertyOffset_CustomMovementDTMap;

	private TMap<EKuroCustomMovementMode, TSoftObjectPtr<UDataTable>>? _CustomMovementDTMap;

	public SMovementSetting_Posture FaceDirection
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FaceDirection ?? (_FaceDirection = new SMovementSetting_Posture(((UnrealObject)this).NativePtr + __PropertyOffset_FaceDirection, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting_Posture.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FaceDirection, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovementSetting_Posture LockDirection
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LockDirection ?? (_LockDirection = new SMovementSetting_Posture(((UnrealObject)this).NativePtr + __PropertyOffset_LockDirection, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting_Posture.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_LockDirection, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovementSetting_Posture AimDirection
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AimDirection ?? (_AimDirection = new SMovementSetting_Posture(((UnrealObject)this).NativePtr + __PropertyOffset_AimDirection, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting_Posture.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AimDirection, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovementSetting_Posture CustomSetting00
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomSetting00 ?? (_CustomSetting00 = new SMovementSetting_Posture(((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting00, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting_Posture.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting00, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovementSetting_Posture CustomSetting01
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomSetting01 ?? (_CustomSetting01 = new SMovementSetting_Posture(((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting01, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting_Posture.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting01, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovementSetting_Posture CustomSetting02
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomSetting02 ?? (_CustomSetting02 = new SMovementSetting_Posture(((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting02, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting_Posture.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting02, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovementSetting_Posture CustomSetting03
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomSetting03 ?? (_CustomSetting03 = new SMovementSetting_Posture(((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting03, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting_Posture.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting03, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovementSetting_Posture CustomSetting04
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomSetting04 ?? (_CustomSetting04 = new SMovementSetting_Posture(((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting04, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting_Posture.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting04, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovementSetting_Posture CustomSetting05
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomSetting05 ?? (_CustomSetting05 = new SMovementSetting_Posture(((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting05, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting_Posture.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CustomSetting05, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe TEnumAsByte<EWanderDirectionType> WanderDirection
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EWanderDirectionType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WanderDirection));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WanderDirection), value);
		}
	}

	public unsafe FGameplayTag EnableTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTag), value);
		}
	}

	public unsafe float WalkableFloorAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkableFloorAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkableFloorAngle) = value;
		}
	}

	public TMap<int, TSoftObjectPtr<UDataTable>> CustomMovementDataTableMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomMovementDataTableMap ?? (_CustomMovementDataTableMap = new TMap<int, TSoftObjectPtr<UDataTable>>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomMovementDataTableMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<int, TSoftObjectPtr<UDataTable>>(CustomMovementDataTableMap, value);
		}
	}

	public TMap<EKuroCustomMovementMode, TSoftObjectPtr<UDataTable>> CustomMovementDTMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomMovementDTMap ?? (_CustomMovementDTMap = new TMap<EKuroCustomMovementMode, TSoftObjectPtr<UDataTable>>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomMovementDTMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<EKuroCustomMovementMode, TSoftObjectPtr<UDataTable>>(CustomMovementDTMap, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SMovementSetting_State.SMovementSetting_State", ref _ScriptStructPtr));
	}

	public SMovementSetting_State()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMovementSetting_State(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMovementSetting_State(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMovementSetting_State(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMovementSetting_State(Pointer, MemoryOwner);
	}
}
