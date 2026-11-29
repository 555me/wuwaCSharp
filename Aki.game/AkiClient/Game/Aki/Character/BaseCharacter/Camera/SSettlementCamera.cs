using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SSettlementCamera.SSettlementCamera")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSettlementCamera : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SSettlementCamera.SSettlementCamera";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MinRandomPitch;

	internal static int __PropertyOffset_MaxRandomPitch;

	internal static int __PropertyOffset_TopAdditionZ;

	internal static int __PropertyOffset_BottomAdditionZ;

	internal static int __PropertyOffset_LeftMinYawRange;

	internal static int __PropertyOffset_LeftMaxYawRange;

	internal static int __PropertyOffset_RightMinYawRange;

	internal static int __PropertyOffset_RightMaxYawRange;

	internal static int __PropertyOffset_MinValidYawRange;

	internal static int __PropertyOffset_CameraModifier;

	private SCameraModifier? _CameraModifier;

	internal static int __PropertyOffset_CharacterOffset;

	public unsafe float MinRandomPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinRandomPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinRandomPitch) = value;
		}
	}

	public unsafe float MaxRandomPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxRandomPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxRandomPitch) = value;
		}
	}

	public unsafe float TopAdditionZ
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TopAdditionZ);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TopAdditionZ) = value;
		}
	}

	public unsafe float BottomAdditionZ
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BottomAdditionZ);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BottomAdditionZ) = value;
		}
	}

	public unsafe float LeftMinYawRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftMinYawRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftMinYawRange) = value;
		}
	}

	public unsafe float LeftMaxYawRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftMaxYawRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftMaxYawRange) = value;
		}
	}

	public unsafe float RightMinYawRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightMinYawRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightMinYawRange) = value;
		}
	}

	public unsafe float RightMaxYawRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightMaxYawRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightMaxYawRange) = value;
		}
	}

	public unsafe float MinValidYawRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinValidYawRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinValidYawRange) = value;
		}
	}

	public SCameraModifier CameraModifier
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CameraModifier ?? (_CameraModifier = new SCameraModifier(((UnrealObject)this).NativePtr + __PropertyOffset_CameraModifier, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraModifier.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CameraModifier, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe FVector CharacterOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterOffset), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SSettlementCamera.SSettlementCamera", ref _ScriptStructPtr));
	}

	public SSettlementCamera()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSettlementCamera(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSettlementCamera(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSettlementCamera(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSettlementCamera(Pointer, MemoryOwner);
	}
}
